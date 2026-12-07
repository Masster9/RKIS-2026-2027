#nullable enable
namespace TodoListApp;

class Program
{
    const string Prompt = "> ";
    internal static string TodoFilePath { get; private set; } = "";
    internal static bool ExitRequested { get; set; }

    static void Main()
    {
        Console.WriteLine("Работу выполнили Киснер и Маркелов");
        string dataDir = Path.Combine(Environment.CurrentDirectory, "data");
        string profilePath = Path.Combine(dataDir, "profile.txt");
        TodoFilePath = Path.Combine(dataDir, "todo.csv");

        Profile? entered;
        try
        {
            FileManager.EnsureDataDirectory(dataDir);
            entered = File.Exists(profilePath) ? FileManager.LoadProfile(profilePath) : ReadProfile();
            if (entered is null)
                return;
            if (!File.Exists(profilePath))
                FileManager.SaveProfile(entered, profilePath);

            AppInfo.CurrentProfile = entered;
            AppInfo.Todos = FileManager.LoadTodos(TodoFilePath);
            if (!File.Exists(TodoFilePath))
                FileManager.SaveTodos(AppInfo.Todos, TodoFilePath);
        }
        catch (IOException error)
        {
            Console.WriteLine($"Ошибка чтения данных: {error.Message}");
            return;
        }
        while (!ExitRequested)
        {
            string? input = ReadInput(Prompt);
            if (input is null)
                break;
            if (string.IsNullOrWhiteSpace(input))
                continue;

            ICommand command = CommandParser.Parse(input);
            try
            {
                if (command is ChangeCommand change)
                    change.ExecuteAndRemember();
                else
                    command.Execute();
            }
            catch (IOException error)
            {
                Console.WriteLine($"Ошибка записи данных: {error.Message}");
                return;
            }
        }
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

    internal static string? ReadMultiline()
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
}
