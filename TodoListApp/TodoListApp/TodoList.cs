#nullable enable
namespace TodoListApp;

public sealed class TodoList
{
    private TodoItem[] items = new TodoItem[2];
    public int Count { get; private set; }

    public void Add(TodoItem item)
    {
        if (Count == items.Length)
        {
            IncreaseArray(items, item);
            return;
        }

        items[Count++] = item;
    }

    private void IncreaseArray(TodoItem[] current, TodoItem item)
    {
        items = new TodoItem[current.Length * 2];
        Array.Copy(current, items, current.Length);
        items[Count++] = item;
    }

    public void Delete(int index)
    {
        if (GetItem(index) is null)
            return;

        Array.Copy(items, index + 1, items, index, Count - index - 1);
        Array.Clear(items, --Count, 1);
    }

    public TodoItem? GetItem(int index) => index >= 0 && index < Count ? items[index] : null;

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (Count == 0)
        {
            Console.WriteLine("Список задач пуст");
            return;
        }

        Console.WriteLine(FormatRow("№", "Задача", "Статус", "Дата изменения"));
        for (int i = 0; i < Count; i++)
        {
            TodoItem item = items[i];
            Console.WriteLine(FormatRow((i + 1).ToString(), item.Preview(), item.StatusText,
                item.LastUpdate.ToString(TodoItem.DateFormat)));
        }

        string FormatRow(string index, string text, string status, string date)
        {
            const int indexWidth = 5;
            const int textWidth = 33;
            const int statusWidth = 14;
            string row = showIndex ? $"{index,indexWidth} | " : "";
            row += $"{text,-textWidth}";
            if (showDone)
                row += $" | {status,-statusWidth}";
            if (showDate)
                row += $" | {date}";
            return row.TrimEnd();
        }
    }
}
