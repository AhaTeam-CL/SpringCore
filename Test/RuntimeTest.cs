using SpringCore;
using SpringCore.Models;

namespace Test;

/// <summary>
/// 运行时管理器测试
/// </summary>
public class RuntimeTest
{
    /// <summary>
    /// 测试运行时管理功能
    /// </summary>
    public static async Task TestRuntimeManager()
    {
        Console.WriteLine("=== 运行时管理器测试 ===\n");

        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var version = "1.12.2";

        var config = new LaunchConfig
        {
            MinecraftRoot = minecraftRoot,
            Version = version,
            Account = new OfflineAccount("Player"),
            JavaPath = @"C:\Program Files\Eclipse Adoptium\jdk-21.0.10.7-hotspot\bin\java.exe",
            MaxMemory = 2048,
            MinMemory = 512,
            GarbageCollector = GarbageCollectorType.G1GC
        };

        var runtimeManager = new RuntimeManager(config);

        // 订阅事件
        runtimeManager.GameStateChanged += (sender, e) =>
        {
            Console.WriteLine($"\n[状态改变] {e.OldState} -> {e.NewState} ({e.Timestamp:HH:mm:ss})");
        };

        runtimeManager.GameExited += (sender, e) =>
        {
            Console.WriteLine($"\n[游戏退出] 退出码: {e.ExitCode}, 崩溃: {e.Crashed}");
            if (e.Uptime.HasValue)
            {
                Console.WriteLine($"[游戏退出] 运行时长: {e.Uptime.Value}");
            }
        };

        runtimeManager.LogOutput += (sender, e) =>
        {
            // 过滤显示重要日志
            if (e.Message.Contains("[INFO]") || 
                e.Message.Contains("Done") || 
                e.Message.Contains("ERROR"))
            {
                Console.WriteLine($"[游戏日志] {e.Message}");
            }
        };

        try
        {
            // 1. 启动游戏
            Console.WriteLine("1. 启动游戏...");
            var started = await runtimeManager.StartAsync(log => Console.WriteLine($"  [启动] {log}"));
            
            if (!started)
            {
                Console.WriteLine("启动失败!");
                return;
            }

            // 2. 监控游戏状态
            Console.WriteLine("\n2. 监控游戏状态...");
            await Task.Delay(3000); // 等待3秒

            // 3. 获取进程信息
            Console.WriteLine("\n3. 获取进程信息:");
            var processInfo = runtimeManager.GetProcessInfo();
            if (processInfo != null)
            {
                Console.WriteLine(processInfo.ToString());
            }

            // 4. 定期检查状态
            Console.WriteLine("\n4. 实时监控 (10秒):");
            for (int i = 0; i < 10; i++)
            {
                if (!runtimeManager.IsRunning)
                {
                    Console.WriteLine("游戏已退出");
                    break;
                }

                var memUsage = runtimeManager.GetMemoryUsage();
                var cpuUsage = runtimeManager.GetCpuUsage();
                var isResponding = runtimeManager.IsResponding();
                var uptime = runtimeManager.GetUptime();

                Console.Write($"\r   [{i + 1}s] 内存: {memUsage}MB | CPU: {cpuUsage:F1}% | 响应: {isResponding} | 时长: {uptime?.ToString(@"mm\:ss")}");
                
                await Task.Delay(1000);
            }

            Console.WriteLine("\n\n5. 测试窗口操作...");
            var broughtToFront = runtimeManager.BringToFront();
            Console.WriteLine($"   窗口置顶: {(broughtToFront ? "成功" : "失败")}");

            // 6. 检测崩溃
            Console.WriteLine("\n6. 崩溃检测:");
            var crashed = runtimeManager.DetectCrash();
            Console.WriteLine($"   是否崩溃: {(crashed ? "是" : "否")}");

            // 7. 等待用户输入后停止
            Console.WriteLine("\n7. 按任意键停止游戏...");
            Console.ReadKey();

            Console.WriteLine("\n8. 停止游戏...");
            runtimeManager.Stop(force: false);

            // 8. 等待游戏退出
            Console.WriteLine("   等待游戏退出...");
            await runtimeManager.WaitForExitAsync(timeoutMs: 10000);
            
            Console.WriteLine("   游戏已停止");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n错误: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
        finally
        {
            runtimeManager.Dispose();
        }
    }

    /// <summary>
    /// 测试重启功能
    /// </summary>
    public static async Task TestRestart()
    {
        Console.WriteLine("\n\n=== 测试重启功能 ===\n");

        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var config = new LaunchConfig
        {
            MinecraftRoot = minecraftRoot,
            Version = "1.12.2",
            Account = new OfflineAccount("Player"),
            JavaPath = @"C:\Program Files\Eclipse Adoptium\jdk-21.0.10.7-hotspot\bin\java.exe",
            MaxMemory = 2048,
            MinMemory = 512
        };

        var runtimeManager = new RuntimeManager(config);

        try
        {
            // 启动游戏
            Console.WriteLine("启动游戏...");
            await runtimeManager.StartAsync();
            await Task.Delay(3000);

            // 重启游戏
            Console.WriteLine("\n重启游戏...");
            var restarted = await runtimeManager.RestartAsync(log => Console.WriteLine($"  {log}"));
            
            Console.WriteLine($"重启结果: {(restarted ? "成功" : "失败")}");

            await Task.Delay(2000);
            runtimeManager.Stop(force: true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"错误: {ex.Message}");
        }
        finally
        {
            runtimeManager.Dispose();
        }
    }

    /// <summary>
    /// 演示状态监控
    /// </summary>
    public static void DemonstrateStateMonitoring()
    {
        Console.WriteLine("\n\n=== 状态监控演示 ===\n");

        var minecraftRoot = Path.Combine(Directory.GetCurrentDirectory(), ".minecraft");
        var config = new LaunchConfig
        {
            MinecraftRoot = minecraftRoot,
            Version = "1.12.2",
            Account = new OfflineAccount("Player"),
            JavaPath = "java",
            MaxMemory = 1024,
            MinMemory = 512
        };

        var runtimeManager = new RuntimeManager(config);

        // 详细的状态变化日志
        runtimeManager.GameStateChanged += (sender, e) =>
        {
            var icon = e.NewState switch
            {
                GameState.Running => "✅",
                GameState.Stopped => "⏹️",
                GameState.Starting => "🚀",
                GameState.Error => "❌",
                _ => "ℹ️"
            };

            Console.WriteLine($"{icon} [{e.Timestamp:HH:mm:ss.fff}] {e.OldState,-10} → {e.NewState}");
        };

        Console.WriteLine("当前状态: " + runtimeManager.CurrentState);
        Console.WriteLine("是否运行: " + runtimeManager.IsRunning);
        Console.WriteLine("进程ID: " + runtimeManager.ProcessId);

        runtimeManager.Dispose();
    }

    /// <summary>
    /// 运行所有测试
    /// </summary>
    public static async Task RunAllTests()
    {
        try
        {
            DemonstrateStateMonitoring();
            await Task.Delay(1000);

            // 取消注释以运行完整测试（需要有效的Java路径）
            // await TestRuntimeManager();
            // await TestRestart();

            Console.WriteLine("\n提示: 要运行完整测试，请配置正确的Java路径并取消注释相关代码");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"测试失败: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
}
