namespace TodoListApp;

public sealed class TodoItem
{
    internal const string DateFormat = "dd.MM.yyyy HH:mm";
    private const int PreviewLength = 30;

    public TodoItem(string text) : this(text, false, DateTime.Now)
    {
    }

    internal TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        Text = text;
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public void MarkDone()
    {
        IsDone = true;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    internal string Preview()
    {
        string singleLine = Text.Replace('\r', ' ').Replace('\n', ' ');
        return singleLine.Length > PreviewLength ? singleLine[..PreviewLength] + "..." : singleLine;
    }

    internal string StatusText => IsDone ? "выполнена" : "не выполнена";

    public string GetShortInfo() => $"{Preview()} {StatusText} {LastUpdate.ToString(DateFormat)}";

    public string GetFullInfo() =>
        $"{Text}{Environment.NewLine}Статус: {StatusText}{Environment.NewLine}Дата изменения: {LastUpdate.ToString(DateFormat)}";
}
