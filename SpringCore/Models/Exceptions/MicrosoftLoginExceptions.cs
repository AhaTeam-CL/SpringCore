using System;

namespace SpringCore.Models.Exceptions;

/// <summary>
/// 微软登录基础异常
/// </summary>
public class MicrosoftLoginException : Exception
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
    public MicrosoftLoginException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        ErrorDetails = errorDetails;
    }
}

#region 登录流程异常

/// <summary>
/// 登录初始化异常
/// </summary>
public class LoginInitializationException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public LoginInitializationException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 浏览器打开异常
/// </summary>
public class BrowserOpenException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public BrowserOpenException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 重定向处理异常
/// </summary>
public class RedirectProcessingException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public RedirectProcessingException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 授权码缺失异常
/// </summary>
public class AuthorizationCodeMissingException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AuthorizationCodeMissingException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region Microsoft OAuth异常

/// <summary>
/// Microsoft OAuth异常
/// </summary>
public class MicrosoftOAuthException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MicrosoftOAuthException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Microsoft令牌获取异常
/// </summary>
public class MicrosoftTokenAcquisitionException : MicrosoftOAuthException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MicrosoftTokenAcquisitionException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Microsoft令牌解析异常
/// </summary>
public class MicrosoftTokenParsingException : MicrosoftOAuthException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MicrosoftTokenParsingException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Microsoft令牌刷新异常
/// </summary>
public class MicrosoftTokenRefreshException : MicrosoftOAuthException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MicrosoftTokenRefreshException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region Xbox Live异常

/// <summary>
/// Xbox Live API异常
/// </summary>
public class XboxLiveException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public XboxLiveException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Xbox Live令牌获取异常
/// </summary>
public class XboxLiveTokenAcquisitionException : XboxLiveException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public XboxLiveTokenAcquisitionException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Xbox Live用户信息获取异常
/// </summary>
public class XboxLiveUserInfoException : XboxLiveException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public XboxLiveUserInfoException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Xbox Live XUID获取异常
/// </summary>
public class XboxLiveXuidException : XboxLiveException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public XboxLiveXuidException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region Minecraft异常

/// <summary>
/// Minecraft API异常
/// </summary>
public class MinecraftApiException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MinecraftApiException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Minecraft令牌获取异常
/// </summary>
public class MinecraftTokenAcquisitionException : MinecraftApiException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MinecraftTokenAcquisitionException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Minecraft账户信息获取异常
/// </summary>
public class MinecraftProfileException : MinecraftApiException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MinecraftProfileException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// Minecraft账户不存在异常
/// </summary>
public class MinecraftAccountNotFoundException : MinecraftApiException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public MinecraftAccountNotFoundException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region 持久化存储异常

/// <summary>
/// 账户存储异常
/// </summary>
public class AccountStorageException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountStorageException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户保存异常
/// </summary>
public class AccountSaveException : AccountStorageException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountSaveException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户加载异常
/// </summary>
public class AccountLoadException : AccountStorageException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountLoadException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户文件不存在异常
/// </summary>
public class AccountFileNotFoundException : AccountStorageException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountFileNotFoundException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户解析异常
/// </summary>
public class AccountParsingException : AccountStorageException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountParsingException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region 加密异常

/// <summary>
/// 加密异常
/// </summary>
public class EncryptionException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public EncryptionException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 加密失败异常
/// </summary>
public class EncryptionFailedException : EncryptionException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public EncryptionFailedException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 解密失败异常
/// </summary>
public class DecryptionFailedException : EncryptionException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public DecryptionFailedException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region 账户管理异常

/// <summary>
/// 账户管理异常
/// </summary>
public class AccountManagementException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountManagementException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户添加异常
/// </summary>
public class AccountAddException : AccountManagementException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountAddException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户删除异常
/// </summary>
public class AccountRemoveException : AccountManagementException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountRemoveException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户获取异常
/// </summary>
public class AccountRetrievalException : AccountManagementException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountRetrievalException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// 账户不存在异常
/// </summary>
public class AccountNotFoundException : AccountManagementException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public AccountNotFoundException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

#endregion

#region 网络异常

/// <summary>
/// 网络异常
/// </summary>
public class NetworkException : MicrosoftLoginException
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public NetworkException(string message, string errorCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {}
}

/// <summary>
/// HTTP请求异常
/// </summary>
public class HttpRequestException : NetworkException
{
    /// <summary>
    /// HTTP状态码
    /// </summary>
    public int StatusCode { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="statusCode">HTTP状态码</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public HttpRequestException(string message, string errorCode, int statusCode, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {
        StatusCode = statusCode;
    }
}

/// <summary>
/// 重试失败异常
/// </summary>
public class RetryFailedException : NetworkException
{
    /// <summary>
    /// 重试次数
    /// </summary>
    public int RetryCount { get; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="message">错误消息</param>
    /// <param name="errorCode">错误代码</param>
    /// <param name="retryCount">重试次数</param>
    /// <param name="errorDetails">错误详情</param>
    /// <param name="innerException">内部异常</param>
    public RetryFailedException(string message, string errorCode, int retryCount, string? errorDetails = null, Exception? innerException = null)
        : base(message, errorCode, errorDetails, innerException)
    {
        RetryCount = retryCount;
    }
}

#endregion
