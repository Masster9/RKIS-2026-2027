namespace TodoListApp;

public static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        string[] parts = inputString.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
        string args = parts.Length > 1 ? parts[1] : "";
        return parts[0].ToLowerInvariant() switch
        {
            "help" => new HelpCommand(),
            "exit" => new ExitCommand(),
            "profile" => new ProfileCommand(profile),
            "add" => new AddCommand(todoList, ExtractText(args), args is "--multiline" or "--multi-line" or "-m"),
            "view" => ParseView(args, todoList),
            "read" => ParseIndex(args, todoList, i => new ReadCommand(todoList, i)),
            "status" => ParseStatus(args, todoList),
            "delete" => ParseIndex(args, todoList, i => new DeleteCommand(todoList, i)),
            "update" => ParseUpdate(args, todoList),
            _ => new InvalidCommand("Неизвестная команда. Введите help.")
        };
    }

    private static ICommand ParseView(string args, TodoList todoList)
    {
        bool showIndex = false;
        bool showDone = false;
        bool showDate = false;
        foreach (string flag in args.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (flag)
            {
                case "--all": showIndex = showDone = showDate = true; break;
                case "--index": showIndex = true; break;
                case "--status": showDone = true; break;
                case "--update-date": showDate = true; break;
                default:
                    if (!flag.StartsWith('-') || flag.Length < 2 || flag[1..].Any(ch => !"isda".Contains(ch)))
                        return new InvalidCommand($"Неизвестный флаг: {flag}");

                    showIndex |= flag.Contains('i') || flag.Contains('a');
                    showDone |= flag.Contains('s') || flag.Contains('a');
                    showDate |= flag.Contains('d') || flag.Contains('a');
                    break;
            }
        }

        return new ViewCommand(todoList, showIndex, showDone, showDate);
    }

    private static ICommand ParseIndex(string args, TodoList todos, Func<int, ICommand> createCommand)
    {
        if (!int.TryParse(args, out int index) || index < 1 || index > todos.Count)
            return new InvalidCommand($"Нет задачи с номером «{args}». Используйте view -i.");

        return createCommand(index - 1);
    }

    private static ICommand ParseStatus(string args, TodoList todos)
    {
        string[] parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !Enum.TryParse(parts[1], true, out TodoStatus status) ||
            !Enum.IsDefined(status) || !status.ToString().Equals(parts[1], StringComparison.OrdinalIgnoreCase))
            return new InvalidCommand("Введите status <idx> <статус>. Доступные статусы указаны в help.");

        return ParseIndex(parts[0], todos, i => new StatusCommand(todos, i, status));
    }

    private static ICommand ParseUpdate(string args, TodoList todos)
    {
        string[] parts = args.Split(' ', 2, StringSplitOptions.TrimEntries);
        string text = parts.Length == 2 ? ExtractText(parts[1]) : "";
        if (string.IsNullOrWhiteSpace(text))
            return new InvalidCommand("Введите update <idx> \"новый текст\".");

        return ParseIndex(parts[0], todos, i => new UpdateCommand(todos, i, text));
    }

    private static string ExtractText(string argument) =>
        argument.Length >= 2 && argument[0] == '"' && argument[^1] == '"' ? argument[1..^1] : argument;
}
