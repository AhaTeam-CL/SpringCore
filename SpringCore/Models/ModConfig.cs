using System.Text.Json.Serialization;

namespace SpringCore.Models;

/// <summary>
/// 模组配置
/// </summary>
public class ModConfig
{
    /// <summary>
    /// CurseForge API Key
    /// </summary>
    [JsonPropertyName("curseForgeApiKey")]
    public string? CurseForgeApiKey { get; set; }

    /// <summary>
    /// Modrinth API Key (可选)
    /// </summary>
    [JsonPropertyName("modrinthApiKey")]
    public string? ModrinthApiKey { get; set; }

    /// <summary>
    /// 下载超时时间（秒）
    /// </summary>
    [JsonPropertyName("downloadTimeout")]
    public int DownloadTimeout { get; set; } = 300;

    /// <summary>
    /// 最大并发下载数
    /// </summary>
    [JsonPropertyName("maxConcurrentDownloads")]
    public int MaxConcurrentDownloads { get; set; } = 3;

    /// <summary>
    /// 启用日志
    /// </summary>
    [JsonPropertyName("enableLogging")]
    public bool EnableLogging { get; set; } = true;

    /// <summary>
    /// 日志文件路径
    /// </summary>
    [JsonPropertyName("logFilePath")]
    public string? LogFilePath { get; set; }
}
