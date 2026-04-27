# SpringCore 项目结构说明

## 核心库 (SpringCore/)

### 主要类文件

1. **ModManager.cs** ⭐ NEW
   - Forge/Fabric Mod管理器
   - 提供完整的Mod管理功能
   - 支持异步、并发下载

2. **Launcher.cs**
   - Minecraft启动器核心
   - 构建JVM参数和游戏参数
   - 启动游戏进程

3. **MinecraftUtil.cs**
   - Minecraft工具类
   - 目录初始化
   - 版本下载和管理

4. **ResourceManager.cs**
   - 资源管理器
   - 资源文件完整性检查
   - 资源下载和验证

5. **RuntimeManager.cs**
   - 运行时管理器
   - 监控游戏进程
   - 提供游戏状态查询

6. **JavaUtil.cs**
   - Java工具类
   - Java版本检测和管理

### 数据模型 (Models/)

1. **ModInfo.cs** ⭐ NEW
   - ModInfo: Mod基本信息
   - ModVersionInfo: Mod版本信息
   - LoaderInfo: 加载器信息
   - ModType: Mod类型枚举

2. **LaunchConfig.cs**
   - 启动配置类
   - 包含所有启动所需参数

3. **VersionInfo.cs**
   - version.json模型
   - 库信息、下载信息等

4. **AssetInfo.cs**
   - 资源索引模型
   - 下载进度和回调委托

5. **Account.cs**
   - 账户基类
   - 离线账户和微软账户

## 测试项目 (Test/)

1. **Program.cs**
   - 主测试程序
   - 可选择运行不同测试

2. **ModManagerTest.cs** ⭐ NEW
   - Mod管理器完整测试
   - 包含所有功能的示例代码

## 文档

1. **MOD_MANAGER_README.md** ⭐ NEW
   - ModManager详细使用指南
   - 包含完整代码示例

2. **QUICK_REFERENCE.md** ⭐ NEW
   - 快速参考卡片
   - 常用API速查

3. **FORGE_FABRIC_IMPLEMENTATION.md** ⭐ NEW
   - 实现总结文档
   - 功能列表和技术特点

## 新增功能总结

### ✅ 已完成的功能

#### Mod管理
- [x] 从Modrinth获取Mod列表
- [x] 从CurseForge获取Mod列表（框架）
- [x] 获取本地已安装的Mods
- [x] 获取指定Mod的版本列表
- [x] 下载单个Mod（异步）
- [x] 并发下载多个Mods
- [x] 进度回调支持
- [x] 完成回调支持

#### Forge管理
- [x] 获取Forge版本列表
- [x] 下载Forge安装器
- [x] 安装Forge到指定版本

#### Fabric管理
- [x] 获取Fabric版本列表
- [x] 下载Fabric安装器
- [x] 安装Fabric到指定版本

#### 技术特性
- [x] 完全异步操作（async/await）
- [x] 并发控制（SemaphoreSlim）
- [x] 实时进度报告
- [x] 完善的错误处理
- [x] 日志记录
- [x] 灵活的回调机制

## API 概览

### ModManager 主要方法

```csharp
// Mod查询
GetModsFromModrinthAsync(...)
GetModsFromCurseForgeAsync(...)
GetLocalMods(...)
GetModVersionsFromModrinthAsync(...)

// Mod下载
DownloadModAsync(...)
DownloadModsConcurrentAsync(...)

// Forge管理
GetForgeVersionsAsync(...)
DownloadForgeInstallerAsync(...)
InstallForgeAsync(...)

// Fabric管理
GetFabricVersionsAsync(...)
DownloadFabricInstallerAsync(...)
InstallFabricAsync(...)
```

### 数据模型

```csharp
ModInfo              // Mod基本信息
ModVersionInfo       // Mod版本信息
LoaderInfo          // 加载器信息
ModType             // 枚举: Forge, Fabric, NeoForge
```

## 使用示例

### 基础用法
```csharp
var modManager = new ModManager(minecraftRoot);

// 获取Mods
var mods = await modManager.GetModsFromModrinthAsync(
    "1.20.1", ModType.Fabric, "JEI"
);

// 下载Mod
await modManager.DownloadModAsync(url, path, progress, complete);
```

### 高级用法
```csharp
// 并发下载
var tasks = mods.Select(m => (m.DownloadUrl, m.SavePath)).ToList();
await modManager.DownloadModsConcurrentAsync(tasks, maxConcurrent: 5);

// 安装Forge
await modManager.DownloadForgeInstallerAsync(mcVer, forgeVer, path);
await modManager.InstallForgeAsync(mcVer, forgeVer, path);
```

## 编译状态

✅ 所有项目编译成功
- SpringCore (net8.0) ✓
- Test (net8.0) ✓
- SpringLauncher (net8.0-windows) ✓

## 下一步建议

1. **集成到SpringLauncher**
   - 在WPF界面中添加Mod管理页面
   - 显示Mod列表和下载进度
   - 提供Mod启用/禁用功能

2. **增强功能**
   - 添加Mod依赖解析
   - 实现Mod更新检查
   - 支持Mod配置文件管理

3. **性能优化**
   - 添加缓存机制
   - 优化并发策略
   - 实现断点续传

4. **用户体验**
   - 添加Mod预览图
   - 显示Mod兼容性信息
   - 提供Mod推荐列表

## 注意事项

1. **API限制**
   - Modrinth无需认证
   - CurseForge需要API Key

2. **网络要求**
   - 需要稳定的网络连接
   - 建议使用代理访问国外源

3. **存储空间**
   - Mods可能占用大量空间
   - 建议定期清理旧版本

4. **版本兼容**
   - 注意Mod与MC版本的兼容性
   - 注意Mod与加载器版本的兼容性

## 技术支持

如有问题，请参考：
- MOD_MANAGER_README.md - 详细文档
- QUICK_REFERENCE.md - 快速参考
- Test/ModManagerTest.cs - 完整示例
