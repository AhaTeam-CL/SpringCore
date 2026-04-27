using System.Collections.Generic;
using System.IO;

namespace SpringCore.Models;

/// <summary>
/// 启动配置类
/// </summary>
public class LaunchConfig
{
    /// <summary>
    /// Minecraft根目录 (.minecraft文件夹路径)
    /// </summary>
    public string MinecraftRoot { get; set; } = string.Empty;

    /// <summary>
    /// 游戏版本 (如: 1.12.2)
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// 账户信息
    /// </summary>
    public Account Account { get; set; } = new OfflineAccount("Player");

    /// <summary>
    /// Java可执行文件路径
    /// </summary>
    public string JavaPath { get; set; } = "java";

    /// <summary>
    /// 最大内存 (单位: MB)
    /// </summary>
    public int MaxMemory { get; set; } = 2048;

    /// <summary>
    /// 最小内存 (单位: MB)
    /// </summary>
    public int MinMemory { get; set; } = 512;

    /// <summary>
    /// 游戏窗口宽度
    /// </summary>
    public int WindowWidth { get; set; } = 854;

    /// <summary>
    /// 游戏窗口高度
    /// </summary>
    public int WindowHeight { get; set; } = 480;

    /// <summary>
    /// 是否使用JavaWrapper
    /// </summary>
    public bool UseJavaWrapper { get; set; } = true;

    /// <summary>
    /// JavaWrapper路径 (默认在 %AppData%\SpringCore\JavaWrapper.jar)
    /// </summary>
    public string? JavaWrapperPath { get; set; }

    /// <summary>
    /// JVM额外参数
    /// </summary>
    public List<string> ExtraJvmArgs { get; set; } = new();

    /// <summary>
    /// 游戏额外参数
    /// </summary>
    public List<string> ExtraGameArgs { get; set; } = new();

    /// <summary>
    /// GC回收器类型 (默认: G1GC)
    /// </summary>
    public GarbageCollectorType GarbageCollector { get; set; } = GarbageCollectorType.G1GC;

    /// <summary>
    /// 获取版本目录路径
    /// </summary>
    public string GetVersionDirectory() => 
        Path.Combine(MinecraftRoot, "versions", Version);

    /// <summary>
    /// 获取版本Jar文件路径
    /// </summary>
    public string GetVersionJar() => 
        Path.Combine(GetVersionDirectory(), $"{Version}.jar");

    /// <summary>
    /// 获取原生库目录
    /// </summary>
    public string GetNativesDirectory() => 
        Path.Combine(GetVersionDirectory(), $"{Version}-natives");

    /// <summary>
    /// 获取资源目录
    /// </summary>
    public string GetAssetsDirectory() => 
        Path.Combine(MinecraftRoot, "assets");

    /// <summary>
    /// 验证配置是否有效
    /// </summary>
    public bool Validate(out string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(MinecraftRoot))
        {
            errorMessage = "Minecraft根目录未设置";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Version))
        {
            errorMessage = "游戏版本未设置";
            return false;
        }

        if (!Directory.Exists(GetVersionDirectory()))
        {
            errorMessage = $"版本目录不存在: {GetVersionDirectory()}";
            return false;
        }

        if (!File.Exists(GetVersionJar()))
        {
            errorMessage = $"版本Jar文件不存在: {GetVersionJar()}";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}

/// <summary>
/// GC回收器类型枚举
/// </summary>
public enum GarbageCollectorType
{
    /// <summary>
    /// G1 GC (默认，适合大多数场景)
    /// </summary>
    G1GC,

    /// <summary>
    /// ZGC (低延迟，Java 11+)
    /// </summary>
    ZGC,

    /// <summary>
    /// Shenandoah GC (低延迟，Java 12+)
    /// </summary>
    Shenandoah,

    /// <summary>
    /// Parallel GC (吞吐量优先，JDK 8默认)
    /// </summary>
    Parallel,

    /// <summary>
    /// Serial GC (单线程，适合小内存)
    /// </summary>
    Serial,

    /// <summary>
    /// CMS GC (已废弃，Java 9移除)
    /// </summary>
    CMS
}
