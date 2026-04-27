using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SpringCore.Models.Exceptions;

namespace SpringCore.Models;

/// <summary>
/// Minecraft账户基类
/// </summary>
public abstract class Account
{
    /// <summary>
    /// 用户名
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// UUID
    /// </summary>
    public string Uuid { get; set; } = string.Empty;

    /// <summary>
    /// 访问令牌
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型 (legacy, mojang, msa, xbl)
    /// </summary>
    public string UserType { get; set; } = "legacy";

    /// <summary>
    /// 获取账户类型名称
    /// </summary>
    public abstract string GetAccountType();
}

/// <summary>
/// 离线账户
/// </summary>
public class OfflineAccount : Account
{
    /// <summary>
    /// 创建离线账户
    /// </summary>
    /// <param name="username">用户名</param>
    public OfflineAccount(string username)
    {
        Username = username;
        // 生成离线UUID (基于用户名的MD5哈希)
        Uuid = GenerateOfflineUuid(username);
        AccessToken = "00000FFFFFFFFFFFFFFFFFFFFFF4DE2A";
        UserType = "legacy";
    }

    /// <summary>
    /// 生成离线UUID
    /// </summary>
    private static string GenerateOfflineUuid(string username)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes($"OfflinePlayer:{username}"));
        
        // 设置版本位(第7字节的高4位为3)和变体位(第9字节的高2位为10)
        hash[6] = (byte)((hash[6] & 0x0F) | 0x30);
        hash[8] = (byte)((hash[8] & 0x3F) | 0x80);
        
        // 转换为UUID格式
        return BitConverter.ToString(hash).Replace("-", "").ToLower()
            .Insert(8, "-").Insert(13, "-").Insert(18, "-").Insert(23, "-");
    }

    public override string GetAccountType() => "Offline";
}

/// <summary>
/// 微软账户
/// </summary>
public class MicrosoftAccount : Account
{
    /// <summary>
    /// Xbox Live用户ID
    /// </summary>
    public string Xuid { get; set; } = string.Empty;

    /// <summary>
    /// 刷新令牌
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// 令牌过期时间
    /// </summary>
    public DateTime TokenExpiry { get; set; } = DateTime.MinValue;

    public override string GetAccountType() => "MSA";

    /// <summary>
    /// 日志级别枚举
    /// </summary>
    public enum LogLevel
    {
        /// <summary>
        /// 调试信息
        /// </summary>
        Debug,
        /// <summary>
        /// 普通信息
        /// </summary>
        Info,
        /// <summary>
        /// 警告信息
        /// </summary>
        Warning,
        /// <summary>
        /// 错误信息
        /// </summary>
        Error,
        /// <summary>
        /// 致命错误
        /// </summary>
        Fatal
    }

    /// <summary>
    /// 登录状态枚举
    /// </summary>
    public enum LoginStatus
    {
        /// <summary>
        /// 登录初始化
        /// </summary>
        Initializing,
        /// <summary>
        /// 打开浏览器
        /// </summary>
        OpeningBrowser,
        /// <summary>
        /// 等待用户登录
        /// </summary>
        WaitingForUserLogin,
        /// <summary>
        /// 处理重定向
        /// </summary>
        ProcessingRedirect,
        /// <summary>
        /// 获取Microsoft令牌
        /// </summary>
        GettingMicrosoftToken,
        /// <summary>
        /// 获取Xbox Live令牌
        /// </summary>
        GettingXboxToken,
        /// <summary>
        /// 获取Xbox Live用户信息
        /// </summary>
        GettingXboxUserInfo,
        /// <summary>
        /// 获取Minecraft令牌
        /// </summary>
        GettingMinecraftToken,
        /// <summary>
        /// 获取Minecraft账户信息
        /// </summary>
        GettingMinecraftProfile,
        /// <summary>
        /// 登录成功
        /// </summary>
        Success,
        /// <summary>
        /// 登录失败
        /// </summary>
        Failed
    }

