namespace Task1;

public class AnalyzeTextOptions
{
    public bool ShowSentenceAmount = false;
    public bool ShowCharAmount = false;
    public bool ShowWordAmount = false;
    public bool ShowQuestionSentenceAmount = false;
    public bool ShowExclamationSentenceAmount = false;


    public AnalyzeTextOptions(bool showSentenceAmount, bool showCharAmount, bool showWordAmount, bool showQuestionSentenceAmount, bool showExclamationSentenceAmount)
    {
        ShowSentenceAmount = showSentenceAmount;
        ShowCharAmount = showCharAmount;
        ShowWordAmount = showWordAmount;
        ShowQuestionSentenceAmount = showQuestionSentenceAmount;
        ShowExclamationSentenceAmount = showExclamationSentenceAmount;
    }

    public AnalyzeTextOptions(bool showAll)
    {
        ShowSentenceAmount = true;
        ShowCharAmount = true;
        ShowWordAmount = true;
        ShowQuestionSentenceAmount = true;
        ShowExclamationSentenceAmount = true;
    }
}