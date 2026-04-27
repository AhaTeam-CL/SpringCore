using SpringCore;
using SpringCore.Models;

namespace Test;

/// <summary>
/// Mod管理器测试示例
/// </summary>
public class ModManagerTest
{
    /// <summary>
    /// 测试获取Fabric Mod列表
    /// </summary>
    public static async Task TestGetFabricMods()
    {
        Console.WriteLine("=== 测试: 获取Fabric Mod列表 ===");
        
        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var modManager = new ModManager(minecraftRoot);

        // 从Modrinth获取Fabric Mods
        var mods = await modManager.GetModsFromModrinthAsync(
            "1.20.1",
            ModType.Fabric,
            searchFilter: "optimization",
            limit: 10,
            log => Console.WriteLine($"[日志] {log}")
        );

        Console.WriteLine($"\n找到 {mods.Count} 个Mods:\n");
        foreach (var mod in mods.Take(5))
        {
            Console.WriteLine($"  名称: {mod.Name}");
            Console.WriteLine($"  ID: {mod.ModId}");
            Console.WriteLine($"  作者: {mod.Author}");
            Console.WriteLine($"  下载量: {mod.DownloadCount}");
            Console.WriteLine($"  项目页面: {mod.ProjectUrl}");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// 测试获取Mod版本列表
    /// </summary>
    public static async Task TestGetModVersions()
    {
        Console.WriteLine("=== 测试: 获取Mod版本列表 ===");
        
        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var modManager = new ModManager(minecraftRoot);

        // 以Sodium为例（需要实际的project_id）
        var versions = await modManager.GetModVersionsFromModrinthAsync(
            "AANobbMI", // Sodium的project_id
            "1.20.1",
            ModType.Fabric,
            log => Console.WriteLine($"[日志] {log}")
        );

        Console.WriteLine($"\n找到 {versions.Count} 个版本:\n");
        foreach (var version in versions.Take(5))
        {
            Console.WriteLine($"  版本: {version.Version}");
            Console.WriteLine($"  MC版本: {version.MinecraftVersion}");
            Console.WriteLine($"  发布日期: {version.ReleaseDate:yyyy-MM-dd}");
            Console.WriteLine($"  文件大小: {version.FileSize / 1024.0:F2} KB");
            Console.WriteLine($"  稳定版: {version.IsStable}");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// 测试下载单个Mod
    /// </summary>
    public static async Task TestDownloadMod()
    {
        Console.WriteLine("=== 测试: 下载单个Mod ===");
        
        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var modManager = new ModManager(minecraftRoot);
        var version = "1.20.1";
        var modsDir = Path.Combine(minecraftRoot, "versions", version, "mods");

        // 确保目录存在
        Directory.CreateDirectory(modsDir);

        // 下载示例Mod（这里使用一个假设的URL）
        var downloadUrl = "https://cdn.modrinth.com/data/AANobbMI/versions/example/sodium.jar";
        var savePath = Path.Combine(modsDir, "test-mod.jar");

        await modManager.DownloadModAsync(
            downloadUrl,
            savePath,
            progress =>
            {
                Console.Write($"\r下载进度: {progress.FileName} - {progress.Percentage:F2}%");
            },
            (success, message) =>
            {
                Console.WriteLine($"\n{message}");
            },
            log => Console.WriteLine($"[日志] {log}")
        );
    }

    /// <summary>
    /// 测试并发下载多个Mods
    /// </summary>
    public static async Task TestDownloadMultipleMods()
    {
        Console.WriteLine("=== 测试: 并发下载多个Mods ===");
        
        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var modManager = new ModManager(minecraftRoot);
        var version = "1.20.1";
        var modsDir = Path.Combine(minecraftRoot, "versions", version, "mods");

        Directory.CreateDirectory(modsDir);

        // 准备下载任务列表
        var downloadTasks = new List<(string Url, string Path)>
        {
            ("https://example.com/mod1.jar", Path.Combine(modsDir, "mod1.jar")),
            ("https://example.com/mod2.jar", Path.Combine(modsDir, "mod2.jar")),
            ("https://example.com/mod3.jar", Path.Combine(modsDir, "mod3.jar")),
        };

        await modManager.DownloadModsConcurrentAsync(
            downloadTasks,
            maxConcurrent: 3,
            progress =>
            {
                Console.Write($"\r下载中: {progress.FileName} - {progress.Percentage:F2}%");
            },
            (success, message) =>
            {
                Console.WriteLine($"\n{message}");
            },
            log => Console.WriteLine($"[日志] {log}")
        );
    }

    /// <summary>
    /// 测试获取Fabric版本列表
    /// </summary>
    public static async Task TestGetFabricVersions()
    {
        Console.WriteLine("=== 测试: 获取Fabric版本列表 ===");
        
        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var modManager = new ModManager(minecraftRoot);

        var versions = await modManager.GetFabricVersionsAsync(
            "1.20.1",
            log => Console.WriteLine($"[日志] {log}")
        );

        Console.WriteLine($"\n找到 {versions.Count} 个Fabric版本:\n");
        foreach (var version in versions.Take(5))
        {
            Console.WriteLine($"  Fabric版本: {version.Version}");
            Console.WriteLine($"  MC版本: {version.MinecraftVersion}");
            Console.WriteLine($"  发布时间: {version.ReleaseTime:yyyy-MM-dd}");
            Console.WriteLine($"  推荐版本: {version.IsRecommended}");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// 测试下载Fabric安装器
    /// </summary>
    public static async Task TestDownloadFabricInstaller()
    {
        Console.WriteLine("=== 测试: 下载Fabric安装器 ===");
        
        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var modManager = new ModManager(minecraftRoot);
        var installerPath = Path.Combine(minecraftRoot, "fabric-installer.jar");

        await modManager.DownloadFabricInstallerAsync(
            "1.20.1",
            "0.15.0", // Fabric loader版本
            installerPath,
            progress =>
            {
                Console.Write($"\r下载进度: {progress.Percentage:F2}%");
            },
            (success, message) =>
            {
                Console.WriteLine($"\n{message}");
            },
            log => Console.WriteLine($"[日志] {log}")
        );
    }

    /// <summary>
    /// 测试获取本地Mods
    /// </summary>
    public static void TestGetLocalMods()
    {
        Console.WriteLine("=== 测试: 获取本地Mods ===");
        
        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var modManager = new ModManager(minecraftRoot);

        var localMods = modManager.GetLocalMods(
            "1.20.1",
            log => Console.WriteLine($"[日志] {log}")
        );

        Console.WriteLine($"\n找到 {localMods.Count} 个本地Mod文件:\n");
        foreach (var modFile in localMods)
        {
            Console.WriteLine($"  文件名: {modFile.Name}");
            Console.WriteLine($"  大小: {modFile.Length / 1024.0:F2} KB");
            Console.WriteLine($"  修改时间: {modFile.LastWriteTime:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// 运行所有测试
    /// </summary>
    public static async Task RunAllTests()
    {
        try
        {
            await TestGetFabricMods();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            await TestGetModVersions();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            await TestGetFabricVersions();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            TestGetLocalMods();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 以下测试需要有效的URL，取消注释后请替换为真实URL
            // await TestDownloadMod();
            // Console.WriteLine("\n" + new string('=', 50) + "\n");

            // await TestDownloadMultipleMods();
            // Console.WriteLine("\n" + new string('=', 50) + "\n");

            // await TestDownloadFabricInstaller();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"测试失败: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
}
