# ModManager 快速参考

## 初始化
```csharp
var modManager = new ModManager(minecraftRoot);
```

## 获取Mods
```csharp
// 从Modrinth获取
var mods = await modManager.GetModsFromModrinthAsync(
    "1.20.1",           // MC版本
    ModType.Fabric,     // 类型
    "search term",      // 搜索词（可选）
    50                  // 数量限制
);

// 获取本地Mods
var localMods = modManager.GetLocalMods("1.20.1");
```

## 获取版本列表
```csharp
var versions = await modManager.GetModVersionsFromModrinthAsync(
    "projectId",        // 项目ID
    "1.20.1",          // MC版本
    ModType.Fabric
);
```

## 下载Mod
```csharp
// 单个下载
await modManager.DownloadModAsync(
    url, path, progressCallback, completeCallback
);

// 并发下载
await modManager.DownloadModsConcurrentAsync(
    tasks,              // List<(Url, Path)>
    maxConcurrent: 3,
    progressCallback,
    completeCallback
);
```

## Forge/Fabric管理
```csharp
// 获取版本列表
var fabricVersions = await modManager.GetFabricVersionsAsync("1.20.1");
var forgeVersions = await modManager.GetForgeVersionsAsync("1.12.2");

// 下载安装器
await modManager.DownloadFabricInstallerAsync(mcVer, loaderVer, path);
await modManager.DownloadForgeInstallerAsync(mcVer, loaderVer, path);

// 安装
await modManager.InstallFabricAsync(mcVer, loaderVer, installerPath);
await modManager.InstallForgeAsync(mcVer, loaderVer, installerPath);
```

## 回调示例
```csharp
// 进度回调
progress => {
    Console.Write($"\r{progress.FileName}: {progress.Percentage:F2}%");
}

// 完成回调
(success, message) => {
    Console.WriteLine(success ? $"✓ {message}" : $"✗ {message}");
}

// 日志回调
log => Console.WriteLine($"[LOG] {log}")
```
