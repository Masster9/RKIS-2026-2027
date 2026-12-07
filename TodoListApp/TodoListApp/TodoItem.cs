namespace TodoListApp;

public sealed class TodoItem
{
    internal const string DateFormat = "dd.MM.yyyy HH:mm";
    private const int PreviewLength = 30;

    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now)
    {
    }

    internal TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    internal TodoItem Copy() => new(Text, Status, LastUpdate);

    internal string Preview()
    {
        string singleLine = Text.Replace('\r', ' ').Replace('\n', ' ');
        return singleLine.Length > PreviewLength ? singleLine[..PreviewLength] + "..." : singleLine;
    }

    internal string StatusText => Status.ToString();

    public string GetShortInfo() => $"{Preview()} {StatusText} {LastUpdate.ToString(DateFormat)}";

    public string GetFullInfo() =>
        $"{Text}{Environment.NewLine}Статус: {StatusText}{Environment.NewLine}Дата изменения: {LastUpdate.ToString(DateFormat)}";
}
