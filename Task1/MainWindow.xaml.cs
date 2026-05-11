using System.IO;
using System.Net;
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

namespace Task1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private TextAnalyzerService _analyzerService;  
    
    public MainWindow()
    {
        InitializeComponent();
        _analyzerService = new TextAnalyzerService();
    }

    private async void AnalyzeTextButton_OnClickAsync(object sender, RoutedEventArgs e)
    {
        // Pause for testing
        // await Task.Delay(5000);
        string inputText = InputTextBox.Text;
        
        bool showSentences = ShowSentencesCheckBox.IsChecked ?? false;
        bool showCharacters = ShowCharactersCheckBox.IsChecked ?? false;
        bool showWords = ShowWordsCheckBox.IsChecked ?? false;
        bool showQuestionSentences = ShowQuestionSentencesCheckBox.IsChecked ?? false;
        bool showExclamationSentences = ShowExclamationSentencesCheckBox.IsChecked ?? false;

        var options = new AnalyzeTextOptions(showSentences, showCharacters, showWords, showQuestionSentences,
            showExclamationSentences);

        string analysis = await _analyzerService.AnalyzeTextAsync(inputText, options);
        
        if (ScreenRadio.IsChecked == true)
        {
            MessageBox.Show(analysis);
        }
        
        else if (FileRadio.IsChecked == true)
        {
            string fileName = "Analysis.txt";
            File.Delete(fileName);
            File.AppendAllText(fileName, analysis);
        }
    }

    private void CancelAnalysisButton_OnClick(object sender, RoutedEventArgs e)
    {
        _analyzerService.CancelAnalysis();
        _analyzerService = new TextAnalyzerService();
        
    }
}