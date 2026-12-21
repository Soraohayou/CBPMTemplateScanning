using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CBPMTemplateScanning;

public partial class MainWindow
{
    private readonly Brush _selectedBackground = new SolidColorBrush(Color.FromRgb(8, 120, 232));
    private readonly Brush _normalBackground = Brushes.Transparent;
    private readonly Brush _selectedForeground = Brushes.White;
    private readonly Brush _normalForeground = new SolidColorBrush(Color.FromRgb(231, 240, 252));

    public MainWindow()
    {
        InitializeComponent();
        ShowPage("检测首页");
    }

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string pageName)
        {
            ShowPage(pageName);
        }
    }

    private void ShowPage(string pageName)
    {
        PageHome.Visibility = pageName == "检测首页" ? Visibility.Visible : Visibility.Collapsed;
        PageTemplate.Visibility = pageName == "模板管理" ? Visibility.Visible : Visibility.Collapsed;
        PageInspect.Visibility = pageName == "模板检测" ? Visibility.Visible : Visibility.Collapsed;
        PageData.Visibility = pageName == "数据查看" ? Visibility.Visible : Visibility.Collapsed;
        PageReport.Visibility = pageName == "报告导出" ? Visibility.Visible : Visibility.Collapsed;
        PageSettings.Visibility = pageName == "系统设置" ? Visibility.Visible : Visibility.Collapsed;
        PageLogs.Visibility = pageName == "日志管理" ? Visibility.Visible : Visibility.Collapsed;

        HeaderPageName.Text = pageName;
        UpdateNavigationButton(NavHome, pageName == "检测首页");
        UpdateNavigationButton(NavTemplate, pageName == "模板管理");
        UpdateNavigationButton(NavInspect, pageName == "模板检测");
        UpdateNavigationButton(NavData, pageName == "数据查看");
        UpdateNavigationButton(NavReport, pageName == "报告导出");
        UpdateNavigationButton(NavSettings, pageName == "系统设置");
        UpdateNavigationButton(NavLogs, pageName == "日志管理");
    }

    private void UpdateNavigationButton(Button button, bool selected)
    {
        button.Background = selected ? _selectedBackground : _normalBackground;
        button.Foreground = selected ? _selectedForeground : _normalForeground;
    }

    private void ToolAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            HeaderPageName.Text = button.Content?.ToString() ?? "工具";
        }
    }
}