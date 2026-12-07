#nullable enable
namespace TodoListApp;

public sealed class AddCommand(string text, bool multiline) : ICommand
{
    public TodoList Todos => AppInfo.Todos;
    public string Text { get; } = text;
    public bool Multiline { get; } = multiline;

    public void Execute()
    {
        string? value = Multiline ? Program.ReadMultiline() : Text;
        if (value is null)
            return;
        if (string.IsNullOrWhiteSpace(value))
        {
            Console.WriteLine("Укажите текст задачи.");
            return;
        }

        Todos.Add(new TodoItem(value));
        FileManager.SaveTodos(Todos, Program.TodoFilePath);
        Console.WriteLine($"Задача добавлена: {value}");
    }
}

public sealed class ViewCommand(bool showIndex, bool showDone, bool showDate) : ICommand
{
    public TodoList Todos => AppInfo.Todos;
    public bool ShowIndex { get; } = showIndex;
    public bool ShowDone { get; } = showDone;
    public bool ShowDate { get; } = showDate;

    public void Execute() => Todos.View(ShowIndex, ShowDone, ShowDate);
}

public sealed class ReadCommand(int index) : ICommand
{
    public TodoList Todos => AppInfo.Todos;
    public int Index { get; } = index;

    public void Execute()
    {
        TodoItem? item = Todos.GetItem(Index);
        if (item is not null)
            Console.WriteLine(item.GetFullInfo());
    }
}

public sealed class StatusCommand(int index, TodoStatus status) : ICommand
{
    public TodoList Todos => AppInfo.Todos;
    public int Index { get; } = index;
    public TodoStatus Status { get; } = status;

    public void Execute()
    {
        Todos.SetStatus(Index, Status);
        FileManager.SaveTodos(Todos, Program.TodoFilePath);
    }
}

public sealed class DeleteCommand(int index) : ICommand
{
    public TodoList Todos => AppInfo.Todos;
    public int Index { get; } = index;

    public void Execute()
    {
        Todos.Delete(Index);
        FileManager.SaveTodos(Todos, Program.TodoFilePath);
    }
}

public sealed class UpdateCommand(int index, string text) : ICommand
{
    public TodoList Todos => AppInfo.Todos;
    public int Index { get; } = index;
    public string Text { get; } = text;

    public void Execute()
    {
        Todos.GetItem(Index)?.UpdateText(Text);
        FileManager.SaveTodos(Todos, Program.TodoFilePath);
    }
}

public sealed class ProfileCommand : ICommand
{
    public Profile Profile => AppInfo.CurrentProfile;

    public void Execute() => Console.WriteLine(Profile.GetInfo());
}

public sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("""
            help — показать команды
            profile — данные пользователя
            add "текст" — создать задачу
            add --multiline (-m) — многострочный ввод до !end
            view [-isda] — таблица задач
              --index (-i), --status (-s), --update-date (-d), --all (-a)
            read <idx> — прочитать задачу целиком
            status <idx> <статус> — NotStarted, InProgress, Completed, Postponed, Failed
            delete <idx> — удалить задачу
            update <idx> "новый текст" — изменить текст
            exit — выйти из программы
            """);
    }
}

public sealed class ExitCommand : ICommand
{
    public void Execute() => Program.ExitRequested = true;
}

internal sealed class InvalidCommand(string message) : ICommand
{
    public void Execute() => Console.WriteLine(message);
}
