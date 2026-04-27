using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpringCore.Models;

/// <summary>
/// Minecraft version.json 模型
/// </summary>
public class VersionInfo
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("mainClass")]
    public string MainClass { get; set; } = string.Empty;

    [JsonPropertyName("minecraftArguments")]
    public string? MinecraftArguments { get; set; }

    [JsonPropertyName("arguments")]
    public ArgumentsInfo? Arguments { get; set; }

    [JsonPropertyName("libraries")]
    public List<LibraryInfo> Libraries { get; set; } = new();

    [JsonPropertyName("assetIndex")]
    public AssetIndexInfo? AssetIndex { get; set; }

    [JsonPropertyName("downloads")]
    public DownloadsMapInfo? Downloads { get; set; }
}

/// <summary>
/// 启动参数信息
/// </summary>
public class ArgumentsInfo
{
    [JsonPropertyName("game")]
    public List<JsonElement>? Game { get; set; }

    [JsonPropertyName("jvm")]
    public List<JsonElement>? Jvm { get; set; }
}

/// <summary>
/// 库信息
/// </summary>
public class LibraryInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("downloads")]
    public DownloadsInfo? Downloads { get; set; }

    [JsonPropertyName("rules")]
    public List<RuleInfo>? Rules { get; set; }

    [JsonPropertyName("natives")]
    public Dictionary<string, string>? Natives { get; set; }

    /// <summary>
    /// 获取库的文件路径
    /// </summary>
    public string GetLibraryPath(string librariesDir)
    {
        if (Downloads?.Artifact?.Path != null)
        {
            return Path.Combine(librariesDir, Downloads.Artifact.Path);
        }

        // 从name解析路径
        var parts = Name.Split(':');
        if (parts.Length >= 3)
        {
            var groupId = parts[0].Replace('.', '/');
            var artifactId = parts[1];
            var version = parts[2];
            var fileName = $"{artifactId}-{version}.jar";
            return Path.Combine(librariesDir, groupId, artifactId, version, fileName);
        }

        return string.Empty;
    }

    /// <summary>
    /// 检查库是否应该被包含(根据rules)
    /// </summary>
    public bool ShouldInclude()
    {
        if (Rules == null || Rules.Count == 0)
            return true;

        bool allowed = false;
        foreach (var rule in Rules)
        {
            if (rule.Action == "allow")
                allowed = true;
            else if (rule.Action == "disallow")
                allowed = false;
        }

        return allowed;
    }
}

/// <summary>
/// 下载信息
/// </summary>
public class DownloadsInfo
{
    [JsonPropertyName("artifact")]
    public ArtifactInfo? Artifact { get; set; }

    [JsonPropertyName("classifiers")]
    public Dictionary<string, ArtifactInfo>? Classifiers { get; set; }
}

/// <summary>
/// 构件信息
/// </summary>
public class ArtifactInfo
{
    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("sha1")]
    public string? Sha1 { get; set; }

    [JsonPropertyName("size")]
    public int Size { get; set; }
}

/// <summary>
/// 规则信息
/// </summary>
public class RuleInfo
{
    [JsonPropertyName("action")]
    public string Action { get; set; } = string.Empty;

    [JsonPropertyName("os")]
    public OsInfo? Os { get; set; }
}

/// <summary>
/// 操作系统信息
/// </summary>
public class OsInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// 资源索引信息
/// </summary>
public class AssetIndexInfo
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("sha1")]
    public string Sha1 { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public int Size { get; set; }

    [JsonPropertyName("totalSize")]
    public int TotalSize { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

/// <summary>
/// 下载映射信息
/// </summary>
public class DownloadsMapInfo
{
    [JsonPropertyName("client")]
    public ArtifactInfo? Client { get; set; }

    [JsonPropertyName("server")]
    public ArtifactInfo? Server { get; set; }
}
