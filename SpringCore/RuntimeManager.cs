using SpringCore.Models;
using System.Diagnostics;

namespace SpringCore;

/// <summary>
/// Minecraft运行时管理器
/// </summary>
public class RuntimeManager : IDisposable
{
    private Process? _gameProcess;
    private readonly LaunchConfig _config;
    private bool _isDisposed = false;

    /// <summary>
    /// 游戏是否正在运行
    /// </summary>
    public bool IsRunning => _gameProcess != null && !_gameProcess.HasExited;

    /// <summary>
    /// 游戏进程ID
    /// </summary>
    public int ProcessId => _gameProcess?.Id ?? -1;

    /// <summary>
    /// 游戏退出事件
    /// </summary>
    public event EventHandler<GameExitEventArgs>? GameExited;

    /// <summary>
    /// 游戏日志输出事件
    /// </summary>
    public event EventHandler<GameLogEventArgs>? LogOutput;

    /// <summary>
    /// 游戏状态改变事件
    /// </summary>
    public event EventHandler<GameStateEventArgs>? GameStateChanged;

    /// <summary>
    /// 当前游戏状态
    /// </summary>
    public GameState CurrentState { get; private set; } = GameState.Stopped;

    public RuntimeManager(LaunchConfig config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
    }

    /// <summary>
    /// 启动Minecraft游戏
    /// </summary>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>是否成功启动</returns>
    public async Task<bool> StartAsync(Action<string>? logCallback = null)
    {
        if (IsRunning)
        {
            WriteLog("游戏已在运行中", logCallback);
            return false;
        }

        try
        {
            UpdateGameState(GameState.Starting, logCallback);
            WriteLog("正在启动Minecraft...", logCallback);

            // 使用Launcher启动游戏
            var launcher = new Launcher(_config);
            _gameProcess = await launcher.LaunchAsync((message) =>
            {
                WriteLog(message, logCallback);
                OnLogOutput(message);
            });

            if (_gameProcess == null)
            {
                WriteLog("启动失败: 无法创建进程", logCallback);
                UpdateGameState(GameState.Stopped, logCallback);
                return false;
            }

            WriteLog($"游戏已启动 (PID: {_gameProcess.Id})", logCallback);

            // 监听进程退出
            _gameProcess.EnableRaisingEvents = true;
            _gameProcess.Exited += OnGameProcessExited;

            UpdateGameState(GameState.Running, logCallback);
            return true;
        }
        catch (Exception ex)
        {
            WriteLog($"启动异常: {ex.Message}", logCallback);
            UpdateGameState(GameState.Error, logCallback);
            return false;
        }
    }

    /// <summary>
    /// 停止Minecraft游戏
    /// </summary>
    /// <param name="force">是否强制终止</param>
    public void Stop(bool force = false)
    {
        if (!IsRunning)
        {
            return;
        }

        try
        {
            if (force)
            {
                WriteLog("强制终止游戏进程...");
                _gameProcess?.Kill();
            }
            else
            {
                WriteLog("正在关闭游戏...");
                _gameProcess?.CloseMainWindow();
                
                // 等待5秒,如果还没退出则强制终止
                if (!_gameProcess?.WaitForExit(5000) ?? false)
                {
                    WriteLog("游戏未响应,强制终止...");
                    _gameProcess?.Kill();
                }
            }
        }
        catch (Exception ex)
        {
            WriteLog($"停止游戏时出错: {ex.Message}");
        }
    }

