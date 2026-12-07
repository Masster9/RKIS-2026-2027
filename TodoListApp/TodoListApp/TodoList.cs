#nullable enable
using System.Collections;

namespace TodoListApp;

public sealed class TodoList : IEnumerable<TodoItem>
{
    private readonly List<TodoItem> items;

    public TodoList() : this(new List<TodoItem>())
    {
    }

    internal TodoList(List<TodoItem> items)
    {
        this.items = items;
    }

    public int Count => items.Count;

    public TodoItem this[int index] => items[index];

    public event Action<TodoItem>? OnTodoAdded;
    public event Action<TodoItem>? OnTodoDeleted;
    public event Action<TodoItem>? OnTodoUpdated;
    public event Action<TodoItem>? OnStatusChanged;

    public void Add(TodoItem item) => Insert(Count, item);

    internal void Insert(int index, TodoItem item)
    {
        items.Insert(index, item);
        OnTodoAdded?.Invoke(item);
    }

    public void Update(int index, string text)
    {
        TodoItem item = this[index];
        item.UpdateText(text);
        OnTodoUpdated?.Invoke(item);
    }

    internal void Restore(int index, TodoItem previous, bool statusChanged = false)
    {
        TodoItem item = previous.Copy();
        items[index] = item;
        if (statusChanged)
            OnStatusChanged?.Invoke(item);
        else
            OnTodoUpdated?.Invoke(item);
    }

    public void Delete(int index)
    {
        TodoItem item = this[index];
        items.RemoveAt(index);
        OnTodoDeleted?.Invoke(item);
    }

    public TodoItem? GetItem(int index) => index >= 0 && index < Count ? this[index] : null;

    public void SetStatus(int index, TodoStatus status)
    {
        TodoItem item = this[index];
        item.SetStatus(status);
        OnStatusChanged?.Invoke(item);
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        foreach (TodoItem item in items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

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
