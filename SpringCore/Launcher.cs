using SpringCore.Models;
using System.Diagnostics;
using System.Text;

namespace SpringCore;

/// <summary>
/// Minecraft启动器核心类
/// </summary>
public class Launcher
{
    private readonly LaunchConfig _config;
    private static readonly string LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", $"launcher_{DateTime.Now:yyyyMMdd}.log");

    public Launcher(LaunchConfig config)
    {
        _config = config;
        
        // 如果未设置JavaWrapper路径,使用默认路径
        if (_config.UseJavaWrapper && string.IsNullOrWhiteSpace(_config.JavaWrapperPath))
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            _config.JavaWrapperPath = Path.Combine(appData, "SpringCore", "JavaWrapper.jar");
        }
    }

    /// <summary>
    /// 构建完整的JVM启动参数字符串(包含-cp)
    /// </summary>
    public string BuildJvmArguments()
    {
        var args = new List<string>();

        // === JVM基础参数 ===
        args.Add("-XX:HeapDumpPath=MojangTricksIntelDriversForPerformance_javaw.exe_minecraft.exe.heapdump");
        args.Add($"-Djava.library.path={_config.GetNativesDirectory()}");

        // === Classpath ===
        var classpath = BuildClasspath();
        args.Add($"-cp \"{classpath}\"");

        // === GC和性能优化参数 ===
        args.AddRange(BuildJvmOptimizationArgs());

        return string.Join(" ", args);
    }

    /// <summary>
    /// 构建JVM优化参数(不包含-cp)
    /// </summary>
    private string BuildJvmArgumentsWithoutClasspath()
    {
        var args = new List<string>();

        // === JVM基础参数 ===
        args.Add("-XX:HeapDumpPath=MojangTricksIntelDriversForPerformance_javaw.exe_minecraft.exe.heapdump");
        args.Add($"-Djava.library.path={_config.GetNativesDirectory()}");

        // === GC和性能优化参数 ===
        args.AddRange(BuildJvmOptimizationArgs());

        return string.Join(" ", args);
    }

    /// <summary>
    /// 构建JVM优化参数
    /// </summary>
    private List<string> BuildJvmOptimizationArgs()
    {
        var args = new List<string>();

        args.Add("-XX:-OmitStackTraceInFastThrow");
        args.Add("-Djdk.lang.Process.allowAmbiguousCommands=True");
        args.Add("-Dfml.ignoreInvalidMinecraftCertificates=True");
        args.Add("-Dfml.ignorePatchDiscrepancies=True");

        // JavaWrapper临时目录
        if (_config.UseJavaWrapper && !string.IsNullOrWhiteSpace(_config.JavaWrapperPath))
        {
            var tempDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SpringCore", "temp"
            );
            Directory.CreateDirectory(tempDir);
            args.Add($"-Doolloo.jlw.tmpdir={tempDir}");
        }

        // === 内存设置 ===
        args.Add($"-Xmx{_config.MaxMemory}m");
        args.Add($"-Xms{_config.MinMemory}m");

        // === GC回收器配置 ===
        args.AddRange(BuildGcArgs());

        // === 安全参数 ===
        args.Add("-Dlog4j2.formatMsgNoLookups=true");
        args.Add("-Dstdout.encoding=UTF-8");
        args.Add("-Dstderr.encoding=UTF-8");

        // === 用户自定义JVM参数 ===
        if (_config.ExtraJvmArgs.Any())
        {
            args.AddRange(_config.ExtraJvmArgs);
        }

        return args;
    }

    /// <summary>
    /// 构建GC回收器参数
    /// </summary>
    private List<string> BuildGcArgs()
    {
        var args = new List<string>();

        switch (_config.GarbageCollector)
        {
            case GarbageCollectorType.G1GC:
                // G1 GC - 默认，适合大多数场景
                args.Add("-XX:+UseG1GC");
                args.Add("-XX:MaxGCPauseMillis=50");
                args.Add("-XX:G1NewSizePercent=20");
                args.Add("-XX:G1ReservePercent=20");
                args.Add("-XX:G1HeapRegionSize=32M");
                args.Add("-XX:+PerfDisableSharedMem");
                args.Add("-XX:MinHeapFreeRatio=25");
                args.Add("-XX:MaxHeapFreeRatio=40");
                break;

            case GarbageCollectorType.ZGC:
                // ZGC - 低延迟，Java 11+
                args.Add("-XX:+UseZGC");
                args.Add("-XX:+ZGenerational"); // Java 21+ 分代ZGC
                args.Add("-XX:ConcGCThreads=2");
                break;

            case GarbageCollectorType.Shenandoah:
                // Shenandoah - 低延迟，Java 12+
                args.Add("-XX:+UseShenandoahGC");
                args.Add("-XX:ShenandoahGCHeuristics=compact");
                args.Add("-XX:ConcGCThreads=2");
                break;

            case GarbageCollectorType.Parallel:
                // Parallel GC - 吞吐量优先
                args.Add("-XX:+UseParallelGC");
                args.Add("-XX:ParallelGCThreads=4");
                args.Add("-XX:MaxGCPauseMillis=100");
                break;

            case GarbageCollectorType.Serial:
                // Serial GC - 单线程，适合小内存
                args.Add("-XX:+UseSerialGC");
                break;

            case GarbageCollectorType.CMS:
                // CMS GC - 已废弃，仅用于旧版本Java
                args.Add("-XX:+UseConcMarkSweepGC");
                args.Add("-XX:ParallelGCThreads=4");
                args.Add("-XX:ConcGCThreads=2");
                args.Add("-XX:+CMSClassUnloadingEnabled");
                break;

            default:
                // 默认使用G1GC
                args.Add("-XX:+UseG1GC");
                args.Add("-XX:MaxGCPauseMillis=50");
                break;
        }

        return args;
    }

    /// <summary>
    /// 构建游戏启动参数
    /// </summary>
    public string BuildGameArguments()
    {
        var args = new List<string>
        {
            "--username", _config.Account.Username,
            "--version", _config.Version,
            "--gameDir", _config.GetVersionDirectory(),
            "--assetsDir", _config.GetAssetsDirectory(),
            "--assetIndex", _config.Version,
            "--uuid", _config.Account.Uuid,
            "--accessToken", _config.Account.AccessToken,
            "--userType", _config.Account.UserType,
            "--versionType", "SpringCore",
            "--width", _config.WindowWidth.ToString(),
            "--height", _config.WindowHeight.ToString()
        };

        // === 用户自定义游戏参数 ===
        if (_config.ExtraGameArgs.Any())
        {
            args.AddRange(_config.ExtraGameArgs);
        }

        return string.Join(" ", args);
    }

    /// <summary>
    /// 构建Classpath
    /// </summary>
    private string BuildClasspath()
    {
        var librariesDir = Path.Combine(_config.MinecraftRoot, "libraries");
        var classpathEntries = new List<string>();

        // 尝试从 version.json 加载库列表
        var versionJsonPath = Path.Combine(_config.GetVersionDirectory(), $"{_config.Version}.json");
        if (File.Exists(versionJsonPath))
        {
            try
            {
                WriteLog($"找到 version.json: {versionJsonPath}");
                var jsonContent = File.ReadAllText(versionJsonPath);
                var versionInfo = System.Text.Json.JsonSerializer.Deserialize<VersionInfo>(jsonContent);
                
                if (versionInfo?.Libraries != null)
                {
                    WriteLog($"从 version.json 加载 {versionInfo.Libraries.Count} 个库");
                    foreach (var library in versionInfo.Libraries)
                    {
                        // 检查规则(是否应该包含此库)
                        if (!library.ShouldInclude())
                            continue;

                        var libPath = library.GetLibraryPath(librariesDir);
                        if (!string.IsNullOrEmpty(libPath) && File.Exists(libPath))
                        {
                            // 确保使用绝对路径
                            classpathEntries.Add(Path.GetFullPath(libPath));
                        }
                        else if (!string.IsNullOrEmpty(libPath))
                        {
                            // 库文件不存在,尝试从默认列表中查找替代版本
                            WriteLog($"  警告: 库文件不存在: {libPath}");
                        }
                    }
                    
                    // 添加默认库列表中存在的但version.json可能遗漏的库
                    AddMissingDefaultLibraries(classpathEntries, librariesDir);
                }
            }
            catch (Exception ex)
            {
                WriteLog($"警告: 解析 version.json 失败: {ex.Message}");
                WriteLog("使用默认库列表...");
                AddDefaultLibraries(classpathEntries, librariesDir);
            }
        }
        else
        {
            WriteLog($"警告: version.json 不存在: {versionJsonPath}");
            WriteLog("使用默认库列表");
            AddDefaultLibraries(classpathEntries, librariesDir);
        }

        // 最后添加版本Jar
        classpathEntries.Add(Path.GetFullPath(_config.GetVersionJar()));

        return string.Join(Path.PathSeparator.ToString(), classpathEntries);
    }

    /// <summary>
    /// 添加默认库列表(备用方案)
    /// </summary>
    private void AddDefaultLibraries(List<string> classpathEntries, string librariesDir)
    {
        var commonLibraries = new[]
        {
            "com/mojang/patchy/1.3.9/patchy-1.3.9.jar",
            "oshi-project/oshi-core/1.1/oshi-core-1.1.jar",
            "net/java/dev/jna/jna/4.4.0/jna-4.4.0.jar",
            "net/java/dev/jna/platform/3.4.0/platform-3.4.0.jar",
            "com/ibm/icu/icu4j-core-mojang/51.2/icu4j-core-mojang-51.2.jar",
            "net/sf/jopt-simple/jopt-simple/5.0.3/jopt-simple-5.0.3.jar",
            "com/paulscode/codecjorbis/20101023/codecjorbis-20101023.jar",
            "com/paulscode/codecwav/20101023/codecwav-20101023.jar",
            "com/paulscode/libraryjavasound/20101123/libraryjavasound-20101123.jar",
            "com/paulscode/librarylwjglopenal/20100824/librarylwjglopenal-20100824.jar",
            "com/paulscode/soundsystem/20120107/soundsystem-20120107.jar",
            "io/netty/netty-all/4.1.9.Final/netty-all-4.1.9.Final.jar",
            "com/google/guava/guava/21.0/guava-21.0.jar",
            "org/apache/commons/commons-lang3/3.5/commons-lang3-3.5.jar",
            "commons-io/commons-io/2.5/commons-io-2.5.jar",
            "commons-codec/commons-codec/1.10/commons-codec-1.10.jar",
            "net/java/jinput/jinput/2.0.5/jinput-2.0.5.jar",
            "net/java/jutils/jutils/1.0.0/jutils-1.0.0.jar",
            "com/google/code/gson/gson/2.8.0/gson-2.8.0.jar",
            "com/mojang/authlib/1.5.25/authlib-1.5.25.jar",
            "com/mojang/realms/1.10.22/realms-1.10.22.jar",
            "org/apache/commons/commons-compress/1.8.1/commons-compress-1.8.1.jar",
            "org/apache/httpcomponents/httpclient/4.3.3/httpclient-4.3.3.jar",
            "commons-logging/commons-logging/1.1.3/commons-logging-1.1.3.jar",
            "org/apache/httpcomponents/httpcore/4.3.2/httpcore-4.3.2.jar",
            "it/unimi/dsi/fastutil/7.1.0/fastutil-7.1.0.jar",
            "org/apache/logging/log4j/log4j-api/2.8.1/log4j-api-2.8.1.jar",
            "org/apache/logging/log4j/log4j-core/2.8.1/log4j-core-2.8.1.jar",
            "org/lwjgl/lwjgl/lwjgl/2.9.4-nightly-20150209/lwjgl-2.9.4-nightly-20150209.jar",
            "org/lwjgl/lwjgl/lwjgl_util/2.9.4-nightly-20150209/lwjgl_util-2.9.4-nightly-20150209.jar",
            "com/mojang/text2speech/1.10.3/text2speech-1.10.3.jar"
        };

        foreach (var lib in commonLibraries)
        {
            var libPath = Path.Combine(librariesDir, lib);
            if (File.Exists(libPath))
            {
                classpathEntries.Add(Path.GetFullPath(libPath));
            }
        }
    }

    /// <summary>
    /// 添加默认库中缺失的库(补充version.json可能遗漏的库)
    /// </summary>
    private void AddMissingDefaultLibraries(List<string> classpathEntries, string librariesDir)
    {
        // LWJGL 2.9.4 版本(替代 2.9.2)
        var fallbackLibraries = new[]
        {
            "org/lwjgl/lwjgl/lwjgl/2.9.4-nightly-20150209/lwjgl-2.9.4-nightly-20150209.jar",
            "org/lwjgl/lwjgl/lwjgl_util/2.9.4-nightly-20150209/lwjgl_util-2.9.4-nightly-20150209.jar"
        };

        foreach (var lib in fallbackLibraries)
        {
            var libPath = Path.Combine(librariesDir, lib);
            var fullPath = Path.GetFullPath(libPath);
            
            // 如果文件存在且classpath中还没有包含
            if (File.Exists(libPath) && !classpathEntries.Contains(fullPath))
            {
                WriteLog($"  添加备选库: {lib}");
                classpathEntries.Add(fullPath);
            }
        }
    }

    /// <summary>
    /// 构建完整启动命令
    /// </summary>
    public string BuildLaunchCommand()
    {
        var javaPath = _config.JavaPath;
        var jvmArgs = BuildJvmArguments();
        var gameArgs = BuildGameArguments();
        
        return $"{javaPath} {jvmArgs} net.minecraft.client.main.Main {gameArgs}";
    }

    /// <summary>
    /// 异步启动Minecraft
    /// </summary>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>进程对象</returns>
    public async Task<Process?> LaunchAsync(Action<string>? logCallback = null)
    {
        // 验证配置
        if (!_config.Validate(out var errorMessage))
        {
            WriteLog($"启动失败: {errorMessage}", logCallback);
            return null;
        }

        try
        {
            WriteLog("正在准备启动Minecraft...", logCallback);
            
            // 确保原生库目录存在
            Directory.CreateDirectory(_config.GetNativesDirectory());

            // 构建启动信息
            var gameArgs = BuildGameArguments();
            
            string arguments;
            
            // 不使用JavaWrapper,直接使用标准启动方式
            var jvmArgs = BuildJvmArguments();
            arguments = $"{jvmArgs} net.minecraft.client.main.Main {gameArgs}";
            
            var startInfo = new ProcessStartInfo
            {
                FileName = _config.JavaPath,
                Arguments = arguments,
                WorkingDirectory = _config.GetVersionDirectory(),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            WriteLog("启动命令:", logCallback);
            WriteLog($"{startInfo.FileName} {startInfo.Arguments}", logCallback);
            WriteLog("", logCallback);

            // 启动进程
            var process = Process.Start(startInfo);
            
            if (process == null)
            {
                WriteLog("启动失败: 无法创建进程", logCallback);
                return null;
            }

            WriteLog($"Minecraft已启动 (PID: {process.Id})", logCallback);
            WriteLog("=== 游戏日志 ===", logCallback);

            // 异步读取标准输出
            _ = Task.Run(async () =>
            {
                using var reader = process.StandardOutput;
                while (!process.HasExited)
                {
                    try
                    {
                        var line = await reader.ReadLineAsync().ConfigureAwait(false);
                        if (!string.IsNullOrEmpty(line))
                        {
                            // 根据日志内容设置颜色
                            var color = Console.ForegroundColor;
                            
                            if (line.Contains("[ERROR]", StringComparison.OrdinalIgnoreCase) || 
                                line.Contains("Exception", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                            }
                            else if (line.Contains("[WARN]", StringComparison.OrdinalIgnoreCase) || 
                                     line.Contains("Warning", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                            }
                            else if (line.Contains("[INFO]", StringComparison.OrdinalIgnoreCase) || 
                                     line.Contains("Done", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                            }
                            
                            WriteLog(line, logCallback);
                            Console.ForegroundColor = color;
                        }
                    }
                    catch
                    {
                        break;
                    }
                }
            });

            // 异步读取错误输出
            _ = Task.Run(async () =>
            {
                using var reader = process.StandardError;
                while (!process.HasExited)
                {
                    try
                    {
                        var line = await reader.ReadLineAsync().ConfigureAwait(false);
                        if (!string.IsNullOrEmpty(line))
                        {
                            var color = Console.ForegroundColor;
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            WriteLog($"[错误] {line}", logCallback);
                            Console.ForegroundColor = color;
                        }
                    }
                    catch
                    {
                        break;
                    }
                }
            });

            await Task.CompletedTask;
            return process;
        }
        catch (Exception ex)
        {
            WriteLog($"启动异常: {ex.Message}", logCallback);
            return null;
        }
    }

    /// <summary>
    /// 写入日志(同时输出到文件和回调)
    /// </summary>
    private void WriteLog(string message, Action<string>? logCallback = null)
    {
        try
        {
            // 确保日志目录存在
            var logDir = Path.GetDirectoryName(LogFilePath);
            if (!string.IsNullOrEmpty(logDir))
            {
                Directory.CreateDirectory(logDir);
            }

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var logMessage = $"[{timestamp}] {message}";

            // 写入文件
            File.AppendAllText(LogFilePath, logMessage + Environment.NewLine);

            // 通过回调输出
            logCallback?.Invoke(message);
        }
        catch
        {
            // 忽略日志写入错误
        }
    }


}
