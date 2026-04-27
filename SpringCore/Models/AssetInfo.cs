using System.Text.Json.Serialization;

namespace SpringCore.Models;

/// <summary>
/// 资源索引文件模型 (assets/indexes/{version}.json)
/// </summary>
public class AssetIndex
{
    [JsonPropertyName("objects")]
    public Dictionary<string, AssetObject> Objects { get; set; } = new();
}

/// <summary>
/// 资源对象
/// </summary>
public class AssetObject
{
    [JsonPropertyName("hash")]
    public string Hash { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public int Size { get; set; }
}

/// <summary>
/// 下载进度信息
/// </summary>
public class DownloadProgress
{
    /// <summary>
    /// 当前文件名
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 已下载字节数
    /// </summary>
    public long DownloadedBytes { get; set; }

    /// <summary>
    /// 总字节数
    /// </summary>
    public long TotalBytes { get; set; }

    /// <summary>
    /// 下载百分比 (0-100)
    /// </summary>
    public double Percentage => TotalBytes > 0 ? (double)DownloadedBytes / TotalBytes * 100 : 0;

    /// <summary>
    /// 当前文件索引
    /// </summary>
    public int CurrentFileIndex { get; set; }

    /// <summary>
    /// 总文件数
    /// </summary>
    public int TotalFiles { get; set; }

    /// <summary>
    /// 已完成文件数
    /// </summary>
    public int CompletedFiles { get; set; }
}

/// <summary>
/// 下载回调委托
/// </summary>
/// <param name="progress">下载进度</param>
public delegate void DownloadProgressCallback(DownloadProgress progress);

/// <summary>
/// 下载完成回调委托
/// </summary>
/// <param name="success">是否成功</param>
/// <param name="message">消息</param>
public delegate void DownloadCompleteCallback(bool success, string message);
