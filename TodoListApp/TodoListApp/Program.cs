namespace TodoListApp;

class Program
{
    const int InitialCapacity = 2;
    const int GrowthFactor = 2;
    const int InvalidIndex = -1;
    const string Prompt = "> ";
    const string DateFormat = "dd.MM.yyyy HH:mm";
    const string DoneText = "сделано";
    const string NotDoneText = "не сделано";

    const string HelpCommand = "help";
    const string ProfileCommand = "profile";
    const string AddCommand = "add";
    const string ViewCommand = "view";
    const string DoneCommand = "done";
    const string DeleteCommand = "delete";
    const string UpdateCommand = "update";
    const string ReadCommand = "read";
    const string ExitCommand = "exit";

    static string firstName;
    static string lastName;
    static int birthYear;

    static string[] todos = new string[InitialCapacity];
    static bool[] statuses = new bool[InitialCapacity];
    static DateTime[] dates = new DateTime[InitialCapacity];
    static int todoCount = 0;

    static void Main(string[] args)
    {
        Console.WriteLine("Работу выполнили Киснер и Маркелов");
        ReadProfile();
        RunCommandLoop();
    }

    static string? ReadInput(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }

    static void ReadProfile()
    {
        firstName = ReadInput("Введите имя: ") ?? string.Empty;
        lastName = ReadInput("Введите фамилию: ") ?? string.Empty;
        while (true)
        {
            string? input = ReadInput("Введите год рождения: ");
            if (input is null)
                return;
            if (int.TryParse(input, out birthYear) && birthYear > 0 && birthYear <= DateTime.Now.Year)
                break;
            Console.WriteLine("Введите корректный год рождения.");
        }
        int age = DateTime.Now.Year - birthYear;
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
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
                ViewTodos();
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
        Console.WriteLine($"  {ViewCommand,-8} - показать все задачи");
        Console.WriteLine($"  {DoneCommand} <idx> - отметить задачу выполненной");
        Console.WriteLine($"  {DeleteCommand} <idx> - удалить задачу");
        Console.WriteLine($"  {UpdateCommand} <idx> \"новый текст\" - изменить текст задачи");
        Console.WriteLine($"  {ExitCommand,-8} - выход из программы");
        Console.WriteLine("  <idx> - номер задачи из списка view");
    }

    static void ShowProfile()
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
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

        if (todoCount == todos.Length)
        {
            ExpandArrays();
        }

        todos[todoCount] = todoText;
        statuses[todoCount] = false;
        dates[todoCount] = DateTime.Now;
        todoCount++;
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

    static void ViewTodos()
    {
        if (todoCount == 0)
        {
            Console.WriteLine("Список задач пуст");
            return;
        }

        for (int i = 0; i < todoCount; i++)
        {
            string status = statuses[i] ? DoneText : NotDoneText;
            Console.WriteLine($"{i + 1} {todos[i]} {status} {dates[i].ToString(DateFormat)}");
        }
    }

    static void MarkTodoDone(string argument)
    {
        int index = ParseIndex(argument);
        if (index == InvalidIndex)
        {
            return;
        }

        statuses[index] = true;
        dates[index] = DateTime.Now;
        Console.WriteLine($"Задача {index + 1} отмечена выполненной");
    }

    static void DeleteTodo(string argument)
    {
        int index = ParseIndex(argument);
        if (index == InvalidIndex)
        {
            return;
        }

        string deletedText = todos[index];
        for (int i = index; i < todoCount - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        todoCount--;
        todos[todoCount] = null;
        statuses[todoCount] = false;
        dates[todoCount] = default;
        Console.WriteLine($"Задача удалена: {deletedText}");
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

        todos[index] = newText;
        dates[index] = DateTime.Now;
        Console.WriteLine($"Задача {index + 1} обновлена: {newText}");
    }

    static string ExtractText(string argument)
    {
        string text = argument.Trim();
        return text.Length >= 2 && text[0] == '"' && text[^1] == '"' ? text[1..^1] : text;
    }

    static int ParseIndex(string argument)
    {
        if (!int.TryParse(argument, out int number) || number < 1 || number > todoCount)
        {
            Console.WriteLine($"Нет задачи с номером \"{argument}\". Номера задач можно посмотреть командой {ViewCommand}");
            return InvalidIndex;
        }
        return number - 1;
    }

    static void ExpandArrays()
    {
        int newCapacity = todos.Length * GrowthFactor;
        string[] expandedTodos = new string[newCapacity];
        bool[] expandedStatuses = new bool[newCapacity];
        DateTime[] expandedDates = new DateTime[newCapacity];

        for (int i = 0; i < todoCount; i++)
        {
            expandedTodos[i] = todos[i];
            expandedStatuses[i] = statuses[i];
            expandedDates[i] = dates[i];
        }

        todos = expandedTodos;
        statuses = expandedStatuses;
        dates = expandedDates;
    }
}
