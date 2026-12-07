namespace TodoListApp;

public static class CommandParser
{
    private static readonly Dictionary<string, Func<string, ICommand>> commandHandlers =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["help"] = _ => new HelpCommand(),
            ["exit"] = _ => new ExitCommand(),
            ["undo"] = _ => new UndoCommand(),
            ["redo"] = _ => new RedoCommand(),
            ["profile"] = ParseProfile,
            ["add"] = ParseAdd,
            ["view"] = ParseView,
            ["read"] = args => ParseIndex(args, i => new ReadCommand(i)),
            ["status"] = ParseStatus,
            ["delete"] = args => ParseIndex(args, i => new DeleteCommand(i)),
            ["update"] = ParseUpdate
        };

    public static ICommand Parse(string inputString)
    {
        string[] parts = inputString.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
        string args = parts.Length > 1 ? parts[1] : "";
        if (commandHandlers.TryGetValue(parts[0], out var handler))
            return handler(args);

        return new InvalidCommand("Неизвестная команда. Введите help.");
    }

    private static ICommand ParseProfile(string args) => args switch
    {
        "" => new ProfileCommand(false),
        "--out" or "-o" => new ProfileCommand(true),
        _ => new InvalidCommand("Введите profile или profile --out.")
    };

    private static ICommand ParseAdd(string args) =>
        new AddCommand(ExtractText(args), args is "--multiline" or "--multi-line" or "-m");

    private static ICommand ParseView(string args)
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

        return new ViewCommand(showIndex, showDone, showDate);
    }

    private static ICommand ParseIndex(string args, Func<int, ICommand> createCommand)
    {
        if (!int.TryParse(args, out int index) || index < 1 || index > AppInfo.Todos.Count)
            return new InvalidCommand($"Нет задачи с номером «{args}». Используйте view -i.");

        return createCommand(index - 1);
    }

    private static ICommand ParseStatus(string args)
    {
        string[] parts = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !Enum.TryParse(parts[1], true, out TodoStatus status) ||
            !Enum.IsDefined(status) || !status.ToString().Equals(parts[1], StringComparison.OrdinalIgnoreCase))
            return new InvalidCommand("Введите status <idx> <статус>. Доступные статусы указаны в help.");

        return ParseIndex(parts[0], i => new StatusCommand(i, status));
    }

    private static ICommand ParseUpdate(string args)
    {
        string[] parts = args.Split(' ', 2, StringSplitOptions.TrimEntries);
        string text = parts.Length == 2 ? ExtractText(parts[1]) : "";
        if (string.IsNullOrWhiteSpace(text))
            return new InvalidCommand("Введите update <idx> \"новый текст\".");

        return ParseIndex(parts[0], i => new UpdateCommand(i, text));
    }

    private static string ExtractText(string argument) =>
        argument.Length >= 2 && argument[0] == '"' && argument[^1] == '"' ? argument[1..^1] : argument;
}
