#nullable enable
namespace TodoListApp;

public sealed class AddCommand(string text, bool multiline) : ChangeCommand
{
    public string Text { get; } = text;
    public bool Multiline { get; } = multiline;
    private TodoItem? added;
    private int index;

    protected override void Apply()
    {
        if (added is null)
        {
            string? value = Multiline ? Program.ReadMultiline() : Text;
            if (value is null)
                return;
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Укажите текст задачи.");
                return;
            }

            added = new TodoItem(value);
            index = Todos.Count;
        }
        Todos.Insert(index, added.Copy());
        Changed = true;
        Console.WriteLine($"Задача добавлена: {added.Text}");
    }

    protected override void Revert() => Todos.Delete(index);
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

public sealed class StatusCommand(int index, TodoStatus status) : ChangeCommand
{
    public int Index { get; } = index;
    public TodoStatus Status { get; } = status;
    private TodoItem previous = null!;

    protected override void Apply()
    {
        previous = Todos[Index].Copy();
        Todos.SetStatus(Index, Status);
        Changed = true;
    }

    protected override void Revert() => Todos.Restore(Index, previous, statusChanged: true);
}

public sealed class DeleteCommand(int index) : ChangeCommand
{
    public int Index { get; } = index;
    private TodoItem deleted = null!;

    protected override void Apply()
    {
        deleted = Todos[Index];
        Todos.Delete(Index);
        Changed = true;
    }

    protected override void Revert() => Todos.Insert(Index, deleted);
}

public sealed class UpdateCommand(int index, string text) : ChangeCommand
{
    public int Index { get; } = index;
    public string Text { get; } = text;
    private TodoItem previous = null!;

    protected override void Apply()
    {
        previous = Todos[Index].Copy();
        Todos.Update(Index, Text);
        Changed = true;
    }

    protected override void Revert() => Todos.Restore(Index, previous);
}

public sealed class ProfileCommand(bool signOut) : ICommand
{
    public bool SignOut { get; } = signOut;

    public void Execute()
    {
        if (SignOut)
            AppInfo.SignOut();
        else
            Console.WriteLine(AppInfo.CurrentProfile.GetInfo());
    }
}

public sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("""
            help — показать команды
            profile — данные пользователя, profile --out (-o) — сменить профиль
            add "текст" — создать задачу
            add --multiline (-m) — многострочный ввод до !end
            view [-isda] — таблица задач
              --index (-i), --status (-s), --update-date (-d), --all (-a)
            read <idx> — прочитать задачу целиком
            status <idx> <статус> — NotStarted, InProgress, Completed, Postponed, Failed
            delete <idx> — удалить задачу
            update <idx> "новый текст" — изменить текст
            undo — отменить последнее изменение
            redo — вернуть отменённое изменение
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

public sealed class UndoCommand : ICommand
{
    public void Execute()
    {
        if (!AppInfo.UndoStack.TryPop(out ICommand? command))
        {
            Console.WriteLine("Отменять нечего.");
            return;
        }
        command.Unexecute();
        AppInfo.RedoStack.Push(command);
        Console.WriteLine("Изменение отменено.");
    }
}

public sealed class RedoCommand : ICommand
{
    public void Execute()
    {
        if (!AppInfo.RedoStack.TryPop(out ICommand? command))
        {
            Console.WriteLine("Повторять нечего.");
            return;
        }
        command.Execute();
        AppInfo.UndoStack.Push(command);
        Console.WriteLine("Изменение повторено.");
    }
}
