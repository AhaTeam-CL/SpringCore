using System;

namespace SpringCore.Exceptions;

/// <summary>
/// SpringCore基础异常
/// </summary>
public class SpringCoreException : Exception
{
    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    /// 错误详情
    /// </summary>
    public string? ErrorDetails { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public SpringCoreException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        ErrorDetails = errorDetails;
    }
}

#region 启动器异常

/// <summary>
/// 启动器异常
/// </summary>
public class LauncherException : SpringCoreException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public LauncherException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 配置验证异常
/// </summary>
public class ConfigurationValidationException : LauncherException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ConfigurationValidationException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 启动命令构建异常
/// </summary>
public class LaunchCommandBuildException : LauncherException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public LaunchCommandBuildException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 进程启动异常
/// </summary>
public class ProcessStartException : LauncherException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ProcessStartException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Classpath构建异常
/// </summary>
public class ClasspathBuildException : LauncherException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ClasspathBuildException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region Mod管理异常

/// <summary>
/// Mod管理异常
/// </summary>
public class ModManagerException : SpringCoreException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ModManagerException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Mod搜索异常
/// </summary>
public class ModSearchException : ModManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ModSearchException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Mod下载异常
/// </summary>
public class ModDownloadException : ModManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ModDownloadException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Mod安装异常
/// </summary>
public class ModInstallException : ModManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ModInstallException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Mod删除异常
/// </summary>
public class ModDeleteException : ModManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ModDeleteException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// API调用异常
/// </summary>
public class ApiCallException : ModManagerException
{
    /// <summary>
    /// API名称
    /// </summary>
    public string ApiName { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="apiName">API名称</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ApiCallException(string message, string errorCode, string apiName, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {
        ApiName = apiName;
    }
}

#endregion

#region Java相关异常

/// <summary>
/// Java相关异常
/// </summary>
public class JavaException : SpringCoreException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public JavaException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Java检测异常
/// </summary>
public class JavaDetectionException : JavaException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public JavaDetectionException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Java版本异常
/// </summary>
public class JavaVersionException : JavaException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public JavaVersionException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Java路径异常
/// </summary>
public class JavaPathException : JavaException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public JavaPathException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region Minecraft相关异常

/// <summary>
/// Minecraft相关异常
/// </summary>
public class MinecraftException : SpringCoreException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MinecraftException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Minecraft版本异常
/// </summary>
public class MinecraftVersionException : MinecraftException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MinecraftVersionException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 资源文件异常
/// </summary>
public class ResourceException : MinecraftException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ResourceException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 库文件异常
/// </summary>
public class LibraryException : MinecraftException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public LibraryException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region 资源管理异常

/// <summary>
/// 资源管理异常
/// </summary>
public class ResourceManagerException : SpringCoreException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ResourceManagerException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 资源下载异常
/// </summary>
public class ResourceDownloadException : ResourceManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ResourceDownloadException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 资源提取异常
/// </summary>
public class ResourceExtractException : ResourceManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ResourceExtractException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 资源验证异常
/// </summary>
public class ResourceValidationException : ResourceManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ResourceValidationException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region 运行时异常

/// <summary>
/// 运行时异常
/// </summary>
public class RuntimeManagerException : SpringCoreException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public RuntimeManagerException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 进程管理异常
/// </summary>
public class ProcessManagementException : RuntimeManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public ProcessManagementException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 日志管理异常
/// </summary>
public class LogManagementException : RuntimeManagerException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public LogManagementException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion
