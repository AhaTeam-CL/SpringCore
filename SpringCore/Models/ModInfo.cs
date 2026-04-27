using System.Text.Json.Serialization;

namespace SpringCore.Models;

/// <summary>
/// Mod信息
/// </summary>
public class ModInfo
{
    /// <summary>
    /// Mod ID
    /// </summary>
    [JsonPropertyName("modId")]
    public string ModId { get; set; } = string.Empty;

    /// <summary>
    /// Mod名称
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Mod描述
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Mod作者
    /// </summary>
    [JsonPropertyName("author")]
    public string Author { get; set; } = string.Empty;

    /// <summary>
    /// Mod类型 (forge, fabric)
    /// </summary>
    [JsonPropertyName("modType")]
    public ModType Type { get; set; }

    /// <summary>
    /// 支持的Minecraft版本列表
    /// </summary>
    [JsonPropertyName("supportedVersions")]
    public List<string> SupportedVersions { get; set; } = new();

    /// <summary>
    /// Mod图标URL
    /// </summary>
    [JsonPropertyName("iconUrl")]
    public string? IconUrl { get; set; }

    /// <summary>
    /// 项目页面URL
    /// </summary>
    [JsonPropertyName("projectUrl")]
    public string? ProjectUrl { get; set; }

    /// <summary>
    /// 最新版本号
    /// </summary>
    [JsonPropertyName("latestVersion")]
    public string? LatestVersion { get; set; }

    /// <summary>
    /// 总下载量
    /// </summary>
    [JsonPropertyName("downloadCount")]
    public long DownloadCount { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    [JsonPropertyName("lastUpdated")]
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// Mod版本信息
/// </summary>
public class ModVersionInfo
{
    /// <summary>
    /// 版本号
    /// </summary>
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// 对应的Minecraft版本
    /// </summary>
    [JsonPropertyName("minecraftVersion")]
    public string MinecraftVersion { get; set; } = string.Empty;

    /// <summary>
    /// 下载URL
    /// </summary>
    [JsonPropertyName("downloadUrl")]
    public string DownloadUrl { get; set; } = string.Empty;

    /// <summary>
    /// 文件大小(字节)
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long FileSize { get; set; }

    /// <summary>
    /// SHA1哈希值
    /// </summary>
    [JsonPropertyName("sha1")]
    public string? Sha1 { get; set; }

    /// <summary>
    /// 发布日期
    /// </summary>
    [JsonPropertyName("releaseDate")]
    public DateTime ReleaseDate { get; set; }

    /// <summary>
    /// 是否为稳定版本
    /// </summary>
    [JsonPropertyName("isStable")]
    public bool IsStable { get; set; } = true;

    /// <summary>
    /// 依赖的Forge/Fabric版本
    /// </summary>
    [JsonPropertyName("loaderVersion")]
    public string? LoaderVersion { get; set; }

    /// <summary>
    /// 变更日志
    /// </summary>
    [JsonPropertyName("changelog")]
    public string? Changelog { get; set; }
}

/// <summary>
/// Forge/Fabric加载器信息
/// </summary>
public class LoaderInfo
{
    /// <summary>
    /// 加载器类型
    /// </summary>
    [JsonPropertyName("type")]
    public ModType Type { get; set; }

    /// <summary>
    /// 版本号
    /// </summary>
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// 对应的Minecraft版本
    /// </summary>
    [JsonPropertyName("minecraftVersion")]
    public string MinecraftVersion { get; set; } = string.Empty;

    /// <summary>
    /// 安装器下载URL
    /// </summary>
    [JsonPropertyName("installerUrl")]
    public string InstallerUrl { get; set; } = string.Empty;

    /// <summary>
    /// 客户端Jar下载URL
    /// </summary>
    [JsonPropertyName("clientJarUrl")]
    public string? ClientJarUrl { get; set; }

    /// <summary>
    /// 文件大小
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long FileSize { get; set; }

    /// <summary>
    /// SHA1哈希
    /// </summary>
    [JsonPropertyName("sha1")]
    public string? Sha1 { get; set; }

    /// <summary>
    /// 发布时间
    /// </summary>
    [JsonPropertyName("releaseTime")]
    public DateTime ReleaseTime { get; set; }

    /// <summary>
    /// 是否推荐版本
    /// </summary>
    [JsonPropertyName("isRecommended")]
    public bool IsRecommended { get; set; }
}

/// <summary>
/// Mod类型枚举
/// </summary>
public enum ModType
{
    /// <summary>
    /// Forge
    /// </summary>
    Forge,

    /// <summary>
    /// Fabric
    /// </summary>
    Fabric,

    /// <summary>
    /// NeoForge
    /// </summary>
    NeoForge,

    /// <summary>
    /// LiteLoader
    /// </summary>
    LiteLoader,

    /// <summary>
    /// Optifine
    /// </summary>
    Optifine,

    /// <summary>
    /// Quilt
    /// </summary>
    Quilt
}
