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

namespace Task2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void CopyButton_OnClick(object sender, RoutedEventArgs e)
    {
        string source = SourceTextBox.Text;
        string dest = DestTextBox.Text;

        if (GenerateReportCheck.IsChecked == true)
        {
            string report = await CopyDirService.CopyDirWithReport(source, dest);
            MessageBox.Show(report);
        }
        else if (GenerateReportCheck.IsChecked == false)
        {
            await CopyDirService.CopyDir(source, dest);
        }
    }
}