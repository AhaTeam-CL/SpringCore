namespace SpringCore;

using SpringCore.Models;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

/// <summary>
/// 游戏工具类
/// </summary>
public static class MinecraftUtil
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromMinutes(10)
    };

    private const string VersionManifestUrl = "https://launchermeta.mojang.com/mc/game/version_manifest.json";
    private static readonly string LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", $"minecraft_util_{DateTime.Now:yyyyMMdd}.log");

    /// <summary>
    /// 初始化Minecraft目录结构(支持版本隔离)
    /// </summary>
    /// <param name="minecraftRoot">Minecraft根目录路径(默认为当前工作目录下的.minecraft)</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>Minecraft根目录的绝对路径</returns>
    public static string InitializeMinecraftDirectory(string? minecraftRoot = null, Action<string>? logCallback = null)
    {
        // 如果未指定路径,使用当前工作目录下的.minecraft
        if (string.IsNullOrWhiteSpace(minecraftRoot))
        {
            minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        }

        // 转换为绝对路径
        minecraftRoot = Path.GetFullPath(minecraftRoot);

        WriteLog($"初始化Minecraft目录: {minecraftRoot}", logCallback);

        // 检查并创建根目录
        if (!Directory.Exists(minecraftRoot))
        {
            Directory.CreateDirectory(minecraftRoot);
            WriteLog($"创建Minecraft根目录: {minecraftRoot}", logCallback);
        }

        // 创建全局共享目录(所有版本共用)
        var globalDirectories = new[]
        {
            "assets",
            "assets/indexes",
            "assets/objects",
            "libraries"
        };

        foreach (var subDir in globalDirectories)
        {
            var fullPath = Path.Combine(minecraftRoot, subDir);
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
                WriteLog($"创建全局目录: {subDir}", logCallback);
            }
        }

        WriteLog("Minecraft目录初始化完成", logCallback);
        return minecraftRoot;
    }

    /// <summary>
    /// 初始化指定版本的隔离目录
    /// </summary>
    /// <param name="minecraftRoot">Minecraft根目录路径</param>
    /// <param name="versionId">版本号(如: 1.12.2)</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>版本目录的绝对路径</returns>
    public static string InitializeVersionDirectory(string minecraftRoot, string versionId, Action<string>? logCallback = null)
    {
        if (string.IsNullOrWhiteSpace(minecraftRoot))
        {
            throw new ArgumentException("Minecraft根目录不能为空", nameof(minecraftRoot));
        }

        if (string.IsNullOrWhiteSpace(versionId))
        {
            throw new ArgumentException("版本号不能为空", nameof(versionId));
        }

        var versionDir = Path.Combine(minecraftRoot, "versions", versionId);
        WriteLog($"初始化版本目录: {versionDir}", logCallback);

        // 创建版本目录
        if (!Directory.Exists(versionDir))
        {
            Directory.CreateDirectory(versionDir);
            WriteLog($"创建版本目录: {versionDir}", logCallback);
        }

        // 创建版本隔离的子目录
        var versionSubDirectories = new[]
        {
            $"{versionId}-natives",  // 原生库目录
            "logs",                   // 日志目录
            "resourcepacks",          // 资源包
            "shaderpacks",            // 着色器包
            "mods",                   // 模组
            "config",                 // 配置
            "screenshots",            // 截图
            "saves"                   // 存档
        };

        foreach (var subDir in versionSubDirectories)
        {
            var fullPath = Path.Combine(versionDir, subDir);
            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
                WriteLog($"创建版本子目录: {subDir}", logCallback);
            }
        }

        WriteLog($"版本 {versionId} 目录初始化完成", logCallback);
        return versionDir;
    }
    /// <summary>
    /// 获取指定Minecraft根目录下的所有游戏版本列表
    /// </summary>
    /// <param name="minecraftRoot">Minecraft根目录路径</param>
    /// <returns>版本号列表</returns>
    public static List<string> GetGameVersionList(string minecraftRoot)
    {
        var versionList = new List<string>();

        if (string.IsNullOrWhiteSpace(minecraftRoot))
        {
            return versionList;
        }

        var versionsDir = Path.Combine(minecraftRoot, "versions");
        
        if (!Directory.Exists(versionsDir))
        {
            return versionList;
        }

        // 遍历versions目录下的所有子目录
        foreach (var versionDir in Directory.GetDirectories(versionsDir))
        {
            var versionName = Path.GetFileName(versionDir);
            var versionJar = Path.Combine(versionDir, $"{versionName}.jar");
            var versionJson = Path.Combine(versionDir, $"{versionName}.json");

            // 只有当jar文件或json文件存在时,才认为是有效版本
            if (File.Exists(versionJar) || File.Exists(versionJson))
            {
                versionList.Add(versionName);
            }
        }

        // 按版本号排序
        versionList.Sort();

        return versionList;
    }

    /// <summary>
    /// 下载指定版本的Minecraft(包括version.json、客户端jar、库文件和资源索引)
    /// </summary>
    /// <param name="minecraftRoot">Minecraft根目录路径</param>
    /// <param name="versionId">版本号(如: 1.12.2)</param>
    /// <param name="progressCallback">进度回调</param>
    /// <param name="completeCallback">完成回调</param>
    /// <param name="logCallback">日志回调(可选)</param>
    public static async Task DownloadMinecraftAsync(
        string minecraftRoot,
        string versionId,
        DownloadProgressCallback? progressCallback = null,
        DownloadCompleteCallback? completeCallback = null,
        Action<string>? logCallback = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(minecraftRoot))
            {
                completeCallback?.Invoke(false, "Minecraft根目录未设置");
                return;
            }

            if (string.IsNullOrWhiteSpace(versionId))
            {
                completeCallback?.Invoke(false, "版本号未设置");
                return;
            }

            WriteLog($"开始下载 Minecraft {versionId}...", logCallback);

            // 1. 获取版本清单,找到对应版本的下载URL
            var versionUrl = await GetVersionUrlAsync(versionId, logCallback);
            if (string.IsNullOrEmpty(versionUrl))
            {
                completeCallback?.Invoke(false, $"未找到版本: {versionId}");
                return;
            }

            WriteLog($"版本URL: {versionUrl}", logCallback);

            // 2. 下载并解析version.json
            var versionDir = Path.Combine(minecraftRoot, "versions", versionId);
            Directory.CreateDirectory(versionDir);
            var versionJsonPath = Path.Combine(versionDir, $"{versionId}.json");

            WriteLog("正在下载 version.json...", logCallback);
            var versionJsonContent = await HttpClient.GetStringAsync(versionUrl);
            await File.WriteAllTextAsync(versionJsonPath, versionJsonContent);

            var versionInfo = JsonSerializer.Deserialize<VersionInfo>(versionJsonContent);
            if (versionInfo == null)
            {
                completeCallback?.Invoke(false, "无法解析version.json");
                return;
            }

            WriteLog("version.json 下载完成", logCallback);

            // 3. 下载客户端jar
            if (versionInfo.Downloads?.Client != null)
            {
                var clientJarPath = Path.Combine(versionDir, $"{versionId}.jar");
                WriteLog($"正在下载客户端 jar ({versionInfo.Downloads.Client.Size} bytes)...", logCallback);

                var success = await DownloadFileWithProgressAsync(
                    versionInfo.Downloads.Client.Url,
                    clientJarPath,
                    versionInfo.Downloads.Client.Size,
                    $"客户端 jar",
                    progressCallback,
                    logCallback
                );

                if (!success)
                {
                    completeCallback?.Invoke(false, "客户端jar下载失败");
                    return;
                }

                WriteLog("客户端 jar 下载完成", logCallback);
            }

            // 4. 下载库文件
            var librariesDir = Path.Combine(minecraftRoot, "libraries");
            if (versionInfo.Libraries != null && versionInfo.Libraries.Count > 0)
            {
                WriteLog($"开始下载 {versionInfo.Libraries.Count} 个库文件...", logCallback);
                var downloadedLibs = 0;

                foreach (var library in versionInfo.Libraries)
                {
                    // 检查规则
                    if (!library.ShouldInclude())
                        continue;

                    // 下载主构件
                    if (library.Downloads?.Artifact != null)
                    {
                        var libPath = Path.Combine(librariesDir, library.Downloads.Artifact.Path);
                        Directory.CreateDirectory(Path.GetDirectoryName(libPath)!);

                        if (!File.Exists(libPath) || new FileInfo(libPath).Length != library.Downloads.Artifact.Size)
                        {
                            downloadedLibs++;
                            progressCallback?.Invoke(new DownloadProgress
                            {
                                FileName = library.Name,
                                CurrentFileIndex = downloadedLibs,
                                TotalFiles = versionInfo.Libraries.Count,
                                CompletedFiles = downloadedLibs - 1,
                                DownloadedBytes = 0,
                                TotalBytes = library.Downloads.Artifact.Size
                            });

                            var success = await DownloadFileWithProgressAsync(
                                library.Downloads.Artifact.Url,
                                libPath,
                                library.Downloads.Artifact.Size,
                                $"库文件 [{downloadedLibs}/{versionInfo.Libraries.Count}] {library.Name}",
                                progressCallback,
                                logCallback
                            );

                            if (!success)
                            {
                                WriteLog($"警告: 库文件下载失败: {library.Name}", logCallback);
                            }
                        }
                    }

                    // 下载原生库(classifiers)
                    if (library.Downloads?.Classifiers != null)
                    {
                        foreach (var (classifier, artifact) in library.Downloads.Classifiers)
                        {
                            var libPath = Path.Combine(librariesDir, artifact.Path);
                            Directory.CreateDirectory(Path.GetDirectoryName(libPath)!);

                            if (!File.Exists(libPath) || new FileInfo(libPath).Length != artifact.Size)
                            {
                                downloadedLibs++;
                                var success = await DownloadFileWithProgressAsync(
                                    artifact.Url,
                                    libPath,
                                    artifact.Size,
                                    $"原生库 {classifier}",
                                    progressCallback,
                                    logCallback
                                );

                                if (!success)
                                {
                                    WriteLog($"警告: 原生库下载失败: {classifier}", logCallback);
                                }
                            }
                        }
                    }
                }

                WriteLog($"库文件下载完成", logCallback);
            }

            // 5. 下载资源索引
            if (versionInfo.AssetIndex != null)
            {
                var assetsDir = Path.Combine(minecraftRoot, "assets");
                var indexesDir = Path.Combine(assetsDir, "indexes");
                Directory.CreateDirectory(indexesDir);

                var assetIndexPath = Path.Combine(indexesDir, $"{versionInfo.AssetIndex.Id}.json");

                WriteLog("正在下载资源索引...", logCallback);
                var success = await DownloadFileWithProgressAsync(
                    versionInfo.AssetIndex.Url,
                    assetIndexPath,
                    versionInfo.AssetIndex.Size,
                    "资源索引",
                    progressCallback,
                    logCallback
                );

                if (success)
                {
                    WriteLog("资源索引下载完成", logCallback);
                }
                else
                {
                    WriteLog("警告: 资源索引下载失败", logCallback);
                }
            }

            WriteLog($"Minecraft {versionId} 下载完成!", logCallback);
            completeCallback?.Invoke(true, $"下载完成: {versionId}");
        }
        catch (Exception ex)
        {
            WriteLog($"下载失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    /// <summary>
    /// 从版本清单中获取指定版本的下载URL
    /// </summary>
    private static async Task<string?> GetVersionUrlAsync(string versionId, Action<string>? logCallback)
    {
        try
        {
            var manifestJson = await HttpClient.GetStringAsync(VersionManifestUrl);
            using var document = JsonDocument.Parse(manifestJson);

            var versions = document.RootElement.GetProperty("versions");

            foreach (var version in versions.EnumerateArray())
            {
                var id = version.GetProperty("id").GetString();
                if (id == versionId)
                {
                    return version.GetProperty("url").GetString();
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            WriteLog($"获取版本URL失败: {ex.Message}", logCallback);
            return null;
        }
    }

    /// <summary>
    /// 下载文件并报告进度
    /// </summary>
    private static async Task<bool> DownloadFileWithProgressAsync(
        string url,
        string destinationPath,
        long totalSize,
        string fileName,
        DownloadProgressCallback? progressCallback,
        Action<string>? logCallback = null)
    {
        try
        {
            // 如果文件已存在且大小匹配,跳过下载
            if (File.Exists(destinationPath))
            {
                var fileInfo = new FileInfo(destinationPath);
                if (fileInfo.Length == totalSize)
                {
                    return true;
                }
            }

            using var response = await HttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
            {
                WriteLog($"HTTP错误: {response.StatusCode} - {url}", logCallback);
                return false;
            }

            var totalBytes = response.Content.Headers.ContentLength ?? totalSize;
            var downloadedBytes = 0L;

            using var stream = await response.Content.ReadAsStreamAsync();
            using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);

            var buffer = new byte[8192];
            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(buffer)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead));
                downloadedBytes += bytesRead;

                // 报告进度
                progressCallback?.Invoke(new DownloadProgress
                {
                    FileName = fileName,
                    DownloadedBytes = downloadedBytes,
                    TotalBytes = totalBytes
                });
            }

            return true;
        }
        catch (Exception ex)
        {
            WriteLog($"下载文件失败 [{fileName}]: {ex.Message}", logCallback);
            return false;
        }
    }

    /// <summary>
    /// 写入日志(同时输出到文件和回调)
    /// </summary>
    private static void WriteLog(string message, Action<string>? logCallback)
    {
        try
        {
            // 确保日志目录存在
            var logDir = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrEmpty(logDir))
            {
                Directory.CreateDirectory(logDir);
            }

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logMessage = $"[{timestamp}] {message}";

            // 写入文件
            File.AppendAllText(LogFilePath, logMessage + Environment.NewLine);

            // 通过回调输出
            logCallback?.Invoke(message);
        }
        catch
        {
            // 忽略日志写入错误
        }
    }
}
