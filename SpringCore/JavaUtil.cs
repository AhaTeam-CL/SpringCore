namespace SpringCore;

/// <summary>
/// Java工具类
/// </summary>
public static class JavaUtil
{
    /// <summary>
    /// 获取系统中所有已安装的Java路径
    /// </summary>
    /// <returns>Java可执行文件路径列表</returns>
    public static List<string> GetJavaPaths()
    {
        var javaPaths = new List<string>();

        // 1. 检查 JAVA_HOME 环境变量
        var javaHome = Environment.GetEnvironmentVariable("JAVA_HOME");
        if (!string.IsNullOrWhiteSpace(javaHome))
        {
            var javaExe = Path.Combine(javaHome, "bin", "java.exe");
            if (File.Exists(javaExe))
            {
                javaPaths.Add(javaExe);
            }
        }

        // 2. 检查 PATH 中的 java
        var pathJava = FindJavaInPath();
        if (!string.IsNullOrEmpty(pathJava) && !javaPaths.Contains(pathJava))
        {
            javaPaths.Add(pathJava);
        }

        // 3. 扫描常见的Java安装目录
        ScanCommonJavaDirectories(javaPaths);

        return javaPaths;
    }

    /// <summary>
    /// 在PATH中查找java.exe
    /// </summary>
    private static string? FindJavaInPath()
    {
        try
        {
            var pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (string.IsNullOrWhiteSpace(pathEnv))
                return null;

            var paths = pathEnv.Split(Path.PathSeparator);
            foreach (var path in paths)
            {
                var javaExe = Path.Combine(path, "java.exe");
                if (File.Exists(javaExe))
                {
                    return javaExe;
                }
            }
        }
        catch
        {
            // 忽略异常
        }

        return null;
    }

    /// <summary>
    /// 扫描常见的Java安装目录
    /// </summary>
    private static void ScanCommonJavaDirectories(List<string> javaPaths)
    {
        var commonDirs = new List<string>();

        // Program Files 目录
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        if (!string.IsNullOrEmpty(programFiles))
        {
            commonDirs.Add(Path.Combine(programFiles, "Java"));
        }

        // Program Files (x86) 目录
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        if (!string.IsNullOrEmpty(programFilesX86))
        {
            commonDirs.Add(Path.Combine(programFilesX86, "Java"));
        }

        // LocalAppData 目录
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!string.IsNullOrEmpty(localAppData))
        {
            commonDirs.Add(Path.Combine(localAppData, "Programs", "AdoptOpenJDK"));
        }

        // 扫描每个目录
        foreach (var baseDir in commonDirs)
        {
            if (!Directory.Exists(baseDir))
                continue;

            try
            {
                // 扫描子目录 (如 jdk-11.0.1, jre1.8.0_291 等)
                foreach (var subDir in Directory.GetDirectories(baseDir))
                {
                    var javaExe = Path.Combine(subDir, "bin", "java.exe");
                    if (File.Exists(javaExe) && !javaPaths.Contains(javaExe))
                    {
                        javaPaths.Add(javaExe);
                    }
                }
            }
            catch
            {
                // 忽略访问权限等问题
            }
        }
    }
}
