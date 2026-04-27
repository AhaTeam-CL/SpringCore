# ModManager 使用指南

## 概述

`ModManager` 类提供了完整的 Forge 和 Fabric Mod 管理功能，包括：
- 获取 Mod 列表（支持 CurseForge 和 Modrinth）
- 获取指定 Mod 的版本列表
- 下载单个或批量 Mod（支持异步、并发）
- 获取 Forge/Fabric 加载器版本列表
- 下载和安装 Forge/Fabric

## 快速开始

### 1. 初始化 ModManager

```csharp
using SpringCore;
using SpringCore.Models;

var minecraftRoot = @"C:\Users\YourName\AppData\Roaming\.minecraft";
var modManager = new ModManager(minecraftRoot);
```

### 2. 获取 Mod 列表

#### 从 Modrinth 获取 Mods

```csharp
// 获取 Fabric Mods
var fabricMods = await modManager.GetModsFromModrinthAsync(
    "1.20.1",           // Minecraft 版本
    ModType.Fabric,     // Mod 类型
    "optimization",     // 搜索关键词（可选）
    50,                 // 返回数量限制
    log => Console.WriteLine(log)  // 日志回调
);

// 获取 Forge Mods
var forgeMods = await modManager.GetModsFromModrinthAsync(
    "1.12.2",
    ModType.Forge,
    "JEI",
    20,
    log => Console.WriteLine(log)
);
```

#### 获取本地已安装的 Mods

```csharp
var localMods = modManager.GetLocalMods("1.20.1");

foreach (var modFile in localMods)
{
    Console.WriteLine($"文件名: {modFile.Name}");
    Console.WriteLine($"大小: {modFile.Length / 1024.0:F2} KB");
}
```

### 3. 获取 Mod 版本列表

```csharp
var versions = await modManager.GetModVersionsFromModrinthAsync(
    "AANobbMI",      // 项目 ID（Sodium 的 ID）
    "1.20.1",        // Minecraft 版本
    ModType.Fabric,  // Mod 类型
    log => Console.WriteLine(log)
);

foreach (var version in versions)
{
    Console.WriteLine($"版本: {version.Version}");
    Console.WriteLine($"发布日期: {version.ReleaseDate:yyyy-MM-dd}");
    Console.WriteLine($"文件大小: {version.FileSize} bytes");
    Console.WriteLine($"下载 URL: {version.DownloadUrl}");
}
```

### 4. 下载 Mod

#### 下载单个 Mod

```csharp
await modManager.DownloadModAsync(
    "https://cdn.modrinth.com/data/xxx/version/xxx/mod.jar",  // 下载 URL
    @"C:\path\to\mods\mod.jar",                               // 保存路径
    progress =>
    {
        Console.Write($"\r下载进度: {progress.Percentage:F2}%");
    },
    (success, message) =>
    {
        Console.WriteLine($"\n{message}");
    },
    log => Console.WriteLine(log)
);
```

#### 并发下载多个 Mods

```csharp
var downloadTasks = new List<(string Url, string Path)>
{
    ("https://example.com/mod1.jar", @"C:\mods\mod1.jar"),
    ("https://example.com/mod2.jar", @"C:\mods\mod2.jar"),
    ("https://example.com/mod3.jar", @"C:\mods\mod3.jar"),
};

await modManager.DownloadModsConcurrentAsync(
    downloadTasks,
    maxConcurrent: 3,  // 最大并发数
    progress =>
    {
        Console.Write($"\r下载中: {progress.FileName} - {progress.Percentage:F2}%");
    },
    (success, message) =>
    {
        Console.WriteLine($"\n{message}");
    },
    log => Console.WriteLine(log)
);
```

### 5. 获取 Forge/Fabric 版本列表

#### 获取 Fabric 版本

```csharp
var fabricVersions = await modManager.GetFabricVersionsAsync(
    "1.20.1",
    log => Console.WriteLine(log)
);

foreach (var version in fabricVersions)
{
    Console.WriteLine($"Fabric 版本: {version.Version}");
    Console.WriteLine($"推荐版本: {version.IsRecommended}");
    Console.WriteLine($"发布时间: {version.ReleaseTime:yyyy-MM-dd}");
}
```

#### 获取 Forge 版本

```csharp
var forgeVersions = await modManager.GetForgeVersionsAsync(
    "1.12.2",
    log => Console.WriteLine(log)
);
```

### 6. 下载和安装 Forge/Fabric

#### 下载 Forge 安装器

```csharp
await modManager.DownloadForgeInstallerAsync(
    "1.12.2",                          // Minecraft 版本
    "14.23.5.2860",                    // Forge 版本
    @"C:\temp\forge-installer.jar",    // 保存路径
    progress =>
    {
        Console.Write($"\r下载进度: {progress.Percentage:F2}%");
    },
    (success, message) =>
    {
        Console.WriteLine($"\n{message}");
    },
    log => Console.WriteLine(log)
);
```

