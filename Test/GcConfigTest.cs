using SpringCore;
using SpringCore.Models;

namespace Test;

/// <summary>
/// GC回收器配置测试
/// </summary>
public class GcConfigTest
{
    /// <summary>
    /// 测试不同的GC配置
    /// </summary>
    public static void TestGcConfigurations()
    {
        Console.WriteLine("=== GC回收器配置测试 ===\n");

        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var version = "1.20.1";

        // 测试各种GC配置
        var gcTypes = new[]
        {
            GarbageCollectorType.G1GC,
            GarbageCollectorType.ZGC,
            GarbageCollectorType.Shenandoah,
            GarbageCollectorType.Parallel,
            GarbageCollectorType.Serial,
            GarbageCollectorType.CMS
        };

        foreach (var gcType in gcTypes)
        {
            Console.WriteLine($"\n--- {gcType} ---");
            
            var config = new LaunchConfig
            {
                MinecraftRoot = minecraftRoot,
                Version = version,
                Account = new OfflineAccount("Player"),
                JavaPath = "java",
                MaxMemory = 4096,
                MinMemory = 512,
                GarbageCollector = gcType  // 设置GC类型
            };

            var launcher = new Launcher(config);
            var jvmArgs = launcher.BuildJvmArguments();
            
            // 提取GC相关参数
            var gcParams = ExtractGcParams(jvmArgs);
            Console.WriteLine($"GC参数: {gcParams}");
        }
    }

    /// <summary>
    /// 从JVM参数中提取GC相关参数
    /// </summary>
    private static string ExtractGcParams(string jvmArgs)
    {
        var gcKeywords = new[]
        {
            "UseG1GC", "UseZGC", "UseShenandoahGC", "UseParallelGC", 
            "UseSerialGC", "UseConcMarkSweepGC", "MaxGCPauseMillis",
            "G1NewSizePercent", "G1ReservePercent", "G1HeapRegionSize",
            "ParallelGCThreads", "ConcGCThreads", "ZGenerational"
        };

        var args = jvmArgs.Split(' ');
        var gcParams = new List<string>();

        foreach (var arg in args)
        {
            foreach (var keyword in gcKeywords)
            {
                if (arg.Contains(keyword))
                {
                    gcParams.Add(arg.Trim('"'));
                    break;
                }
            }
        }

        return string.Join(" ", gcParams);
    }

    /// <summary>
    /// 演示如何切换GC
    /// </summary>
    public static void DemonstrateGcSwitching()
    {
        Console.WriteLine("\n\n=== GC切换演示 ===\n");

        var config = new LaunchConfig
        {
            MinecraftRoot = @"C:\Users\Test\.minecraft",
            Version = "1.20.1",
            Account = new OfflineAccount("Player"),
            JavaPath = "java",
            MaxMemory = 8192,
            MinMemory = 4096,
            GarbageCollector = GarbageCollectorType.G1GC  // 默认G1GC
        };

        var launcher = new Launcher(config);
        
        Console.WriteLine("当前配置: G1GC (默认)");
        Console.WriteLine($"JVM参数包含: {launcher.BuildJvmArguments().Contains("UseG1GC")}\n");

        // 切换到ZGC
        config.GarbageCollector = GarbageCollectorType.ZGC;
        launcher = new Launcher(config);
        
        Console.WriteLine("切换到: ZGC");
        Console.WriteLine($"JVM参数包含: {launcher.BuildJvmArguments().Contains("UseZGC")}\n");

        // 切换到Parallel GC
        config.GarbageCollector = GarbageCollectorType.Parallel;
        launcher = new Launcher(config);
        
        Console.WriteLine("切换到: Parallel GC");
        Console.WriteLine($"JVM参数包含: {launcher.BuildJvmArguments().Contains("UseParallelGC")}\n");
    }

    /// <summary>
    /// 根据Java版本推荐GC
    /// </summary>
    public static void RecommendGcByJavaVersion()
    {
        Console.WriteLine("\n\n=== 根据Java版本推荐GC ===\n");

        var recommendations = new Dictionary<string, GarbageCollectorType>
        {
            { "Java 8", GarbageCollectorType.G1GC },
            { "Java 11", GarbageCollectorType.G1GC },
            { "Java 17", GarbageCollectorType.G1GC },
            { "Java 21+", GarbageCollectorType.ZGC }
        };

        foreach (var (javaVersion, recommendedGc) in recommendations)
        {
            Console.WriteLine($"{javaVersion,-12} -> 推荐: {recommendedGc}");
        }

        Console.WriteLine("\n说明:");
        Console.WriteLine("- G1GC: 适合大多数场景，平衡吞吐量和延迟");
        Console.WriteLine("- ZGC: 超低延迟（<10ms），适合大型服务器");
        Console.WriteLine("- Shenandoah: 低延迟，ZGC的替代方案");
        Console.WriteLine("- Parallel: 吞吐量优先，适合批处理");
        Console.WriteLine("- Serial: 单线程，仅适合小内存(<512MB)");
        Console.WriteLine("- CMS: 已废弃，不推荐使用");
    }

    /// <summary>
    /// 运行所有GC测试
    /// </summary>
    public static void RunAllTests()
    {
        try
        {
            TestGcConfigurations();
            DemonstrateGcSwitching();
            RecommendGcByJavaVersion();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"测试失败: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
}
