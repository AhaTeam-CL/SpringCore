using SpringCore.Models;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace SpringCore;

/// <summary>
/// Minecraft资源管理器
/// </summary>
public class ResourceManager
{
    private readonly LaunchConfig _config;
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromMinutes(5)
    };

    // Mojang资源服务器地址
    private const string ResourcesBase = "https://resources.download.minecraft.net";
    private const string VersionManifestUrl = "https://launchermeta.mojang.com/mc/game/version_manifest.json";
    private static readonly string LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", $"resource_manager_{DateTime.Now:yyyyMMdd}.log");

    public ResourceManager(LaunchConfig config)
    {
        _config = config;
    }

    /// <summary>
    /// 加载资源索引文件
    /// </summary>
    /// <param name="logCallback">日志回调(可选)</param>
    public async Task<AssetIndex?> LoadAssetIndexAsync(Action<string>? logCallback = null)
    {
        try
        {
            var assetIndexPath = GetAssetIndexPath();
            
            if (!File.Exists(assetIndexPath))
            {
                WriteLog($"资源索引文件不存在: {assetIndexPath}", logCallback);
                return null;
            }

            var jsonContent = await File.ReadAllTextAsync(assetIndexPath);
            var assetIndex = JsonSerializer.Deserialize<AssetIndex>(jsonContent);
            
            WriteLog($"已加载资源索引,共 {assetIndex?.Objects.Count} 个资源文件", logCallback);
            return assetIndex;
        }
        catch (Exception ex)
        {
            WriteLog($"加载资源索引失败: {ex.Message}", logCallback);
            return null;
        }
    }

    /// <summary>
    /// 检查资源完整性
    /// </summary>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>缺失或损坏的资源列表</returns>
    public async Task<List<string>> CheckAssetsAsync(Action<string>? logCallback = null)
    {
        var missingOrCorrupted = new List<string>();
        var assetIndex = await LoadAssetIndexAsync(logCallback);

        if (assetIndex == null)
        {
            WriteLog("无法加载资源索引", logCallback);
            return missingOrCorrupted;
        }

        var assetsDir = _config.GetAssetsDirectory();
        var totalFiles = assetIndex.Objects.Count;
        var checkedFiles = 0;

        WriteLog($"开始检查资源文件 (共 {totalFiles} 个)...", logCallback);

        foreach (var (name, asset) in assetIndex.Objects)
        {
            checkedFiles++;
            if (checkedFiles % 100 == 0)
            {
                WriteLog($"检查进度: {checkedFiles}/{totalFiles}", logCallback);
            }

            var assetPath = GetAssetPath(asset.Hash);
            
            // 检查文件是否存在
            if (!File.Exists(assetPath))
            {
                missingOrCorrupted.Add(name);
                continue;
            }

            // 检查文件大小
            var fileInfo = new FileInfo(assetPath);
            if (fileInfo.Length != asset.Size)
            {
                missingOrCorrupted.Add(name);
                continue;
            }

            // 检查SHA1哈希
            if (!VerifyFileHash(assetPath, asset.Hash))
            {
                missingOrCorrupted.Add(name);
            }
        }

        WriteLog($"检查完成: {checkedFiles}/{totalFiles}", logCallback);
        WriteLog($"缺失或损坏的文件: {missingOrCorrupted.Count} 个", logCallback);

        return missingOrCorrupted;
    }

    /// <summary>
    /// 下载缺失的资源文件
    /// </summary>
    /// <param name="progressCallback">进度回调</param>
    /// <param name="completeCallback">完成回调</param>
    /// <param name="logCallback">日志回调(可选)</param>
    public async Task DownloadMissingAssetsAsync(
        DownloadProgressCallback? progressCallback = null,
        DownloadCompleteCallback? completeCallback = null,
        Action<string>? logCallback = null)
    {
        try
        {
            var missingFiles = await CheckAssetsAsync(logCallback);

            if (missingFiles.Count == 0)
            {
                WriteLog("所有资源文件完整,无需下载", logCallback);
                completeCallback?.Invoke(true, "资源文件完整");
                return;
            }

            var assetIndex = await LoadAssetIndexAsync(logCallback);
            if (assetIndex == null)
            {
                completeCallback?.Invoke(false, "无法加载资源索引");
                return;
            }

            WriteLog($"开始下载 {missingFiles.Count} 个资源文件...", logCallback);

            var totalFiles = missingFiles.Count;
            var completedFiles = 0;

            foreach (var fileName in missingFiles)
            {
                if (!assetIndex.Objects.TryGetValue(fileName, out var asset))
                    continue;

                completedFiles++;
                
                // 报告进度
                progressCallback?.Invoke(new DownloadProgress
                {
                    FileName = fileName,
                    CurrentFileIndex = completedFiles,
                    TotalFiles = totalFiles,
                    CompletedFiles = completedFiles - 1,
                    DownloadedBytes = 0,
                    TotalBytes = asset.Size
                });

                // 下载文件
                var success = await DownloadAssetAsync(asset.Hash, asset.Size);
                
                if (success)
                {
                    progressCallback?.Invoke(new DownloadProgress
                    {
                        FileName = fileName,
                        CurrentFileIndex = completedFiles,
                        TotalFiles = totalFiles,
                        CompletedFiles = completedFiles,
                        DownloadedBytes = asset.Size,
                        TotalBytes = asset.Size
                    });
                }
                else
                {
                    WriteLog($"下载失败: {fileName}", logCallback);
                }
            }

            WriteLog($"下载完成! 成功: {completedFiles}/{totalFiles}", logCallback);
            completeCallback?.Invoke(true, $"下载完成: {completedFiles}/{totalFiles}");
        }
        catch (Exception ex)
        {
            WriteLog($"下载资源失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    /// <summary>
    /// 下载Minecraft客户端Jar文件
    /// </summary>
    /// <param name="progressCallback">进度回调</param>
    /// <param name="completeCallback">完成回调</param>
    /// <param name="logCallback">日志回调(可选)</param>
    public async Task DownloadClientJarAsync(
        DownloadProgressCallback? progressCallback = null,
        DownloadCompleteCallback? completeCallback = null,
        Action<string>? logCallback = null)
    {
        try
        {
            var versionJsonPath = Path.Combine(_config.GetVersionDirectory(), $"{_config.Version}.json");
            
            if (!File.Exists(versionJsonPath))
            {
                completeCallback?.Invoke(false, $"版本JSON文件不存在: {versionJsonPath}");
                return;
            }

            // 解析version.json获取下载URL
            var jsonContent = await File.ReadAllTextAsync(versionJsonPath);
            var versionInfo = JsonSerializer.Deserialize<VersionInfo>(jsonContent);

            if (versionInfo?.Downloads?.Client == null)
            {
                completeCallback?.Invoke(false, "无法获取客户端下载信息");
                return;
            }

            var downloadUrl = versionInfo.Downloads.Client.Url;
            var clientJarPath = _config.GetVersionJar();

            // 如果文件已存在且大小匹配,跳过下载
            if (File.Exists(clientJarPath))
            {
                var fileInfo = new FileInfo(clientJarPath);
                if (fileInfo.Length == versionInfo.Downloads.Client.Size)
                {
                    WriteLog("客户端Jar文件已存在,跳过下载", logCallback);
                    completeCallback?.Invoke(true, "文件已存在");
                    return;
                }
            }

            WriteLog($"开始下载客户端: {_config.Version}", logCallback);
            WriteLog($"URL: {downloadUrl}", logCallback);

            // 确保目录存在
            Directory.CreateDirectory(_config.GetVersionDirectory());

            // 下载文件
            var success = await DownloadFileAsync(
                downloadUrl, 
                clientJarPath, 
                versionInfo.Downloads.Client.Size,
                progressCallback
            );

            if (success)
            {
                // 验证SHA1
                var sha1 = versionInfo.Downloads.Client.Sha1;
                if (!string.IsNullOrEmpty(sha1) && VerifyFileHash(clientJarPath, sha1))
                {
                    WriteLog("客户端下载完成并验证成功!", logCallback);
                    completeCallback?.Invoke(true, "下载成功");
                }
                else
                {
                    WriteLog("客户端下载完成但哈希验证失败!", logCallback);
                    completeCallback?.Invoke(false, "哈希验证失败");
                }
            }
            else
            {
                completeCallback?.Invoke(false, "下载失败");
            }
        }
        catch (Exception ex)
        {
            WriteLog($"下载客户端失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    /// <summary>
    /// 下载单个资源文件
    /// </summary>
    private async Task<bool> DownloadAssetAsync(string hash, int size, Action<string>? logCallback = null)
    {
        try
        {
            var assetPath = GetAssetPath(hash);
            var url = $"{ResourcesBase}/{hash.Substring(0, 2)}/{hash}";

            return await DownloadFileAsync(url, assetPath, size, null, logCallback);
        }
        catch (Exception ex)
        {
            WriteLog($"下载资源失败 [{hash}]: {ex.Message}", logCallback);
            return false;
        }
    }

    /// <summary>
    /// 下载文件(支持进度回调)
    /// </summary>
    private async Task<bool> DownloadFileAsync(
        string url, 
        string destinationPath, 
        long totalSize,
        DownloadProgressCallback? progressCallback,
        Action<string>? logCallback = null)
    {
        try
        {
            // 确保目录存在
            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);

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
                if (progressCallback != null && totalBytes > 0)
                {
                    progressCallback.Invoke(new DownloadProgress
                    {
                        FileName = Path.GetFileName(destinationPath),
                        DownloadedBytes = downloadedBytes,
                        TotalBytes = totalBytes
                    });
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            WriteLog($"下载文件失败: {ex.Message}", logCallback);
            return false;
        }
    }

    /// <summary>
    /// 验证文件SHA1哈希
    /// </summary>
    private bool VerifyFileHash(string filePath, string expectedHash)
    {
        try
        {
            using var sha1 = SHA1.Create();
            using var stream = File.OpenRead(filePath);
            var hashBytes = sha1.ComputeHash(stream);
            var actualHash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            
            return actualHash == expectedHash.ToLowerInvariant();
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取资源文件路径
    /// </summary>
    private string GetAssetPath(string hash)
    {
        var assetsDir = _config.GetAssetsDirectory();
        return Path.Combine(assetsDir, "objects", hash.Substring(0, 2), hash);
    }

    /// <summary>
    /// 获取资源索引文件路径
    /// </summary>
    private string GetAssetIndexPath()
    {
        var assetsDir = _config.GetAssetsDirectory();
        var assetIndexId = _config.Version; // 通常是版本号
        
        // 尝试从version.json读取assetIndex.id
        var versionJsonPath = Path.Combine(_config.GetVersionDirectory(), $"{_config.Version}.json");
        if (File.Exists(versionJsonPath))
        {
            try
            {
                var jsonContent = File.ReadAllText(versionJsonPath);
                var versionInfo = JsonSerializer.Deserialize<VersionInfo>(jsonContent);
                if (versionInfo?.AssetIndex?.Id != null)
                {
                    assetIndexId = versionInfo.AssetIndex.Id;
                }
            }
            catch { }
        }

        return Path.Combine(assetsDir, "indexes", $"{assetIndexId}.json");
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
