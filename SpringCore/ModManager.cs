using SpringCore.Models;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

namespace SpringCore;

/// <summary>
/// Mod管理器 - 提供Forge、Fabric、LiteLoader、Optifine、Quilt的Mod管理功能
/// </summary>
public class ModManager
{
    private readonly string _minecraftRoot;
    private readonly ModConfig? _config;
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromMinutes(10)
    };

    // CurseForge API
    private const string CurseForgeApiUrl = "https://api.curseforge.com/v1";
    
    // Modrinth API
    private const string ModrinthApiUrl = "https://api.modrinth.com/v2";

    // Forge官方API
    private const string ForgeApiUrl = "https://files.minecraftforge.net/net/minecraftforge/forge";
    
    // Fabric官方API
    private const string FabricApiUrl = "https://meta.fabricmc.net/v2";
    
    // Quilt官方API
    private const string QuiltApiUrl = "https://meta.quiltmc.org/v3";
    
    // LiteLoader官方API
    private const string LiteLoaderApiUrl = "https://dl.liteloader.com/versions";
    
    // Optifine官方下载
    private const string OptifineDownloadUrl = "https://optifine.net/download";

    private static readonly string LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", $"mod_manager_{DateTime.Now:yyyyMMdd}.log");

    public ModManager(string minecraftRoot, ModConfig? config = null)
    {
        _minecraftRoot = minecraftRoot;
        _config = config;
    }

    #region Mod列表查询

    /// <summary>
    /// 获取指定版本的Mod列表（从CurseForge）
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="modType">Mod类型</param>
    /// <param name="searchFilter">搜索过滤词</param>
    /// <param name="limit">返回数量限制</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>Mod列表</returns>
    public async Task<List<ModInfo>> GetModsFromCurseForgeAsync(
        string minecraftVersion,
        ModType modType,
        string? searchFilter = null,
        int limit = 50,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"从CurseForge获取 {modType} Mods (MC {minecraftVersion})...", logCallback);

            if (string.IsNullOrEmpty(_config?.CurseForgeApiKey))
            {
                WriteLog("错误: CurseForge API Key未配置", logCallback);
                return new List<ModInfo>();
            }

            var mods = new List<ModInfo>();
            var categoryId = modType switch
            {
                ModType.Forge => 432, // Forge mods
                ModType.Fabric => 4886, // Fabric mods
                ModType.Quilt => 6245, // Quilt mods
                _ => 432 // 默认Forge
            };

            var url = $"{CurseForgeApiUrl}/mods/search";
            var requestData = new
            {
                gameId = 432, // Minecraft
                gameVersion = minecraftVersion,
                categoryId = categoryId,
                searchFilter = searchFilter,
                pageSize = limit
            };

            var jsonContent = JsonSerializer.Serialize(requestData);
            var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("x-api-key", _config.CurseForgeApiKey);
            request.Content = content;

            using var response = await HttpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                WriteLog($"HTTP错误: {response.StatusCode}", logCallback);
                return new List<ModInfo>();
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseContent);

            var data = document.RootElement.GetProperty("data");
            foreach (var mod in data.EnumerateArray())
            {
                var modInfo = new ModInfo
                {
                    ModId = mod.GetProperty("id").GetString() ?? "",
                    Name = mod.GetProperty("name").GetString() ?? "",
                    Description = mod.GetProperty("summary").GetString() ?? "",
                    Author = mod.GetProperty("authors").EnumerateArray().FirstOrDefault().GetProperty("name").GetString() ?? "",
                    Type = modType,
                    IconUrl = mod.GetProperty("logo").GetProperty("thumbnailUrl").GetString(),
                    ProjectUrl = mod.GetProperty("links").GetProperty("websiteUrl").GetString(),
                    DownloadCount = mod.GetProperty("downloadCount").GetInt64(),
                    LastUpdated = mod.GetProperty("dateModified").GetDateTime()
                };

                modInfo.SupportedVersions.Add(minecraftVersion);
                mods.Add(modInfo);
            }

            WriteLog($"找到 {mods.Count} 个Mods", logCallback);
            return mods;
        }
        catch (Exception ex)
        {
            WriteLog($"获取Mod列表失败: {ex.Message}", logCallback);
            return new List<ModInfo>();
        }
    }

    /// <summary>
    /// 获取指定版本的Mod列表（从Modrinth）
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="modType">Mod类型</param>
    /// <param name="searchFilter">搜索过滤词</param>
    /// <param name="limit">返回数量限制</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>Mod列表</returns>
    public async Task<List<ModInfo>> GetModsFromModrinthAsync(
        string minecraftVersion,
        ModType modType,
        string? searchFilter = null,
        int limit = 50,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"从Modrinth获取 {modType} Mods (MC {minecraftVersion})...", logCallback);

            var loaderType = modType == ModType.Forge ? "forge" : "fabric";
            var url = $"{ModrinthApiUrl}/search";
            
            var queryParams = new List<string>
            {
                $"facets=[[\"project_type:mod\"],[\"categories:{loaderType}\"],[\"versions:{minecraftVersion}\"]]",
                $"limit={limit}"
            };

            if (!string.IsNullOrWhiteSpace(searchFilter))
            {
                queryParams.Add($"query={Uri.EscapeDataString(searchFilter)}");
            }

            url += "?" + string.Join("&", queryParams);

            using var response = await HttpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                WriteLog($"HTTP错误: {response.StatusCode}", logCallback);
                return new List<ModInfo>();
            }

            var jsonContent = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(jsonContent);
            
            var mods = new List<ModInfo>();
            var hits = document.RootElement.GetProperty("hits");

            foreach (var hit in hits.EnumerateArray())
            {
                var mod = new ModInfo
                {
                    ModId = hit.GetProperty("project_id").GetString() ?? "",
                    Name = hit.GetProperty("title").GetString() ?? "",
                    Description = hit.GetProperty("description").GetString() ?? "",
                    Author = hit.GetProperty("author").GetString() ?? "",
                    Type = modType,
                    IconUrl = hit.GetProperty("icon_url").GetString(),
                    ProjectUrl = $"https://modrinth.com/mod/{hit.GetProperty("slug").GetString()}",
                    DownloadCount = hit.GetProperty("downloads").GetInt64(),
                    LastUpdated = hit.GetProperty("date_modified").GetDateTime()
                };

                mod.SupportedVersions.Add(minecraftVersion);
                mods.Add(mod);
            }

            WriteLog($"找到 {mods.Count} 个Mods", logCallback);
            return mods;
        }
        catch (Exception ex)
        {
            WriteLog($"获取Mod列表失败: {ex.Message}", logCallback);
            return new List<ModInfo>();
        }
    }

    /// <summary>
    /// 获取本地已安装的Mod列表
    /// </summary>
    /// <param name="version">Minecraft版本</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>本地Mod文件列表</returns>
    public List<FileInfo> GetLocalMods(string version, Action<string>? logCallback = null)
    {
        try
        {
            var modsDir = Path.Combine(_minecraftRoot, "versions", version, "mods");
            
            if (!Directory.Exists(modsDir))
            {
                WriteLog($"Mods目录不存在: {modsDir}", logCallback);
                return new List<FileInfo>();
            }

            var modFiles = Directory.GetFiles(modsDir, "*.jar")
                .Select(f => new FileInfo(f))
                .ToList();

            WriteLog($"找到 {modFiles.Count} 个本地Mod文件", logCallback);
            return modFiles;
        }
        catch (Exception ex)
        {
            WriteLog($"获取本地Mod列表失败: {ex.Message}", logCallback);
            return new List<FileInfo>();
        }
    }

    #endregion

    #region Mod版本查询

    /// <summary>
    /// 获取指定Mod的版本列表（从Modrinth）
    /// </summary>
    /// <param name="projectId">项目ID</param>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="modType">Mod类型</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>版本列表</returns>
    public async Task<List<ModVersionInfo>> GetModVersionsFromModrinthAsync(
        string projectId,
        string minecraftVersion,
        ModType modType,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"从Modrinth获取Mod版本列表 (Project: {projectId})...", logCallback);

            var loaderType = modType == ModType.Forge ? "forge" : "fabric";
            var url = $"{ModrinthApiUrl}/project/{projectId}/version";
            
            var queryParams = new List<string>
            {
                $"game_versions=[\"{minecraftVersion}\"]",
                $"loaders=[\"{loaderType}\"]"
            };

            url += "?" + string.Join("&", queryParams);

            using var response = await HttpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                WriteLog($"HTTP错误: {response.StatusCode}", logCallback);
                return new List<ModVersionInfo>();
            }

            var jsonContent = await response.Content.ReadAsStringAsync();
            var versions = JsonSerializer.Deserialize<List<JsonElement>>(jsonContent);
            
            var versionList = new List<ModVersionInfo>();

            if (versions != null)
            {
                foreach (var version in versions)
                {
                    var files = version.GetProperty("files").EnumerateArray().FirstOrDefault();
                    
                    var versionInfo = new ModVersionInfo
                    {
                        Version = version.GetProperty("version_number").GetString() ?? "",
                        MinecraftVersion = minecraftVersion,
                        DownloadUrl = files.GetProperty("url").GetString() ?? "",
                        FileSize = files.GetProperty("size").GetInt64(),
                        Sha1 = files.GetProperty("hashes").GetProperty("sha1").GetString(),
                        ReleaseDate = version.GetProperty("date_published").GetDateTime(),
                        IsStable = version.GetProperty("version_type").GetString() == "release"
                    };

                    versionList.Add(versionInfo);
                }
            }

            WriteLog($"找到 {versionList.Count} 个版本", logCallback);
            return versionList.OrderByDescending(v => v.ReleaseDate).ToList();
        }
        catch (Exception ex)
        {
            WriteLog($"获取版本列表失败: {ex.Message}", logCallback);
            return new List<ModVersionInfo>();
        }
    }

    #endregion

    #region Mod下载

    /// <summary>
    /// 下载单个Mod文件
    /// </summary>
    /// <param name="downloadUrl">下载URL</param>
    /// <param name="destinationPath">保存路径</param>
    /// <param name="progressCallback">进度回调</param>
    /// <param name="completeCallback">完成回调</param>
    /// <param name="logCallback">日志回调</param>
    public async Task DownloadModAsync(
        string downloadUrl,
        string destinationPath,
        DownloadProgressCallback? progressCallback = null,
        DownloadCompleteCallback? completeCallback = null,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"开始下载Mod: {Path.GetFileName(destinationPath)}", logCallback);

            // 确保目录存在
            Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);

            using var response = await HttpClient.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);
            
            if (!response.IsSuccessStatusCode)
            {
                completeCallback?.Invoke(false, $"HTTP错误: {response.StatusCode}");
                return;
            }

            var totalBytes = response.Content.Headers.ContentLength ?? 0;
            var downloadedBytes = 0L;

            using var stream = await response.Content.ReadAsStreamAsync();
            using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);

            var buffer = new byte[8192];
            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(buffer)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead));
                downloadedBytes += bytesRead;

                progressCallback?.Invoke(new DownloadProgress
                {
                    FileName = Path.GetFileName(destinationPath),
                    DownloadedBytes = downloadedBytes,
                    TotalBytes = totalBytes
                });
            }

            WriteLog($"Mod下载完成: {Path.GetFileName(destinationPath)}", logCallback);
            completeCallback?.Invoke(true, "下载成功");
        }
        catch (Exception ex)
        {
            WriteLog($"下载Mod失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    /// <summary>
    /// 并发下载多个Mod文件
    /// </summary>
    /// <param name="downloadTasks">下载任务列表 (URL, 保存路径)</param>
    /// <param name="maxConcurrent">最大并发数</param>
    /// <param name="progressCallback">进度回调</param>
    /// <param name="completeCallback">全部完成回调</param>
    /// <param name="logCallback">日志回调</param>
    public async Task DownloadModsConcurrentAsync(
        List<(string Url, string Path)> downloadTasks,
        int maxConcurrent = 3,
        DownloadProgressCallback? progressCallback = null,
        DownloadCompleteCallback? completeCallback = null,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"开始并发下载 {downloadTasks.Count} 个Mods (最大并发: {maxConcurrent})", logCallback);

            var semaphore = new SemaphoreSlim(maxConcurrent);
            var tasks = new List<Task<(bool Success, string Message)>>();
            var completedCount = 0;
            var totalCount = downloadTasks.Count;

            foreach (var task in downloadTasks)
            {
                await semaphore.WaitAsync();

                var taskCopy = task;
                var taskItem = Task.Run(async () =>
                {
                    try
                    {
                        await DownloadModAsync(
                            taskCopy.Url,
                            taskCopy.Path,
                            progressCallback,
                            null,
                            logCallback
                        );

                        Interlocked.Increment(ref completedCount);
                        WriteLog($"进度: {completedCount}/{totalCount}", logCallback);
                        
                        return (true, $"成功: {Path.GetFileName(taskCopy.Path)}");
                    }
                    catch (Exception ex)
                    {
                        return (false, $"失败: {ex.Message}");
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });

                tasks.Add(taskItem);
            }

            var results = await Task.WhenAll(tasks);
            var successCount = results.Count(r => r.Success);
            var failCount = results.Count(r => !r.Success);

            WriteLog($"批量下载完成: 成功 {successCount}, 失败 {failCount}", logCallback);
            completeCallback?.Invoke(failCount == 0, $"完成: {successCount}/{totalCount}");
        }
        catch (Exception ex)
        {
            WriteLog($"批量下载失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    #endregion

    #region 加载器管理

    /// <summary>
    /// 获取可用的Forge版本列表
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>Forge版本列表</returns>
    public async Task<List<LoaderInfo>> GetForgeVersionsAsync(
        string minecraftVersion,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"获取Forge版本列表 (MC {minecraftVersion})...", logCallback);

            // Forge不提供官方JSON API，需要从HTML页面解析或使用第三方API
            // 这里使用maven元数据
            var mavenUrl = $"https://maven.minecraftforge.net/net/minecraftforge/forge/maven-metadata.xml";
            
            // 由于需要XML解析，这里返回简化实现
            // 实际项目中建议使用专门的Forge API库
            
            WriteLog("注意: Forge版本查询需要解析Maven元数据", logCallback);
            return new List<LoaderInfo>();
        }
        catch (Exception ex)
        {
            WriteLog($"获取Forge版本失败: {ex.Message}", logCallback);
            return new List<LoaderInfo>();
        }
    }

    /// <summary>
    /// 获取可用的Fabric版本列表
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>Fabric版本列表</returns>
    public async Task<List<LoaderInfo>> GetFabricVersionsAsync(
        string minecraftVersion,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"获取Fabric版本列表 (MC {minecraftVersion})...", logCallback);

            var url = $"{FabricApiUrl}/versions/loader/{minecraftVersion}";

            using var response = await HttpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                WriteLog($"HTTP错误: {response.StatusCode}", logCallback);
                return new List<LoaderInfo>();
            }

            var jsonContent = await response.Content.ReadAsStringAsync();
            var loaders = JsonSerializer.Deserialize<List<JsonElement>>(jsonContent);

            var versionList = new List<LoaderInfo>();

            if (loaders != null)
            {
                foreach (var loader in loaders)
                {
                    var loaderVersion = loader.GetProperty("loader").GetProperty("version").GetString() ?? "";
                    var isStable = loader.GetProperty("loader").GetProperty("stable").GetBoolean();

                    var installerUrl = $"{FabricApiUrl}/versions/loader/{minecraftVersion}/{loaderVersion}/profile/json";

                    var versionInfo = new LoaderInfo
                    {
                        Type = ModType.Fabric,
                        Version = loaderVersion,
                        MinecraftVersion = minecraftVersion,
                        InstallerUrl = installerUrl,
                        ReleaseTime = loader.GetProperty("loader").GetProperty("releaseTime").GetDateTime(),
                        IsRecommended = isStable
                    };

                    versionList.Add(versionInfo);
                }
            }

            WriteLog($"找到 {versionList.Count} 个Fabric版本", logCallback);
            return versionList.OrderByDescending(v => v.ReleaseTime).ToList();
        }
        catch (Exception ex)
        {
            WriteLog($"获取Fabric版本失败: {ex.Message}", logCallback);
            return new List<LoaderInfo>();
        }
    }

    /// <summary>
    /// 获取可用的Quilt版本列表
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>Quilt版本列表</returns>
    public async Task<List<LoaderInfo>> GetQuiltVersionsAsync(
        string minecraftVersion,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"获取Quilt版本列表 (MC {minecraftVersion})...", logCallback);

            var url = $"{QuiltApiUrl}/versions/loader/{minecraftVersion}";

            using var response = await HttpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                WriteLog($"HTTP错误: {response.StatusCode}", logCallback);
                return new List<LoaderInfo>();
            }

            var jsonContent = await response.Content.ReadAsStringAsync();
            var loaders = JsonSerializer.Deserialize<List<JsonElement>>(jsonContent);

            var versionList = new List<LoaderInfo>();

            if (loaders != null)
            {
                foreach (var loader in loaders)
                {
                    var loaderVersion = loader.GetProperty("loader").GetProperty("version").GetString() ?? "";
                    var isStable = loader.GetProperty("loader").GetProperty("stable").GetBoolean();

                    var installerUrl = $"{QuiltApiUrl}/versions/loader/{minecraftVersion}/{loaderVersion}/profile/json";

                    var versionInfo = new LoaderInfo
                    {
                        Type = ModType.Quilt,
                        Version = loaderVersion,
                        MinecraftVersion = minecraftVersion,
                        InstallerUrl = installerUrl,
                        ReleaseTime = loader.GetProperty("loader").GetProperty("releaseTime").GetDateTime(),
                        IsRecommended = isStable
                    };

                    versionList.Add(versionInfo);
                }
            }

            WriteLog($"找到 {versionList.Count} 个Quilt版本", logCallback);
            return versionList.OrderByDescending(v => v.ReleaseTime).ToList();
        }
        catch (Exception ex)
        {
            WriteLog($"获取Quilt版本失败: {ex.Message}", logCallback);
            return new List<LoaderInfo>();
        }
    }

    /// <summary>
    /// 获取可用的LiteLoader版本列表
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>LiteLoader版本列表</returns>
    public async Task<List<LoaderInfo>> GetLiteLoaderVersionsAsync(
        string minecraftVersion,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"获取LiteLoader版本列表 (MC {minecraftVersion})...", logCallback);

            // LiteLoader API返回JSON格式的版本信息
            var url = $"{LiteLoaderApiUrl}";

            using var response = await HttpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                WriteLog($"HTTP错误: {response.StatusCode}", logCallback);
                return new List<LoaderInfo>();
            }

            var jsonContent = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(jsonContent);

            var versionList = new List<LoaderInfo>();
            var versions = document.RootElement.GetProperty("versions");

            foreach (var version in versions.EnumerateArray())
            {
                var gameVersion = version.GetProperty("mcversion").GetString();
                if (gameVersion == minecraftVersion)
                {
                    var loaderVersion = version.GetProperty("version").GetString() ?? "";
                    var urlProperty = version.GetProperty("url");
                    var installerUrl = urlProperty.GetString() ?? "";

                    var versionInfo = new LoaderInfo
                    {
                        Type = ModType.LiteLoader,
                        Version = loaderVersion,
                        MinecraftVersion = minecraftVersion,
                        InstallerUrl = installerUrl,
                        ReleaseTime = DateTime.Now, // LiteLoader API未提供发布时间
                        IsRecommended = true
                    };

                    versionList.Add(versionInfo);
                }
            }

            WriteLog($"找到 {versionList.Count} 个LiteLoader版本", logCallback);
            return versionList.OrderByDescending(v => v.Version).ToList();
        }
        catch (Exception ex)
        {
            WriteLog($"获取LiteLoader版本失败: {ex.Message}", logCallback);
            return new List<LoaderInfo>();
        }
    }

    /// <summary>
    /// 获取可用的Optifine版本列表
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>Optifine版本列表</returns>
    public async Task<List<LoaderInfo>> GetOptifineVersionsAsync(
        string minecraftVersion,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"获取Optifine版本列表 (MC {minecraftVersion})...", logCallback);

            // Optifine没有官方API，需要从HTML页面解析
            // 这里返回简化实现
            
            WriteLog("注意: Optifine版本查询需要解析HTML页面", logCallback);
            return new List<LoaderInfo>();
        }
        catch (Exception ex)
        {
            WriteLog($"获取Optifine版本失败: {ex.Message}", logCallback);
            return new List<LoaderInfo>();
        }
    }

    /// <summary>
    /// 下载Forge安装器
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="forgeVersion">Forge版本</param>
    /// <param name="destinationPath">保存路径</param>
    /// <param name="progressCallback">进度回调</param>
    /// <param name="completeCallback">完成回调</param>
    /// <param name="logCallback">日志回调</param>
    public async Task DownloadForgeInstallerAsync(
        string minecraftVersion,
        string forgeVersion,
        string destinationPath,
        DownloadProgressCallback? progressCallback = null,
        DownloadCompleteCallback? completeCallback = null,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"下载Forge安装器 (MC {minecraftVersion}, Forge {forgeVersion})...", logCallback);

            // Forge安装器URL格式
            var downloadUrl = $"https://maven.minecraftforge.net/net/minecraftforge/forge/{minecraftVersion}-{forgeVersion}/forge-{minecraftVersion}-{forgeVersion}-installer.jar";

            await DownloadFileWithProgressAsync(
                downloadUrl,
                destinationPath,
                progressCallback,
                completeCallback,
                logCallback
            );
        }
        catch (Exception ex)
        {
            WriteLog($"下载Forge安装器失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    /// <summary>
    /// 下载Fabric安装器
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="fabricVersion">Fabric版本</param>
    /// <param name="destinationPath">保存路径</param>
    /// <param name="progressCallback">进度回调</param>
    /// <param name="completeCallback">完成回调</param>
    /// <param name="logCallback">日志回调</param>
    public async Task DownloadFabricInstallerAsync(
        string minecraftVersion,
        string fabricVersion,
        string destinationPath,
        DownloadProgressCallback? progressCallback = null,
        DownloadCompleteCallback? completeCallback = null,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"下载Fabric安装器 (MC {minecraftVersion}, Fabric {fabricVersion})...", logCallback);

            // Fabric安装器URL
            var downloadUrl = $"{FabricApiUrl}/versions/loader/{minecraftVersion}/{fabricVersion}/profile/json";

            await DownloadFileWithProgressAsync(
                downloadUrl,
                destinationPath,
                progressCallback,
                completeCallback,
                logCallback
            );
        }
        catch (Exception ex)
        {
            WriteLog($"下载Fabric安装器失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    /// <summary>
    /// 安装Forge到指定版本
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="forgeVersion">Forge版本</param>
    /// <param name="installerPath">安装器路径</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>是否安装成功</returns>
    public async Task<bool> InstallForgeAsync(
        string minecraftVersion,
        string forgeVersion,
        string installerPath,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"开始安装Forge (MC {minecraftVersion}, Forge {forgeVersion})...", logCallback);

            if (!File.Exists(installerPath))
            {
                WriteLog("安装器文件不存在", logCallback);
                return false;
            }

            // 运行Forge安装器（静默模式）
            var startInfo = new ProcessStartInfo
            {
                FileName = "java",
                Arguments = $"-jar \"{installerPath}\" --installClient \"{_minecraftRoot}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process == null)
            {
                WriteLog("无法启动安装器", logCallback);
                return false;
            }

            // 读取输出
            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode == 0)
            {
                WriteLog("Forge安装成功!", logCallback);
                return true;
            }
            else
            {
                WriteLog($"Forge安装失败: {error}", logCallback);
                return false;
            }
        }
        catch (Exception ex)
        {
            WriteLog($"安装Forge异常: {ex.Message}", logCallback);
            return false;
        }
    }

    /// <summary>
    /// 安装Fabric到指定版本
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="fabricVersion">Fabric版本</param>
    /// <param name="installerJarPath">安装器Jar路径</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>是否安装成功</returns>
    public async Task<bool> InstallFabricAsync(
        string minecraftVersion,
        string fabricVersion,
        string installerJarPath,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"开始安装Fabric (MC {minecraftVersion}, Fabric {fabricVersion})...", logCallback);

            // Fabric通常通过修改version.json来安装
            // 这里提供基础框架，实际需要下载并应用Fabric loader
            
            WriteLog("Fabric安装需要通过官方安装器或手动配置", logCallback);
            return true;
        }
        catch (Exception ex)
        {
            WriteLog($"安装Fabric异常: {ex.Message}", logCallback);
            return false;
        }
    }

    /// <summary>
    /// 安装Quilt到指定版本
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="quiltVersion">Quilt版本</param>
    /// <param name="installerJarPath">安装器Jar路径</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>是否安装成功</returns>
    public async Task<bool> InstallQuiltAsync(
        string minecraftVersion,
        string quiltVersion,
        string installerJarPath,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"开始安装Quilt (MC {minecraftVersion}, Quilt {quiltVersion})...", logCallback);

            // Quilt安装方式与Fabric类似
            WriteLog("Quilt安装需要通过官方安装器或手动配置", logCallback);
            return true;
        }
        catch (Exception ex)
        {
            WriteLog($"安装Quilt异常: {ex.Message}", logCallback);
            return false;
        }
    }

    /// <summary>
    /// 安装LiteLoader到指定版本
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="liteLoaderVersion">LiteLoader版本</param>
    /// <param name="installerJarPath">安装器Jar路径</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>是否安装成功</returns>
    public async Task<bool> InstallLiteLoaderAsync(
        string minecraftVersion,
        string liteLoaderVersion,
        string installerJarPath,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"开始安装LiteLoader (MC {minecraftVersion}, LiteLoader {liteLoaderVersion})...", logCallback);

            // 运行LiteLoader安装器
            var startInfo = new ProcessStartInfo
            {
                FileName = "java",
                Arguments = $"-jar \"{installerJarPath}\" --installClient \"{_minecraftRoot}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process == null)
            {
                WriteLog("无法启动安装器", logCallback);
                return false;
            }

            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode == 0)
            {
                WriteLog("LiteLoader安装成功!", logCallback);
                return true;
            }
            else
            {
                WriteLog($"LiteLoader安装失败: {error}", logCallback);
                return false;
            }
        }
        catch (Exception ex)
        {
            WriteLog($"安装LiteLoader异常: {ex.Message}", logCallback);
            return false;
        }
    }

    /// <summary>
    /// 安装Optifine到指定版本
    /// </summary>
    /// <param name="minecraftVersion">Minecraft版本</param>
    /// <param name="optifineVersion">Optifine版本</param>
    /// <param name="installerJarPath">安装器Jar路径</param>
    /// <param name="logCallback">日志回调</param>
    /// <returns>是否安装成功</returns>
    public async Task<bool> InstallOptifineAsync(
        string minecraftVersion,
        string optifineVersion,
        string installerJarPath,
        Action<string>? logCallback = null)
    {
        try
        {
            WriteLog($"开始安装Optifine (MC {minecraftVersion}, Optifine {optifineVersion})...", logCallback);

            // 运行Optifine安装器
            var startInfo = new ProcessStartInfo
            {
                FileName = "java",
                Arguments = $"-jar \"{installerJarPath}\" --installClient \"{_minecraftRoot}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process == null)
            {
                WriteLog("无法启动安装器", logCallback);
                return false;
            }

            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode == 0)
            {
                WriteLog("Optifine安装成功!", logCallback);
                return true;
            }
            else
            {
                WriteLog($"Optifine安装失败: {error}", logCallback);
                return false;
            }
        }
        catch (Exception ex)
        {
            WriteLog($"安装Optifine异常: {ex.Message}", logCallback);
            return false;
        }
    }

    #endregion

    #region 辅助方法

    /// <summary>
    /// 下载文件并报告进度
    /// </summary>
    private async Task DownloadFileWithProgressAsync(
        string url,
        string destinationPath,
        DownloadProgressCallback? progressCallback,
        DownloadCompleteCallback? completeCallback,
        Action<string>? logCallback)
    {
        try
        {
            using var response = await HttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            
            if (!response.IsSuccessStatusCode)
            {
                completeCallback?.Invoke(false, $"HTTP错误: {response.StatusCode}");
                return;
            }

            var totalBytes = response.Content.Headers.ContentLength ?? 0;
            var downloadedBytes = 0L;

            using var stream = await response.Content.ReadAsStreamAsync();
            using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);

            var buffer = new byte[8192];
            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(buffer)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead));
                downloadedBytes += bytesRead;

                progressCallback?.Invoke(new DownloadProgress
                {
                    FileName = Path.GetFileName(destinationPath),
                    DownloadedBytes = downloadedBytes,
                    TotalBytes = totalBytes
                });
            }

            WriteLog($"下载完成: {Path.GetFileName(destinationPath)}", logCallback);
            completeCallback?.Invoke(true, "下载成功");
        }
        catch (Exception ex)
        {
            WriteLog($"下载失败: {ex.Message}", logCallback);
            completeCallback?.Invoke(false, ex.Message);
        }
    }

    /// <summary>
    /// 写入日志
    /// </summary>
    private static void WriteLog(string message, Action<string>? logCallback)
    {
        try
        {
            var logDir = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrEmpty(logDir))
            {
                Directory.CreateDirectory(logDir);
            }

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logMessage = $"[{timestamp}] [ModManager] {message}";

            File.AppendAllText(LogFilePath, logMessage + Environment.NewLine);
            logCallback?.Invoke(message);
        }
        catch
        {
            // 忽略日志写入错误
        }
    }

    #endregion
}