    /// <summary>
    /// 触发微软登录流程
    /// </summary>
    /// <param name="clientId">Microsoft Application Client ID</param>
    /// <param name="redirectUri">重定向URI</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <param name="statusCallback">状态回调(可选)</param>
    public static void TriggerLogin(string clientId, string redirectUri, Action<string>? logCallback = null, Action<LoginStatus>? statusCallback = null)
    {
        try
        {
            statusCallback?.Invoke(LoginStatus.Initializing);
            
            // 生成随机状态值，用于防止CSRF攻击
            var state = Guid.NewGuid().ToString();
            
            // 构建Microsoft登录URL
            var loginUrl = $"https://login.microsoftonline.com/consumers/oauth2/v2.0/authorize?" +
                $"client_id={clientId}&" +
                $"response_type=code&" +
                $"redirect_uri={HttpUtility.UrlEncode(redirectUri)}&" +
                $"response_mode=query&" +
                $"scope=XboxLive.signin%20offline_access&" +
                $"state={state}";

            statusCallback?.Invoke(LoginStatus.OpeningBrowser);
            logCallback?.Invoke("正在打开Microsoft登录页面...");
            logCallback?.Invoke($"登录URL: {loginUrl}");

            // 打开默认浏览器访问登录URL
            Process.Start(new ProcessStartInfo
            {
                FileName = loginUrl,
                UseShellExecute = true
            });

            statusCallback?.Invoke(LoginStatus.WaitingForUserLogin);
            logCallback?.Invoke("请在浏览器中完成登录操作，然后将重定向URL复制到应用中");
        }
        catch (Exception ex)
        {
            statusCallback?.Invoke(LoginStatus.Failed);
            logCallback?.Invoke($"触发微软登录失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 处理微软登录重定向URL，获取访问令牌
    /// </summary>
    /// <param name="redirectUrl">重定向URL</param>
    /// <param name="clientId">Microsoft Application Client ID</param>
    /// <param name="clientSecret">Microsoft Application Client Secret</param>
    /// <param name="redirectUri">重定向URI</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <param name="statusCallback">状态回调(可选)</param>
    /// <returns>MicrosoftAccount对象</returns>
    public static async Task<MicrosoftAccount?> HandleRedirectAsync(string redirectUrl, string clientId, string clientSecret, string redirectUri, Action<string>? logCallback = null, Action<LoginStatus>? statusCallback = null)
    {
        try
        {
            statusCallback?.Invoke(LoginStatus.ProcessingRedirect);
            logCallback?.Invoke("正在处理微软登录重定向...");

            // 解析重定向URL，提取授权码
            var uri = new Uri(redirectUrl);
            var query = HttpUtility.ParseQueryString(uri.Query);
            var code = query["code"];
            var state = query["state"];

            if (string.IsNullOrEmpty(code))
            {
                statusCallback?.Invoke(LoginStatus.Failed);
                logCallback?.Invoke("重定向URL中未找到授权码");
                return null;
            }

            logCallback?.Invoke($"获取到授权码: {code}");

            statusCallback?.Invoke(LoginStatus.GettingMicrosoftToken);
            // 交换授权码获取访问令牌
            using var httpClient = new HttpClient();
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "code", code },
                { "grant_type", "authorization_code" },
                { "redirect_uri", redirectUri }
            });

            var response = await httpClient.PostAsync("https://login.microsoftonline.com/consumers/oauth2/v2.0/token", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                statusCallback?.Invoke(LoginStatus.Failed);
                logCallback?.Invoke($"获取令牌失败: {responseContent}");
                return null;
            }

            logCallback?.Invoke("成功获取Microsoft访问令牌");

            // 解析Microsoft令牌响应
            var microsoftToken = JsonSerializer.Deserialize<MicrosoftTokenResponse>(responseContent);
            if (microsoftToken == null || string.IsNullOrEmpty(microsoftToken.access_token))
            {
                statusCallback?.Invoke(LoginStatus.Failed);
                logCallback?.Invoke("解析Microsoft令牌失败");
                return null;
            }

            statusCallback?.Invoke(LoginStatus.GettingXboxToken);
            // 获取Xbox Live令牌
            var xboxToken = await GetXboxLiveTokenAsync(microsoftToken.access_token, httpClient, logCallback);
            if (xboxToken == null || string.IsNullOrEmpty(xboxToken.Token))
            {
                statusCallback?.Invoke(LoginStatus.Failed);
                logCallback?.Invoke("获取Xbox Live令牌失败");
                return null;
            }

            statusCallback?.Invoke(LoginStatus.GettingXboxUserInfo);
            // 获取Xbox Live用户信息（XUID）
            var xboxUserInfo = await GetXboxUserInfoAsync(xboxToken.Token, httpClient, logCallback);
            if (xboxUserInfo == null || string.IsNullOrEmpty(xboxUserInfo.DisplayClaims.xui[0].xid))
            {
                statusCallback?.Invoke(LoginStatus.Failed);
                logCallback?.Invoke("获取Xbox Live用户信息失败");
                return null;
            }

            var xuid = xboxUserInfo.DisplayClaims.xui[0].xid;
            logCallback?.Invoke($"获取到Xbox Live XUID: {xuid}");

            statusCallback?.Invoke(LoginStatus.GettingMinecraftToken);
            // 获取Minecraft令牌
            var minecraftToken = await GetMinecraftTokenAsync(xboxToken.Token, httpClient, logCallback);
            if (minecraftToken == null || string.IsNullOrEmpty(minecraftToken.access_token))
            {
                statusCallback?.Invoke(LoginStatus.Failed);
                logCallback?.Invoke("获取Minecraft令牌失败");
                return null;
            }

            statusCallback?.Invoke(LoginStatus.GettingMinecraftProfile);
            // 获取Minecraft账户信息
            var minecraftProfile = await GetMinecraftProfileAsync(minecraftToken.access_token, httpClient, logCallback);
            if (minecraftProfile == null || string.IsNullOrEmpty(minecraftProfile.name))
            {
                statusCallback?.Invoke(LoginStatus.Failed);
                logCallback?.Invoke("获取Minecraft账户信息失败");
                return null;
            }

            logCallback?.Invoke($"获取到Minecraft账户: {minecraftProfile.name} (UUID: {minecraftProfile.id})");

            // 创建MicrosoftAccount对象
            var microsoftAccount = new MicrosoftAccount
            {
                Username = minecraftProfile.name,
                Uuid = minecraftProfile.id,
                AccessToken = minecraftToken.access_token,
                UserType = "msa",
                Xuid = xuid,
                RefreshToken = microsoftToken.refresh_token,
                TokenExpiry = DateTime.Now.AddSeconds(microsoftToken.expires_in)
            };

            statusCallback?.Invoke(LoginStatus.Success);
            logCallback?.Invoke("微软登录流程完成");
            return microsoftAccount;
        }
        catch (Exception ex)
        {
            statusCallback?.Invoke(LoginStatus.Failed);
            logCallback?.Invoke($"处理重定向失败: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 获取Xbox Live令牌
    /// </summary>
    private static async Task<XboxTokenResponse?> GetXboxLiveTokenAsync(string microsoftToken, HttpClient httpClient, Action<string>? logCallback = null)
    {
        return await RetryAsync(async () => {
            logCallback?.Invoke("正在获取Xbox Live令牌...");

            var content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    Properties = new
                    {
                        AuthMethod = "RPS",
                        SiteName = "user.auth.xboxlive.com",
                        RpsTicket = microsoftToken
                    },
                    RelyingParty = "http://auth.xboxlive.com",
                    TokenType = "JWT"
                }),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await httpClient.PostAsync("https://user.auth.xboxlive.com/user/authenticate", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logCallback?.Invoke($"获取Xbox Live令牌失败: {responseContent}");
                return null;
            }

            logCallback?.Invoke("成功获取Xbox Live令牌");
            return JsonSerializer.Deserialize<XboxTokenResponse>(responseContent);
        }, logCallback: logCallback);
    }

    /// <summary>
    /// 获取Xbox Live用户信息
    /// </summary>
    private static async Task<XboxUserInfoResponse?> GetXboxUserInfoAsync(string xboxToken, HttpClient httpClient, Action<string>? logCallback = null)
    {
        return await RetryAsync(async () => {
            logCallback?.Invoke("正在获取Xbox Live用户信息...");

            var content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    RelyingParty = "http://xboxlive.com",
                    TokenType = "JWT",
                    Properties = new
                    {
                        UserTokens = new[] { xboxToken },
                        SandboxId = "RETAIL"
                    }
                }),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await httpClient.PostAsync("https://xsts.auth.xboxlive.com/xsts/authorize", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logCallback?.Invoke($"获取Xbox Live用户信息失败: {responseContent}");
                return null;
            }

            logCallback?.Invoke("成功获取Xbox Live用户信息");
            return JsonSerializer.Deserialize<XboxUserInfoResponse>(responseContent);
        }, logCallback: logCallback);
    }

    /// <summary>
    /// 获取Minecraft令牌
    /// </summary>
    private static async Task<MinecraftTokenResponse?> GetMinecraftTokenAsync(string xboxToken, HttpClient httpClient, Action<string>? logCallback = null)
    {
        return await RetryAsync(async () => {
            logCallback?.Invoke("正在获取Minecraft令牌...");

            var content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    identityToken = $"XBL3.0 x={xboxToken.Split('.')[0]};{xboxToken}"
                }),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await httpClient.PostAsync("https://api.minecraftservices.com/authentication/login_with_xbox", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logCallback?.Invoke($"获取Minecraft令牌失败: {responseContent}");
                return null;
            }

            logCallback?.Invoke("成功获取Minecraft令牌");
            return JsonSerializer.Deserialize<MinecraftTokenResponse>(responseContent);
        }, logCallback: logCallback);
    }

    /// <summary>
    /// 获取Minecraft账户信息
    /// </summary>
    private static async Task<MinecraftProfileResponse?> GetMinecraftProfileAsync(string minecraftToken, HttpClient httpClient, Action<string>? logCallback = null)
    {
        return await RetryAsync(async () => {
            logCallback?.Invoke("正在获取Minecraft账户信息...");

            var request = new HttpRequestMessage(HttpMethod.Get, "https://api.minecraftservices.com/minecraft/profile");
            request.Headers.Add("Authorization", $"Bearer {minecraftToken}");

            var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logCallback?.Invoke($"获取Minecraft账户信息失败: {responseContent}");
                return null;
            }

            logCallback?.Invoke("成功获取Minecraft账户信息");
            return JsonSerializer.Deserialize<MinecraftProfileResponse>(responseContent);
        }, logCallback: logCallback);
    }

    /// <summary>
    /// 刷新Microsoft令牌
    /// </summary>
    /// <param name="clientId">Microsoft Application Client ID</param>
    /// <param name="clientSecret">Microsoft Application Client Secret</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>是否刷新成功</returns>
    public async Task<bool> RefreshTokenAsync(string clientId, string clientSecret, Action<string>? logCallback = null)
    {
        try
        {
            if (string.IsNullOrEmpty(RefreshToken))
            {
                logCallback?.Invoke("没有刷新令牌，无法刷新");
                return false;
            }

            logCallback?.Invoke("正在刷新Microsoft令牌...");

            using var httpClient = new HttpClient();
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "refresh_token", RefreshToken },
                { "grant_type", "refresh_token" }
            });

            var response = await httpClient.PostAsync("https://login.microsoftonline.com/consumers/oauth2/v2.0/token", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                logCallback?.Invoke($"刷新令牌失败: {responseContent}");
                return false;
            }

            // 解析刷新后的令牌
            var microsoftToken = JsonSerializer.Deserialize<MicrosoftTokenResponse>(responseContent);
            if (microsoftToken == null || string.IsNullOrEmpty(microsoftToken.access_token))
            {
                logCallback?.Invoke("解析刷新后的令牌失败");
                return false;
            }

            // 更新令牌信息
            RefreshToken = microsoftToken.refresh_token;
            TokenExpiry = DateTime.Now.AddSeconds(microsoftToken.expires_in);

            // 重新获取Xbox Live和Minecraft令牌
            var xboxToken = await GetXboxLiveTokenAsync(microsoftToken.access_token, httpClient, logCallback);
            if (xboxToken == null || string.IsNullOrEmpty(xboxToken.Token))
            {
                logCallback?.Invoke("获取Xbox Live令牌失败");
                return false;
            }

            // 获取Minecraft令牌
            var minecraftToken = await GetMinecraftTokenAsync(xboxToken.Token, httpClient, logCallback);
            if (minecraftToken == null || string.IsNullOrEmpty(minecraftToken.access_token))
            {
                logCallback?.Invoke("获取Minecraft令牌失败");
                return false;
            }

            // 更新Minecraft令牌
            AccessToken = minecraftToken.access_token;

            logCallback?.Invoke("令牌刷新成功");
            return true;
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"刷新令牌异常: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 检查令牌是否需要刷新
    /// </summary>
    /// <returns>是否需要刷新</returns>
    public bool IsTokenExpired()
    {
        // 令牌将在5分钟内过期，需要刷新
        return DateTime.Now.AddMinutes(5) >= TokenExpiry;
    }

    /// <summary>
    /// 确保令牌有效（如果需要，自动刷新）
    /// </summary>
    /// <param name="clientId">Microsoft Application Client ID</param>
    /// <param name="clientSecret">Microsoft Application Client Secret</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>令牌是否有效</returns>
    public async Task<bool> EnsureTokenValidAsync(string clientId, string clientSecret, Action<string>? logCallback = null)
    {
        if (IsTokenExpired())
        {
            return await RefreshTokenAsync(clientId, clientSecret, logCallback);
        }
        return true;
    }

    #region 持久化存储

    /// <summary>
    /// 保存账户到本地文件
    /// </summary>
    /// <param name="account">MicrosoftAccount对象</param>
    /// <param name="filePath">文件路径</param>
    /// <param name="encryptionKey">加密密钥</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>是否保存成功</returns>
    public static bool SaveAccount(MicrosoftAccount account, string filePath, string encryptionKey, Action<string>? logCallback = null)
    {
        try
        {
            logCallback?.Invoke("正在保存账户信息...");

            // 确保目录存在
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 序列化账户对象
            var accountData = JsonSerializer.Serialize(account);

            // 加密数据
            var encryptedData = EncryptString(accountData, encryptionKey);

            // 写入文件
            File.WriteAllText(filePath, encryptedData);

            logCallback?.Invoke("账户信息保存成功");
            return true;
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"保存账户信息失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 从本地文件加载账户
    /// </summary>
    /// <param name="filePath">文件路径</param>
    /// <param name="encryptionKey">加密密钥</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>MicrosoftAccount对象</returns>
    public static MicrosoftAccount? LoadAccount(string filePath, string encryptionKey, Action<string>? logCallback = null)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                logCallback?.Invoke("账户文件不存在");
                return null;
            }

            logCallback?.Invoke("正在加载账户信息...");

            // 读取文件
            var encryptedData = File.ReadAllText(filePath);

            // 解密数据
            var accountData = DecryptString(encryptedData, encryptionKey);

            // 反序列化账户对象
            var account = JsonSerializer.Deserialize<MicrosoftAccount>(accountData);

            if (account == null)
            {
                logCallback?.Invoke("解析账户信息失败");
                return null;
            }

            logCallback?.Invoke("账户信息加载成功");
            return account;
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"加载账户信息失败: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 带重试机制的通用方法
    /// </summary>
    /// <typeparam name="T">返回类型</typeparam>
    /// <param name="action">要执行的操作</param>
    /// <param name="maxRetries">最大重试次数</param>
    /// <param name="retryDelay">重试延迟(毫秒)</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>操作结果</returns>
    private static async Task<T?> RetryAsync<T>(Func<Task<T?>> action, int maxRetries = 3, int retryDelay = 1000, Action<string>? logCallback = null) where T : class
    {
        int attempts = 0;
        while (attempts < maxRetries)
        {
            try
            {
                attempts++;
                var result = await action();
                if (result != null)
                {
                    return result;
                }
            }
            catch (Exception ex)
            {
                logCallback?.Invoke($"尝试 {attempts}/{maxRetries} 失败: {ex.Message}");
            }

            if (attempts < maxRetries)
            {
                logCallback?.Invoke($"等待 {retryDelay}ms 后重试...");
                await Task.Delay(retryDelay);
                retryDelay *= 2; // 指数退避
            }
        }

        logCallback?.Invoke($"达到最大重试次数 {maxRetries}");
        return null;
    }

    /// <summary>
    /// 加密字符串
    /// </summary>
    /// <param name="plainText">明文</param>
    /// <param name="key">密钥</param>
    /// <returns>加密后的字符串</returns>
    private static string EncryptString(string plainText, string key)
    {
        using var aes = Aes.Create();
        var keyBytes = new Rfc2898DeriveBytes(key, new byte[16], 10000).GetBytes(32);
        aes.Key = keyBytes;
        aes.IV = new byte[16];

        using var encryptor = aes.CreateEncryptor();
        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using var sw = new StreamWriter(cs);
        sw.Write(plainText);
        sw.Close();
        return Convert.ToBase64String(ms.ToArray());
    }

    /// <summary>
    /// 解密字符串
    /// </summary>
    /// <param name="cipherText">密文</param>
    /// <param name="key">密钥</param>
    /// <returns>解密后的字符串</returns>
    private static string DecryptString(string cipherText, string key)
    {
        using var aes = Aes.Create();
        var keyBytes = new Rfc2898DeriveBytes(key, new byte[16], 10000).GetBytes(32);
        aes.Key = keyBytes;
        aes.IV = new byte[16];

        using var decryptor = aes.CreateDecryptor();
        using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);
        return sr.ReadToEnd();
    }

    #endregion

    #region Response Models

    /// <summary>
    /// Microsoft令牌响应
    /// </summary>
    private class MicrosoftTokenResponse
    {
        public string access_token { get; set; } = string.Empty;
        public string refresh_token { get; set; } = string.Empty;
        public int expires_in { get; set; }
        public string token_type { get; set; } = string.Empty;
    }

    /// <summary>
    /// Xbox Live令牌响应
    /// </summary>
    private class XboxTokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public string DisplayClaims { get; set; } = string.Empty;
    }

    /// <summary>
    /// Xbox Live用户信息响应
    /// </summary>
    private class XboxUserInfoResponse
    {
        public string Token { get; set; } = string.Empty;
        public DisplayClaims DisplayClaims { get; set; } = new DisplayClaims();
    }

    /// <summary>
    /// 显示声明
    /// </summary>
    private class DisplayClaims
    {
        public Xui[] xui { get; set; } = Array.Empty<Xui>();
    }

    /// <summary>
    /// XUI信息
    /// </summary>
    private class Xui
    {
        public string xid { get; set; } = string.Empty;
        public string gamertag { get; set; } = string.Empty;
    }

    /// <summary>
    /// Minecraft令牌响应
    /// </summary>
    private class MinecraftTokenResponse
    {
        public string access_token { get; set; } = string.Empty;
        public string token_type { get; set; } = string.Empty;
        public int expires_in { get; set; }
        public string refresh_token { get; set; } = string.Empty;
        public string username { get; set; } = string.Empty;
        public string id { get; set; } = string.Empty;
    }

    /// <summary>
    /// Minecraft账户信息响应
    /// </summary>
    private class MinecraftProfileResponse
    {
        public string id { get; set; } = string.Empty;
        public string name { get; set; } = string.Empty;
        public Skin[] skins { get; set; } = Array.Empty<Skin>();
        public Cape[] capes { get; set; } = Array.Empty<Cape>();
    }

    /// <summary>
    /// 皮肤信息
    /// </summary>
    private class Skin
    {
        public string id { get; set; } = string.Empty;
        public string state { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
        public string variant { get; set; } = string.Empty;
        public string alias { get; set; } = string.Empty;
    }

    /// <summary>
    /// 披风信息
    /// </summary>
    private class Cape
    {
        public string id { get; set; } = string.Empty;
        public string state { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
        public string alias { get; set; } = string.Empty;
    }

    #endregion

    #region 日志管理

    /// <summary>
    /// 日志管理器
    /// </summary>
    public static class LogManager
    {
        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpringCore", "logs"
        );

        private static LogLevel _minLogLevel = LogLevel.Info;
        private static Action<string>? _logCallback;

        /// <summary>
        /// 设置日志回调
        /// </summary>
        /// <param name="callback">日志回调函数</param>
        public static void SetLogCallback(Action<string> callback)
        {
            _logCallback = callback;
        }

        /// <summary>
        /// 设置最低日志级别
        /// </summary>
        /// <param name="level">最低日志级别</param>
        public static void SetMinLogLevel(LogLevel level)
        {
            _minLogLevel = level;
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Debug(string message)
        {
            Log(LogLevel.Debug, message);
        }

        /// <summary>
        /// 记录普通信息
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Info(string message)
        {
            Log(LogLevel.Info, message);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Warning(string message)
        {
            Log(LogLevel.Warning, message);
        }

        /// <summary>
        /// 记录错误信息
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Error(string message)
        {
            Log(LogLevel.Error, message);
        }

        /// <summary>
        /// 记录致命错误
        /// </summary>
        /// <param name="message">日志消息</param>
        public static void Fatal(string message)
        {
            Log(LogLevel.Fatal, message);
        }

        /// <summary>
        /// 记录日志
        /// </summary>
        /// <param name="level">日志级别</param>
        /// <param name="message">日志消息</param>
        private static void Log(LogLevel level, string message)
        {
            if (level < _minLogLevel)
            {
                return;
            }

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var logMessage = $"[{timestamp}] [{level}] {message}";

            // 输出到回调
            _logCallback?.Invoke(logMessage);

            // 写入文件
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }

                var logFilePath = Path.Combine(LogDirectory, $"springcore_{DateTime.Now:yyyyMMdd}.log");
                File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
            }
            catch
            {
                // 忽略日志写入错误
            }
        }
    }

    #endregion
}

