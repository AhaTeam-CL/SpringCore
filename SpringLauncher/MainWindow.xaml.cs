using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using SpringCore;
using SpringCore.Models;
using System.IO;

namespace SpringLauncher;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private LaunchConfig _config;
    private RuntimeManager? _runtimeManager;

    public MainWindow()
    {
        InitializeComponent();
        _config = new LaunchConfig();
        LoadSettings();
        InitializeRuntimeManager();
    }

    /// <summary>
    /// 初始化运行时管理器
    /// </summary>
    private void InitializeRuntimeManager()
    {
        _runtimeManager = new RuntimeManager(_config);
        
        // 订阅游戏退出事件
        _runtimeManager.GameExited += (sender, e) =>
        {
            Dispatcher.Invoke(() =>
            {
                BtnLaunch.IsEnabled = true;
                BtnLaunch.Content = "启动游戏";
                UpdateStatus($"游戏已退出 (运行时长: {e.Uptime?.ToString(@"hh\:mm\:ss") ?? "未知"})");
            });
        };
        
        // 订阅日志输出事件
        _runtimeManager.LogOutput += (sender, e) =>
        {
            // 可以在这里更新UI日志显示
        };
    }

    /// <summary>
    /// 浏览Minecraft目录
    /// </summary>
    private void BtnBrowseMinecraft_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "选择Minecraft根目录"
        };

        if (dialog.ShowDialog() == true)
        {
            TxtMinecraftRoot.Text = dialog.FolderName;
        }
    }

    /// <summary>
    /// 浏览Java路径
    /// </summary>
    private void BtnBrowseJava_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "选择Java可执行文件",
            Filter = "可执行文件 (*.exe)|*.exe|所有文件 (*.*)|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            TxtJavaPath.Text = dialog.FileName;
        }
    }

    /// <summary>
    /// 启动游戏
    /// </summary>
    private async void BtnLaunch_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // 检查是否已经在运行
            if (_runtimeManager != null && _runtimeManager.IsRunning)
            {
                MessageBox.Show("游戏已在运行中!", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 从UI读取配置
            UpdateConfigFromUI();

            // 验证配置
            if (!_config.Validate(out var errorMessage))
            {
                MessageBox.Show($"配置错误: {errorMessage}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // 禁用启动按钮
            BtnLaunch.IsEnabled = false;
            BtnLaunch.Content = "启动中...";
            UpdateStatus("正在启动游戏...");

            // 创建日志窗口
            var logWindow = new TextBlock
            {
                Text = "正在启动...\n",
                FontFamily = new FontFamily("Consolas"),
                Foreground = Brushes.White,
                Background = Brushes.Black,
                Padding = new Thickness(10),
                Width = 600,
                Height = 400
            };

            var logDialog = new Window
            {
                Title = "启动日志",
                Content = new ScrollViewer { Content = logWindow },
                Width = 620,
                Height = 450,
                Background = Brushes.Black,
                Owner = this
            };

            logDialog.Show();

            // 重新初始化运行时管理器以应用新配置
            _runtimeManager?.Dispose();
            InitializeRuntimeManager();

            // 订阅日志事件
            if (_runtimeManager != null)
            {
                _runtimeManager.LogOutput += (sender, e) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        logWindow.Text += $"[{e.Timestamp:HH:mm:ss}] {e.Message}\n";
                    });
                };
            }

            // 使用RuntimeManager启动游戏
            var success = await _runtimeManager!.StartAsync((message) =>
            {
                Dispatcher.Invoke(() =>
                {
                    logWindow.Text += message + "\n";
                });
            });

            if (success)
            {
                UpdateStatus($"游戏运行中 (PID: {_runtimeManager.ProcessId})");
                
                // 显示状态信息
                var statusMsg = $"游戏已成功启动!\n进程ID: {_runtimeManager.ProcessId}";
                var memory = _runtimeManager.GetMemoryUsage();
                if (memory.HasValue)
                {
                    statusMsg += $"\n内存使用: {memory.Value} MB";
                }
                
                MessageBox.Show(statusMsg, "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                UpdateStatus("启动失败");
                MessageBox.Show("启动失败，请查看日志。", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        catch (Exception ex)
        {
            UpdateStatus("启动异常");
            MessageBox.Show($"启动异常: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            // 如果启动失败，恢复按钮状态
            if (_runtimeManager == null || !_runtimeManager.IsRunning)
            {
                BtnLaunch.IsEnabled = true;
                BtnLaunch.Content = "启动游戏";
            }
        }
    }

    /// <summary>
    /// 保存设置
    /// </summary>
    private void BtnSaveSettings_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            UpdateConfigFromUI();
            SaveSettings();
            MessageBox.Show("设置已保存!", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"保存失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// 从UI更新配置
    /// </summary>
    private void UpdateConfigFromUI()
    {
        _config.MinecraftRoot = TxtMinecraftRoot.Text;
        _config.Version = TxtVersion.Text;
        _config.Account = new OfflineAccount(TxtUsername.Text);
        _config.JavaPath = TxtJavaPath.Text;
        
        if (int.TryParse(TxtMinMemory.Text, out var minMemory))
            _config.MinMemory = minMemory;
        
        if (int.TryParse(TxtMaxMemory.Text, out var maxMemory))
            _config.MaxMemory = maxMemory;
        
        if (int.TryParse(TxtWindowWidth.Text, out var width))
            _config.WindowWidth = width;
        
        if (int.TryParse(TxtWindowHeight.Text, out var height))
            _config.WindowHeight = height;
    }

    /// <summary>
    /// 加载设置
    /// </summary>
    private void LoadSettings()
    {
        try
        {
            var settingsPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
            if (File.Exists(settingsPath))
            {
                var json = File.ReadAllText(settingsPath);
                var savedConfig = System.Text.Json.JsonSerializer.Deserialize<LaunchConfig>(json);
                
                if (savedConfig != null)
                {
                    _config = savedConfig;
                    
                    TxtMinecraftRoot.Text = _config.MinecraftRoot;
                    TxtVersion.Text = _config.Version;
                    TxtUsername.Text = _config.Account.Username;
                    TxtJavaPath.Text = _config.JavaPath;
                    TxtMinMemory.Text = _config.MinMemory.ToString();
                    TxtMaxMemory.Text = _config.MaxMemory.ToString();
                    TxtWindowWidth.Text = _config.WindowWidth.ToString();
                    TxtWindowHeight.Text = _config.WindowHeight.ToString();
                }
            }
        }
        catch
        {
            // 忽略加载错误，使用默认值
        }
    }

    /// <summary>
    /// 保存设置到文件
    /// </summary>
    private void SaveSettings()
    {
        var settingsPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
        var json = System.Text.Json.JsonSerializer.Serialize(_config, new System.Text.Json.JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
        File.WriteAllText(settingsPath, json);
    }

    /// <summary>
    /// 更新状态显示
    /// </summary>
    private void UpdateStatus(string message)
    {
        // 可以在这里更新UI上的状态栏或标签
        Title = $"SpringCore Launcher - {message}";
    }

    /// <summary>
    /// 窗口关闭时清理资源
    /// </summary>
    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        
        // 如果游戏正在运行，询问是否关闭
        if (_runtimeManager != null && _runtimeManager.IsRunning)
        {
            var result = MessageBox.Show(
                "游戏正在运行中，是否关闭游戏？",
                "确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );
            
            if (result == MessageBoxResult.Yes)
            {
                _runtimeManager.Stop(force: false);
            }
        }
        
        // 释放运行时管理器
        _runtimeManager?.Dispose();
    }
}