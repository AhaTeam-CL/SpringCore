# GC回收器配置指南

## 概述

SpringCore支持多种JVM垃圾回收器（GC），可以根据不同的使用场景选择最适合的GC策略。默认使用**G1GC**。

## 支持的GC类型

### 1. G1GC (默认) ⭐
- **适用场景**: 大多数Minecraft游戏场景
- **Java版本**: Java 8+
- **特点**: 
  - 平衡吞吐量和延迟
  - 自动调整堆分区
  - 可预测的停顿时间
- **推荐**: ✅ 90%的用户应该使用这个

```csharp
var config = new LaunchConfig
{
    // ... 其他配置
    GarbageCollector = GarbageCollectorType.G1GC  // 默认值，可不设置
};
```

### 2. ZGC
- **适用场景**: 大型服务器、超低延迟需求
- **Java版本**: Java 11+ (分代ZGC需要Java 21+)
- **特点**:
  - 超低延迟 (<10ms)
  - 支持TB级堆内存
  - 并发标记和整理
- **推荐**: 高配服务器或Java 21+用户

```csharp
var config = new LaunchConfig
{
    // ... 其他配置
    GarbageCollector = GarbageCollectorType.ZGC
};
```

### 3. Shenandoah
- **适用场景**: ZGC的替代方案
- **Java版本**: Java 12+
- **特点**:
  - 低延迟
  - 并发压缩
  - 独立于堆大小
- **推荐**: 喜欢尝试新技术的用户

```csharp
var config = new LaunchConfig
{
    // ... 其他配置
    GarbageCollector = GarbageCollectorType.Shenandoah
};
```

### 4. Parallel GC
- **适用场景**: 吞吐量优先的场景
- **Java版本**: Java 8+ (JDK 8默认)
- **特点**:
  - 高吞吐量
  - 多线程并行收集
  - 较长的停顿时间
- **推荐**: 批处理任务或不关心卡顿的场景

```csharp
var config = new LaunchConfig
{
    // ... 其他配置
    GarbageCollector = GarbageCollectorType.Parallel
};
```

### 5. Serial GC
- **适用场景**: 小内存环境
- **Java版本**: Java 8+
- **特点**:
  - 单线程收集
  - 简单高效
  - 适合<512MB内存
- **推荐**: 极低配置设备

```csharp
var config = new LaunchConfig
{
    // ... 其他配置
    GarbageCollector = GarbageCollectorType.Serial
};
```

### 6. CMS (已废弃)
- **适用场景**: 旧版Java兼容性
- **Java版本**: Java 8 (Java 9移除)
- **特点**:
  - 并发标记清除
  - 已废弃
  - 不推荐使用
- **推荐**: ❌ 不建议使用

```csharp
var config = new LaunchConfig
{
    // ... 其他配置
    GarbageCollector = GarbageCollectorType.CMS  // 仅用于兼容
};
```

## 快速开始

### 基本用法

```csharp
using SpringCore;
using SpringCore.Models;

// 创建配置（默认使用G1GC）
var config = new LaunchConfig
{
    MinecraftRoot = @"C:\Users\YourName\.minecraft",
    Version = "1.20.1",
    Account = new OfflineAccount("Player"),
    JavaPath = "java",
    MaxMemory = 4096,
    MinMemory = 512,
    GarbageCollector = GarbageCollectorType.G1GC  // 可选，默认为G1GC
};

var launcher = new Launcher(config);
var process = await launcher.LaunchAsync();
```

### 切换GC

```csharp
// 方式1: 在创建配置时指定
var config = new LaunchConfig
{
    // ...
    GarbageCollector = GarbageCollectorType.ZGC
};

// 方式2: 修改现有配置
config.GarbageCollector = GarbageCollectorType.Shenandoah;
var newLauncher = new Launcher(config);
```

## GC选择建议

### 根据内存大小

| 内存大小 | 推荐GC | 说明 |
|---------|--------|------|
| < 512MB | Serial | 单线程足够 |
| 512MB - 2GB | G1GC | 平衡性能 |
| 2GB - 8GB | G1GC | 最佳选择 |
| > 8GB | ZGC/G1GC | 大内存优化 |

### 根据Java版本

| Java版本 | 推荐GC | 原因 |
|---------|--------|------|
| Java 8 | G1GC | 稳定成熟 |
| Java 11 | G1GC | 改进的G1 |
| Java 17 | G1GC | 进一步优化 |
| Java 21+ | ZGC | 分代ZGC可用 |

### 根据使用场景

| 场景 | 推荐GC | 原因 |
|------|--------|------|
| 单人游戏 | G1GC | 平衡体验 |
| 多人服务器 | G1GC/ZGC | 低延迟 |
| 模组包(大量Mod) | G1GC | 稳定性好 |
| 极限性能 | ZGC | 最低延迟 |
| 老旧设备 | Serial | 资源占用少 |

## GC参数详解

