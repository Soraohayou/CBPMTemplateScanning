using System.Windows;

namespace CBPMTemplateScanning;

public partial class MainWindow
{
    private int _count;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        _count++;
        StatusText.Text = $"你已经点了 {_count} 次";
    }
}