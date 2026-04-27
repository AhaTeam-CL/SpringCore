using SpringCore;
using SpringCore.Models;

// 选择要运行的测试
Console.WriteLine("请选择测试类型:");
Console.WriteLine("1. 基础Minecraft测试");
Console.WriteLine("2. Mod管理器测试");
Console.Write("请输入选择 (1 或 2): ");

var choice = Console.ReadLine();

switch (choice)
{
    case "1":
        await RunMinecraftTest();
        break;
    case "2":
        await RunModManagerTest();
        break;
    default:
        Console.WriteLine("无效选择，运行基础测试...");
        await RunMinecraftTest();
        break;
}

Console.WriteLine("\n按任意键退出...");
Console.ReadKey();

async Task RunMinecraftTest()
{
    // 1. 初始化 Minecraft 目录结构(支持版本隔离)
    Console.WriteLine("=== 初始化 Minecraft 目录 ===");
    var minecraftRoot = MinecraftUtil.InitializeMinecraftDirectory(
        logCallback: log => Console.WriteLine($"[初始化] {log}")
    );
    Console.WriteLine($"Minecraft根目录: {minecraftRoot}\n");

    // 2. 初始化指定版本的隔离目录
    Console.WriteLine("=== 初始化版本目录 ===");
    var versionId = "1.12.2";
    MinecraftUtil.InitializeVersionDirectory(minecraftRoot, versionId,
        log => Console.WriteLine($"[版本初始化] {log}")
    );
    Console.WriteLine();

    // 3. 获取所有可用版本
    Console.WriteLine("=== 可用版本列表 ===");
    var versions = MinecraftUtil.GetGameVersionList(minecraftRoot);
    if (versions.Count == 0)
    {
        Console.WriteLine("未找到任何版本，开始下载...");
        
        // 4. 下载指定版本
        await MinecraftUtil.DownloadMinecraftAsync(
            minecraftRoot,
            versionId,
            progress =>
            {
                if (progress.TotalFiles > 0)
                {
                    Console.Write($"\r下载进度: [{progress.CompletedFiles}/{progress.TotalFiles}] {progress.FileName} - {progress.Percentage:F2}%");
                }
                else
                {
                    Console.Write($"\r下载中: {progress.FileName} - {progress.Percentage:F2}%");
                }
            },
            (success, message) =>
            {
                Console.WriteLine($"\n{message}");
            },
            log => Console.WriteLine($"[下载日志] {log}")
        );
    }
    else
    {
        foreach (var version in versions)
        {
            Console.WriteLine($"  - {version}");
        }
    }
    Console.WriteLine();

    // 5. 配置启动器
    var config = new LaunchConfig
    {
        MinecraftRoot = minecraftRoot,
        Version = versionId,
        Account = new OfflineAccount("Player"),
        JavaPath = @"C:\Program Files\Eclipse Adoptium\jdk-21.0.10.7-hotspot\bin\java.exe",
        MaxMemory = 4096,
        MinMemory = 512,
        WindowWidth = 854,
        WindowHeight = 480,
    };

    // 6. 验证配置
    if (!config.Validate(out var errorMsg))
    {
        Console.WriteLine($"配置错误: {errorMsg}");
        return;
    }

    // 7. 启动游戏
    Console.WriteLine("=== 启动游戏 ===");
    var launcher = new Launcher(config);
    var process = await launcher.LaunchAsync(log => Console.WriteLine($"[启动日志] {log}"));

    if (process != null)
    {
        Console.WriteLine("\n按任意键退出...");
        Console.ReadKey();
    }
    else
    {
        Console.WriteLine("启动失败!");
    }
}

async Task RunModManagerTest()
{
    Console.WriteLine("=== Mod管理器测试 ===");
    var minecraftRoot = MinecraftUtil.InitializeMinecraftDirectory(
        logCallback: log => Console.WriteLine($"[初始化] {log}")
    );

    var modManager = new ModManager(minecraftRoot);

    // 测试获取Mod列表
    Console.WriteLine("\n1. 获取Mod列表 (从Modrinth)");
    var mods = await modManager.GetModsFromModrinthAsync(
        "1.12.2",
        ModType.Forge,
        "JEI",
        5,
        log => Console.WriteLine($"[Modrinth] {log}")
    );

    Console.WriteLine($"\n找到 {mods.Count} 个Mods:");
    foreach (var mod in mods.Take(3)) // 只显示前3个
    {
        Console.WriteLine($"  - {mod.Name} ({mod.ModId}): {mod.Description}");
    }

    // 测试获取版本列表
    if (mods.Any())
    {
        Console.WriteLine($"\n2. 获取 {mods.First().Name} 的版本列表");
        var versions = await modManager.GetModVersionsFromModrinthAsync(
            mods.First().ModId,
            "1.12.2",
            ModType.Forge,
            log => Console.WriteLine($"[版本] {log}")
        );

        Console.WriteLine($"找到 {versions.Count} 个版本:");
        foreach (var version in versions.Take(3))
        {
            Console.WriteLine($"  - {version.Version} ({version.ReleaseDate:yyyy-MM-dd}) - {version.FileSize} bytes");
        }
    }

    // 测试获取本地Mods
    Console.WriteLine("\n3. 获取本地Mods");
    var localMods = modManager.GetLocalMods("1.12.2", log => Console.WriteLine($"[本地] {log}"));
    Console.WriteLine($"本地找到 {localMods.Count} 个Mod文件");

    // 测试Forge版本获取
    Console.WriteLine("\n4. 获取Fabric版本列表");
    var fabricVersions = await modManager.GetFabricVersionsAsync("1.12.2", log => Console.WriteLine($"[Fabric] {log}"));
    Console.WriteLine($"找到 {fabricVersions.Count} 个Fabric版本");
    foreach (var version in fabricVersions.Take(3))
    {
        Console.WriteLine($"  - {version.Version} (发布于 {version.ReleaseTime:yyyy-MM-dd})");
    }

    Console.WriteLine("\nMod管理器测试完成!");
}