### G1GC参数
```
-XX:+UseG1GC                  # 启用G1GC
-XX:MaxGCPauseMillis=50       # 最大GC停顿时间(ms)
-XX:G1NewSizePercent=20       # 新生代最小占比(%)
-XX:G1ReservePercent=20       # 保留空间占比(%)
-XX:G1HeapRegionSize=32M      # 堆区域大小
-XX:+PerfDisableSharedMem     # 禁用共享内存性能数据
-XX:MinHeapFreeRatio=25       # 最小空闲堆比例(%)
-XX:MaxHeapFreeRatio=40       # 最大空闲堆比例(%)
```

### ZGC参数
```
-XX:+UseZGC                   # 启用ZGC
-XX:+ZGenerational            # 启用分代ZGC (Java 21+)
-XX:ConcGCThreads=2           # 并发GC线程数
```

### Shenandoah参数
```
-XX:+UseShenandoahGC          # 启用Shenandoah
-XX:ShenandoahGCHeuristics=compact  # 启发式算法
-XX:ConcGCThreads=2           # 并发GC线程数
```

### Parallel GC参数
```
-XX:+UseParallelGC            # 启用Parallel GC
-XX:ParallelGCThreads=4       # 并行GC线程数
-XX:MaxGCPauseMillis=100      # 最大GC停顿时间
```

### Serial GC参数
```
-XX:+UseSerialGC              # 启用Serial GC
# 无额外参数，最简单
```

### CMS参数 (已废弃)
```
-XX:+UseConcMarkSweepGC       # 启用CMS
-XX:ParallelGCThreads=4       # 并行线程数
-XX:ConcGCThreads=2           # 并发线程数
-XX:+CMSClassUnloadingEnabled # 启用类卸载
```

## 性能调优建议

### 1. 监控GC性能
```csharp
// 添加GC日志参数
config.ExtraJvmArgs.Add("-Xlog:gc*:file=gc.log:time,uptime:filecount=5,filesize=10m");
```

### 2. 根据实际表现调整
- 如果卡顿频繁 → 降低 `MaxGCPauseMillis`
- 如果CPU占用高 → 减少 `ParallelGCThreads`
- 如果内存碎片多 → 增加 `G1HeapRegionSize`

### 3. 测试不同GC
```csharp
// 测试不同GC的性能
var gcTypes = new[] { 
    GarbageCollectorType.G1GC,
    GarbageCollectorType.ZGC,
    GarbageCollectorType.Shenandoah 
};

foreach (var gc in gcTypes)
{
    config.GarbageCollector = gc;
    // 运行游戏并观察性能
}
```

## 常见问题

### Q: 我应该使用哪个GC？
**A**: 90%的情况下使用默认的G1GC即可。如果有特殊需求：
- 追求极致低延迟 → ZGC
- Java 8老版本 → G1GC或Parallel
- 内存很小 → Serial

### Q: ZGC真的比G1GC好吗？
**A**: 不一定。ZGC的优势在于超低延迟，但：
- 需要Java 11+ (最好Java 21+)
- 对小游戏可能没有明显优势
- G1GC更成熟稳定

### Q: 如何知道当前使用的是哪个GC？
**A**: 启动时添加参数：
```
-XX:+PrintGCDetails
```
或在运行时查看JVM信息。

### Q: CMS为什么被标记为废弃？
**A**: CMS在Java 9中被标记为废弃，Java 14中移除。原因：
- G1GC已经超越CMS
- 维护成本高
- 有内存碎片问题

## 示例代码

### 完整配置示例
```csharp
var config = new LaunchConfig
{
    MinecraftRoot = @"C:\Users\Player\.minecraft",
    Version = "1.20.1",
    Account = new OfflineAccount("Steve"),
    JavaPath = @"C:\Program Files\Java\jdk-21\bin\java.exe",
    MaxMemory = 8192,
    MinMemory = 4096,
    WindowWidth = 1920,
    WindowHeight = 1080,
    
    // 使用ZGC获得最低延迟
    GarbageCollector = GarbageCollectorType.ZGC,
    
    // 额外的JVM优化参数
    ExtraJvmArgs = new List<string>
    {
        "-XX:+AlwaysPreTouch",      // 预分配内存
        "-Dfml.ignorePatchDiscrepancies=True"
    }
};

var launcher = new Launcher(config);
var process = await launcher.LaunchAsync(log => Console.WriteLine(log));
```

### 动态切换GC
```csharp
public class GameLauncher
{
    private LaunchConfig _config;
    
    public void SwitchGc(GarbageCollectorType newGc)
    {
        _config.GarbageCollector = newGc;
        Console.WriteLine($"已切换到: {newGc}");
        
        // 重新启动游戏以应用新GC
        // 注意: 需要重启JVM才能生效
    }
}
```

## 总结

- ✅ **默认推荐**: G1GC（适合绝大多数场景）
- 🚀 **高性能**: ZGC（Java 21+，超低延迟）
- 🔧 **实验性**: Shenandoah（ZGC替代品）
- 📊 **吞吐量**: Parallel（不关心卡顿）
- 💾 **小内存**: Serial（<512MB）
- ⚠️ **已废弃**: CMS（不推荐使用）

选择合适的GC可以显著提升游戏体验，但大多数情况下默认的G1GC已经是最佳选择。