/// <summary>
/// 账户管理器
/// </summary>
public static class AccountManager
{
    private static readonly string AccountsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SpringCore", "accounts"
    );

    /// <summary>
    /// 添加账户
    /// </summary>
    /// <param name="account">MicrosoftAccount对象</param>
    /// <param name="encryptionKey">加密密钥</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>是否添加成功</returns>
    public static bool AddAccount(MicrosoftAccount account, string encryptionKey, Action<string>? logCallback = null)
    {
        try
        {
            // 确保账户目录存在
            if (!Directory.Exists(AccountsDirectory))
            {
                Directory.CreateDirectory(AccountsDirectory);
            }

            // 生成账户文件名
            var fileName = $"{account.Username}_{account.Uuid.Substring(0, 8)}.json";
            var filePath = Path.Combine(AccountsDirectory, fileName);

            // 保存账户
            return MicrosoftAccount.SaveAccount(account, filePath, encryptionKey, logCallback);
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"添加账户失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 删除账户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>是否删除成功</returns>
    public static bool RemoveAccount(string username, Action<string>? logCallback = null)
    {
        try
        {
            if (!Directory.Exists(AccountsDirectory))
            {
                logCallback?.Invoke("账户目录不存在");
                return false;
            }

            // 查找账户文件
            var files = Directory.GetFiles(AccountsDirectory, $"{username}_*.json");
            if (files.Length == 0)
            {
                logCallback?.Invoke($"账户 {username} 不存在");
                return false;
            }

            // 删除账户文件
            foreach (var file in files)
            {
                File.Delete(file);
            }

            logCallback?.Invoke($"账户 {username} 删除成功");
            return true;
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"删除账户失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 获取所有账户
    /// </summary>
    /// <param name="encryptionKey">加密密钥</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>账户列表</returns>
    public static List<MicrosoftAccount> GetAllAccounts(string encryptionKey, Action<string>? logCallback = null)
    {
        var accounts = new List<MicrosoftAccount>();

        try
        {
            if (!Directory.Exists(AccountsDirectory))
            {
                logCallback?.Invoke("账户目录不存在");
                return accounts;
            }

            // 读取所有账户文件
            var files = Directory.GetFiles(AccountsDirectory, "*.json");
            foreach (var file in files)
            {
                var account = MicrosoftAccount.LoadAccount(file, encryptionKey, logCallback);
                if (account != null)
                {
                    accounts.Add(account);
                }
            }

            logCallback?.Invoke($"成功加载 {accounts.Count} 个账户");
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"获取账户列表失败: {ex.Message}");
        }

        return accounts;
    }

    /// <summary>
    /// 根据用户名获取账户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="encryptionKey">加密密钥</param>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>MicrosoftAccount对象</returns>
    public static MicrosoftAccount? GetAccountByUsername(string username, string encryptionKey, Action<string>? logCallback = null)
    {
        try
        {
            if (!Directory.Exists(AccountsDirectory))
            {
                logCallback?.Invoke("账户目录不存在");
                return null;
            }

            // 查找账户文件
            var files = Directory.GetFiles(AccountsDirectory, $"{username}_*.json");
            if (files.Length == 0)
            {
                logCallback?.Invoke($"账户 {username} 不存在");
                return null;
            }

            // 加载第一个匹配的账户
            return MicrosoftAccount.LoadAccount(files[0], encryptionKey, logCallback);
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"获取账户失败: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 清空所有账户
    /// </summary>
    /// <param name="logCallback">日志回调(可选)</param>
    /// <returns>是否清空成功</returns>
    public static bool ClearAllAccounts(Action<string>? logCallback = null)
    {
        try
        {
            if (!Directory.Exists(AccountsDirectory))
            {
                logCallback?.Invoke("账户目录不存在");
                return true;
            }

            // 删除所有账户文件
            var files = Directory.GetFiles(AccountsDirectory, "*.json");
            foreach (var file in files)
            {
                File.Delete(file);
            }

            logCallback?.Invoke("所有账户已清空");
            return true;
        }
        catch (Exception ex)
        {
            logCallback?.Invoke($"清空账户失败: {ex.Message}");
            return false;
        }
    }
}