    /// <summary>
    /// 获取游戏运行时长
    /// </summary>
    public TimeSpan? GetUptime()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return null;
        }

        try
        {
            return DateTime.Now - _gameProcess.StartTime;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 获取游戏内存使用情况(MB)
    /// </summary>
    public long? GetMemoryUsage()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return null;
        }

        try
        {
            return _gameProcess.WorkingSet64 / 1024 / 1024; // 转换为MB
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 检查游戏是否响应
    /// </summary>
    public bool IsResponding()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return false;
        }

        return _gameProcess.Responding;
    }

    /// <summary>
    /// 将游戏窗口置于前台
    /// </summary>
    public bool BringToFront()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return false;
        }

        try
        {
            // Windows API调用
            return NativeMethods.SetForegroundWindow(_gameProcess.MainWindowHandle);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取游戏CPU使用率(%)
    /// </summary>
    public double? GetCpuUsage()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return null;
        }

        try
        {
            var cpuTime = _gameProcess.TotalProcessorTime;
            var uptime = DateTime.Now - _gameProcess.StartTime;
            
            if (uptime.TotalMilliseconds > 0)
            {
                var cpuUsage = (cpuTime.TotalMilliseconds / uptime.TotalMilliseconds) * 100;
                return Math.Min(cpuUsage, 100.0); // 限制在0-100%
            }
        }
        catch { }

        return null;
    }

    /// <summary>
    /// 获取游戏线程数
    /// </summary>
    public int? GetThreadCount()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return null;
        }

        try
        {
            return _gameProcess.Threads.Count;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 获取游戏句柄数
    /// </summary>
    public int? GetHandleCount()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return null;
        }

        try
        {
            return _gameProcess.HandleCount;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 获取完整的进程信息
    /// </summary>
    public ProcessInfo? GetProcessInfo()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return null;
        }

        try
        {
            return new ProcessInfo
            {
                ProcessId = _gameProcess.Id,
                ProcessName = _gameProcess.ProcessName,
                StartTime = _gameProcess.StartTime,
                Uptime = GetUptime(),
                MemoryUsageMB = GetMemoryUsage(),
                CpuUsagePercent = GetCpuUsage(),
                ThreadCount = GetThreadCount(),
                HandleCount = GetHandleCount(),
                IsResponding = _gameProcess.Responding,
                MainWindowTitle = _gameProcess.MainWindowTitle,
                State = CurrentState
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 暂停游戏进程(Windows)
    /// </summary>
    public bool Suspend()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return false;
        }

        try
        {
            // 注意: .NET没有直接暂停进程的API，需要使用Windows API
            WriteLog("警告: 进程暂停功能需要额外的Windows API支持");
            return false;
        }
        catch (Exception ex)
        {
            WriteLog($"暂停进程失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 恢复游戏进程(Windows)
    /// </summary>
    public bool Resume()
    {
        if (!IsRunning || _gameProcess == null)
        {
            return false;
        }

        try
        {
            WriteLog("警告: 进程恢复功能需要额外的Windows API支持");
            return false;
        }
        catch (Exception ex)
        {
            WriteLog($"恢复进程失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 检测游戏是否崩溃(通过检查无响应状态)
    /// </summary>
    /// <param name="timeoutSeconds">超时时间(秒)</param>
    public bool DetectCrash(int timeoutSeconds = 30)
    {
        if (!IsRunning || _gameProcess == null)
        {
            return false;
        }

        try
        {
            // 如果进程不再响应超过指定时间，可能已崩溃
            if (!_gameProcess.Responding)
            {
                var lastResponseTime = DateTime.Now - _gameProcess.StartTime;
                // 这里可以添加更复杂的检测逻辑
                WriteLog($"警告: 游戏可能已崩溃 (无响应时间: {lastResponseTime})");
                return true;
            }
        }
        catch { }

        return false;
    }

    /// <summary>
    /// 等待游戏退出
    /// </summary>
    /// <param name="timeoutMs">超时时间(毫秒)，-1表示无限等待</param>
    /// <returns>是否成功等待到退出</returns>
    public async Task<bool> WaitForExitAsync(int timeoutMs = -1)
    {
        if (!IsRunning || _gameProcess == null)
        {
            return true;
        }

        try
        {
            if (timeoutMs == -1)
            {
                await _gameProcess.WaitForExitAsync();
            }
            else
            {
                var completed = await Task.WhenAny(
                    _gameProcess.WaitForExitAsync(),
                    Task.Delay(timeoutMs)
                );
                
                return completed == _gameProcess.WaitForExitAsync();
            }
            
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 重启游戏
    /// </summary>
    /// <param name="logCallback">日志回调</param>
    public async Task<bool> RestartAsync(Action<string>? logCallback = null)
    {
        WriteLog("正在重启游戏...", logCallback);
        
        // 停止当前游戏
        Stop(force: true);
        
        // 等待进程完全退出
        await Task.Delay(1000);
        
        // 重新启动
        return await StartAsync(logCallback);
    }

    /// <summary>
    /// 游戏进程退出事件处理
    /// </summary>
    private void OnGameProcessExited(object? sender, EventArgs e)
    {
        var exitCode = _gameProcess?.ExitCode ?? -1;
        var uptime = GetUptime();
        
        WriteLog($"游戏已退出 (退出码: {exitCode}, 运行时长: {uptime?.ToString(@"hh\:mm\:ss") ?? "未知"})");

        GameExited?.Invoke(this, new GameExitEventArgs
        {
            ExitCode = exitCode,
            Uptime = uptime,
            Crashed = exitCode != 0
        });

        _gameProcess?.Dispose();
        _gameProcess = null;
    }

    /// <summary>
    /// 触发日志输出事件
    /// </summary>
    private void OnLogOutput(string message)
    {
        LogOutput?.Invoke(this, new GameLogEventArgs
        {
            Message = message,
            Timestamp = DateTime.Now
        });
    }

    /// <summary>
    /// 更新游戏状态
    /// </summary>
    private void UpdateGameState(GameState newState, Action<string>? logCallback = null)
    {
        if (CurrentState != newState)
        {
            var oldState = CurrentState;
            CurrentState = newState;
            
            WriteLog($"游戏状态: {oldState} -> {newState}", logCallback);
            
            GameStateChanged?.Invoke(this, new GameStateEventArgs
            {
                OldState = oldState,
                NewState = newState,
                Timestamp = DateTime.Now
            });
        }
    }

    /// <summary>
    /// 写入日志
    /// </summary>
    private void WriteLog(string message, Action<string>? logCallback = null)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var logMessage = $"[{timestamp}] [Runtime] {message}";
        
        Console.WriteLine(logMessage);
        logCallback?.Invoke(message);
    }

    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        if (!_isDisposed)
        {
            if (IsRunning)
            {
                Stop(force: true);
            }

            _gameProcess?.Dispose();
            _isDisposed = true;
        }
    }

    ~RuntimeManager()
    {
        Dispose();
    }
}

/// <summary>
/// 游戏退出事件参数
/// </summary>
public class GameExitEventArgs : EventArgs
{
    /// <summary>
    /// 退出码
    /// </summary>
    public int ExitCode { get; set; }

    /// <summary>
    /// 运行时长
    /// </summary>
    public TimeSpan? Uptime { get; set; }

    /// <summary>
    /// 是否崩溃
    /// </summary>
    public bool Crashed { get; set; }
}

/// <summary>
/// 游戏日志事件参数
/// </summary>
public class GameLogEventArgs : EventArgs
{
    /// <summary>
    /// 日志消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// Windows原生方法
/// </summary>
internal static class NativeMethods
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    internal static extern bool SetForegroundWindow(IntPtr hWnd);
}

/// <summary>
/// 游戏状态枚举
/// </summary>
public enum GameState
{
    /// <summary>
    /// 已停止
    /// </summary>
    Stopped,

    /// <summary>
    /// 启动中
    /// </summary>
    Starting,

    /// <summary>
    /// 运行中
    /// </summary>
    Running,

    /// <summary>
    /// 暂停中
    /// </summary>
    Suspended,

    /// <summary>
    /// 停止中
    /// </summary>
    Stopping,

    /// <summary>
    /// 错误状态
    /// </summary>
    Error
}

/// <summary>
/// 游戏状态改变事件参数
/// </summary>
public class GameStateEventArgs : EventArgs
{
    /// <summary>
    /// 旧状态
    /// </summary>
    public GameState OldState { get; set; }

    /// <summary>
    /// 新状态
    /// </summary>
    public GameState NewState { get; set; }

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// 进程信息
/// </summary>
public class ProcessInfo
{
    /// <summary>
    /// 进程ID
    /// </summary>
    public int ProcessId { get; set; }

    /// <summary>
    /// 进程名称
    /// </summary>
    public string ProcessName { get; set; } = string.Empty;

    /// <summary>
    /// 启动时间
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// 运行时长
    /// </summary>
    public TimeSpan? Uptime { get; set; }

    /// <summary>
    /// 内存使用(MB)
    /// </summary>
    public long? MemoryUsageMB { get; set; }

    /// <summary>
    /// CPU使用率(%)
    /// </summary>
    public double? CpuUsagePercent { get; set; }

    /// <summary>
    /// 线程数
    /// </summary>
    public int? ThreadCount { get; set; }

    /// <summary>
    /// 句柄数
    /// </summary>
    public int? HandleCount { get; set; }

    /// <summary>
    /// 是否响应
    /// </summary>
    public bool IsResponding { get; set; }

    /// <summary>
    /// 主窗口标题
    /// </summary>
    public string MainWindowTitle { get; set; } = string.Empty;

    /// <summary>
    /// 当前状态
    /// </summary>
    public GameState State { get; set; }

    /// <summary>
    /// 转换为可读字符串
    /// </summary>
    public override string ToString()
    {
        return $"进程 [{ProcessName}] (PID: {ProcessId})\n" +
               $"  状态: {State}\n" +
               $"  内存: {MemoryUsageMB} MB\n" +
               $"  CPU: {CpuUsagePercent:F2}%\n" +
               $"  线程: {ThreadCount}\n" +
               $"  运行时长: {Uptime?.ToString(@"hh\:mm\:ss") ?? "未知"}";
    }
}
