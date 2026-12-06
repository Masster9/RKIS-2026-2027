#nullable enable
namespace TodoListApp;

class Program
{
    const int InvalidIndex = -1;
    const string Prompt = "> ";

    const string HelpCommand = "help";
    const string ProfileCommand = "profile";
    const string AddCommand = "add";
    const string ViewCommand = "view";
    const string DoneCommand = "done";
    const string DeleteCommand = "delete";
    const string UpdateCommand = "update";
    const string ReadCommand = "read";
    const string ExitCommand = "exit";


    static Profile profile = null!;
    static readonly TodoList todos = new();

    static void Main()
    {
        Console.WriteLine("Работу выполнили Киснер и Маркелов");
        Profile? entered = ReadProfile();
        if (entered is null)
            return;
        profile = entered;
        RunCommandLoop();
    }

    static string? ReadInput(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }

    static Profile? ReadProfile()
    {
        string? firstName = ReadInput("Введите имя: ");
        string? lastName = ReadInput("Введите фамилию: ");
        if (firstName is null || lastName is null)
            return null;

        while (true)
        {
            string? input = ReadInput("Введите год рождения: ");
            if (input is null)
                return null;
            if (int.TryParse(input, out int birthYear) && birthYear > 0 && birthYear <= DateTime.Now.Year)
            {
                var user = new Profile(firstName, lastName, birthYear);
                Console.WriteLine($"Добавлен пользователь {user.GetInfo()}");
                return user;
            }
            Console.WriteLine("Введите корректный год рождения.");
        }
    }

    static void RunCommandLoop()
    {
        while (true)
        {
            string? input = ReadInput(Prompt);
            if (input is null)
                break;

            string[] inputParts = input.Trim().Split(' ', 2);
            if (inputParts[0].Length == 0)
                continue;
            string command = inputParts[0];
            string argument = inputParts.Length > 1 ? inputParts[1] : string.Empty;

            if (command == ExitCommand)
            {
                break;
            }
            ExecuteCommand(command, argument);
        }
    }

    static void ExecuteCommand(string command, string argument)
    {
        switch (command)
        {
            case HelpCommand:
                ShowHelp();
                break;
            case ProfileCommand:
                ShowProfile();
                break;
            case AddCommand:
                AddTodo(argument);
                break;
            case ViewCommand:
                ViewTodos(argument);
                break;
            case ReadCommand:
                ReadTodo(argument);
                break;
            case DoneCommand:
                MarkTodoDone(argument);
                break;
            case DeleteCommand:
                DeleteTodo(argument);
                break;
            case UpdateCommand:
                UpdateTodo(argument);
                break;
            default:
                Console.WriteLine($"Неизвестная команда. Введите {HelpCommand}, чтобы увидеть список команд");
                break;
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine($"  {HelpCommand,-8} - список команд");
        Console.WriteLine($"  {ProfileCommand,-8} - данные пользователя");
        Console.WriteLine($"  {AddCommand} \"текст задачи\" - добавить задачу");
        Console.WriteLine($"  {ViewCommand,-8} [-isda] - показать задачи. Флаги: --index, --status, --update-date, --all");
        Console.WriteLine($"  {ReadCommand} <idx> - прочитать задачу целиком");
        Console.WriteLine($"  {AddCommand} --multiline (-m) - многострочная задача, завершить строкой !end");
        Console.WriteLine($"  {DoneCommand} <idx> - отметить задачу выполненной");
        Console.WriteLine($"  {DeleteCommand} <idx> - удалить задачу");
        Console.WriteLine($"  {UpdateCommand} <idx> \"новый текст\" - изменить текст задачи");
        Console.WriteLine($"  {ExitCommand,-8} - выход из программы");
        Console.WriteLine("  <idx> - номер задачи из списка view");
    }

    static void ShowProfile()
    {
        Console.WriteLine(profile.GetInfo());
    }

    static void AddTodo(string argument)
    {
        string? todoText = argument.Trim() switch
        {
            "--multiline" or "--multi-line" or "-m" => ReadMultiline(),
            _ => ExtractText(argument)
        };
        if (todoText is null)
            return;
        if (string.IsNullOrWhiteSpace(todoText))
        {
            Console.WriteLine($"Укажите текст задачи: {AddCommand} \"текст задачи\"");
            return;
        }

        todos.Add(new TodoItem(todoText));
        Console.WriteLine($"Задача добавлена: {todoText}");
    }


    static string? ReadMultiline()
    {
        var lines = new List<string>();
        while (true)
        {
            string? line = ReadInput(Prompt);
            if (line is null)
                return null;
            if (line == "!end")
                return string.Join('\n', lines);
            lines.Add(line);
        }
    }

    static void ViewTodos(string argument)
    {
        string[] flags = argument.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        bool showIndex = false;
        bool showStatus = false;
        bool showDate = false;
        foreach (string flag in flags)
        {
            switch (flag)
            {
                case "--all": showIndex = showStatus = showDate = true; break;
                case "--index": showIndex = true; break;
                case "--status": showStatus = true; break;
                case "--update-date": showDate = true; break;
                default:
                    if (!flag.StartsWith('-') || flag.Length < 2 || flag[1..].Any(ch => !"isda".Contains(ch)))
                    {
                        Console.WriteLine($"Неизвестный флаг: {flag}");
                        return;
                    }
                    showIndex |= flag.Contains('i') || flag.Contains('a');
                    showStatus |= flag.Contains('s') || flag.Contains('a');
                    showDate |= flag.Contains('d') || flag.Contains('a');
                    break;
            }
        }

        todos.View(showIndex, showStatus, showDate);
    }




    static void ReadTodo(string argument)
    {
        TodoItem? item = todos.GetItem(ParseIndex(argument));
        if (item is not null)
            Console.WriteLine(item.GetFullInfo());
    }

    static void MarkTodoDone(string argument)
    {
        TodoItem? item = todos.GetItem(ParseIndex(argument));
        item?.MarkDone();
    }

    static void DeleteTodo(string argument)
    {
        todos.Delete(ParseIndex(argument));
    }

    static void UpdateTodo(string argument)
    {
        string[] argumentParts = argument.Split(' ', 2);
        int index = ParseIndex(argumentParts[0]);
        if (index == InvalidIndex)
        {
            return;
        }

        string newText = argumentParts.Length > 1 ? ExtractText(argumentParts[1]) : string.Empty;
        if (newText == string.Empty)
        {
            Console.WriteLine($"Укажите новый текст: {UpdateCommand} <idx> \"новый текст\"");
            return;
        }

        todos.GetItem(index)?.UpdateText(newText);
        Console.WriteLine($"Задача {index + 1} обновлена: {newText}");
    }

    static string ExtractText(string argument)
    {
        string text = argument.Trim();
        return text.Length >= 2 && text[0] == '"' && text[^1] == '"' ? text[1..^1] : text;
    }

    static int ParseIndex(string argument)
    {
        if (!int.TryParse(argument, out int number) || number < 1 || number > todos.Count)
        {
            Console.WriteLine($"Нет задачи с номером \"{argument}\". Номера задач можно посмотреть командой {ViewCommand}");
            return InvalidIndex;
        }
        return number - 1;
    }


}