#### 安装 Forge

```csharp
var success = await modManager.InstallForgeAsync(
    "1.12.2",
    "14.23.5.2860",
    @"C:\temp\forge-installer.jar",
    log => Console.WriteLine(log)
);

if (success)
{
    Console.WriteLine("Forge 安装成功!");
}
```

#### 下载 Fabric 安装器

```csharp
await modManager.DownloadFabricInstallerAsync(
    "1.20.1",
    "0.15.0",
    @"C:\temp\fabric-installer.jar",
    progress =>
    {
        Console.Write($"\r下载进度: {progress.Percentage:F2}%");
    },
    (success, message) =>
    {
        Console.WriteLine($"\n{message}");
    },
    log => Console.WriteLine(log)
);
```

## 完整示例

```csharp
using SpringCore;
using SpringCore.Models;

class Program
{
    static async Task Main(string[] args)
    {
        var minecraftRoot = @"C:\Users\YourName\AppData\Roaming\.minecraft";
        var modManager = new ModManager(minecraftRoot);
        
        // 1. 获取 Fabric Mods
        Console.WriteLine("正在获取 Fabric Mods...");
        var mods = await modManager.GetModsFromModrinthAsync(
            "1.20.1",
            ModType.Fabric,
            "optimization",
            10
        );
        
        Console.WriteLine($"找到 {mods.Count} 个 Mods\n");
        
        // 2. 选择第一个 Mod 并获取其版本
        if (mods.Any())
        {
            var selectedMod = mods.First();
            Console.WriteLine($"获取 {selectedMod.Name} 的版本列表...");
            
            var versions = await modManager.GetModVersionsFromModrinthAsync(
                selectedMod.ModId,
                "1.20.1",
                ModType.Fabric
            );
            
            // 3. 下载最新版本
            if (versions.Any())
            {
                var latestVersion = versions.First();
                var modsDir = Path.Combine(minecraftRoot, "versions", "1.20.1", "mods");
                Directory.CreateDirectory(modsDir);
                
                var savePath = Path.Combine(modsDir, $"{selectedMod.Name}-{latestVersion.Version}.jar");
                
                Console.WriteLine($"正在下载 {latestVersion.Version}...");
                await modManager.DownloadModAsync(
                    latestVersion.DownloadUrl,
                    savePath,
                    progress =>
                    {
                        Console.Write($"\r下载进度: {progress.Percentage:F2}%");
                    },
                    (success, message) =>
                    {
                        Console.WriteLine($"\n{message}");
                    }
                );
            }
        }
    }
}
```

## 注意事项

1. **API 限制**：
   - Modrinth API 无需认证即可使用
   - CurseForge API 需要注册开发者账号获取 API Key

2. **并发下载**：
   - 建议 `maxConcurrent` 设置为 3-5，避免过多并发导致网络问题
   - 可根据网络状况调整

3. **文件验证**：
   - 下载的 Mod 文件会自动保存到指定路径
   - 建议在下载前检查文件是否已存在

4. **错误处理**：
   - 所有异步方法都包含异常处理
   - 通过 `completeCallback` 返回成功/失败状态

5. **日志记录**：
   - 所有操作都会记录到日志文件
   - 日志文件位于 `logs/mod_manager_YYYYMMDD.log`

## API 参考

### ModManager 类

| 方法 | 说明 |
|------|------|
| `GetModsFromCurseForgeAsync` | 从 CurseForge 获取 Mod 列表 |
| `GetModsFromModrinthAsync` | 从 Modrinth 获取 Mod 列表 |
| `GetLocalMods` | 获取本地已安装的 Mod |
| `GetModVersionsFromModrinthAsync` | 获取 Mod 版本列表 |
| `DownloadModAsync` | 下载单个 Mod |
| `DownloadModsConcurrentAsync` | 并发下载多个 Mod |
| `GetForgeVersionsAsync` | 获取 Forge 版本列表 |
| `GetFabricVersionsAsync` | 获取 Fabric 版本列表 |
| `DownloadForgeInstallerAsync` | 下载 Forge 安装器 |
| `DownloadFabricInstallerAsync` | 下载 Fabric 安装器 |
| `InstallForgeAsync` | 安装 Forge |
| `InstallFabricAsync` | 安装 Fabric |

### 数据模型

- `ModInfo`: Mod 基本信息
- `ModVersionInfo`: Mod 版本信息
- `LoaderInfo`: Forge/Fabric 加载器信息
- `ModType`: Mod 类型枚举（Forge, Fabric, NeoForge）

## 许可证

本项目遵循 MIT 许可证。
