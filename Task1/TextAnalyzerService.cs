using System.Text;

namespace Task1;

public class TextAnalyzerService
{
    private CancellationTokenSource _cts;

    public TextAnalyzerService()
    {
        _cts = new CancellationTokenSource();
    }
    
    public async Task<string> AnalyzeTextAsync(string text, AnalyzeTextOptions options)
    {
        return await Task.Run(async () =>
        {
            try
            {
                var ct = _cts.Token;
                await Task.Delay(5000, ct);
                char[] punctuations = ['.', '!', '?'];

                StringBuilder analysis = new StringBuilder();

                if (options.ShowSentenceAmount)
                {
                    int sentenceCount = text.Split(punctuations, StringSplitOptions.RemoveEmptyEntries).Length;
                    analysis.Append($"Total sentences: {sentenceCount}\n");
                }

                if (options.ShowCharAmount)
                {
                    int charCount = text.Length;
                    analysis.Append($"Total characters: {charCount}\n");
                }

                if (options.ShowWordAmount)
                {
                    string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                    int wordCount = words.Length;
                    analysis.Append($"Total words: {wordCount}\n");
                }

                if (options.ShowQuestionSentenceAmount)
                {
                    string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                    int questionSentenceCount = words.Count(w => w.Contains('?'));
                    analysis.Append($"Total question sentences : {questionSentenceCount}\n");
                }

                if (options.ShowExclamationSentenceAmount)
                {
                    string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                    int exclamationSentenceCount = words.Count(w => w.Contains('!'));
                    analysis.Append($"Total exclamation sentences {exclamationSentenceCount}");
                }

                return analysis.ToString();
            }
            catch (OperationCanceledException)
            {
                return ("Operation cancelled safely");
            }
        });
    }

    public void CancelAnalysis()
    {
        _cts.Cancel();
    }
}