#nullable enable
namespace TodoListApp;

class Program
{
    const string Prompt = "> ";
    internal static bool ExitRequested { get; set; }

    static void Main()
    {
        Console.WriteLine("Работу выполнили Киснер и Маркелов");
        string dataDir = Path.Combine(Environment.CurrentDirectory, "data");
        string profilesPath = Path.Combine(dataDir, "profile.csv");

        try
        {
            FileManager.EnsureDataDirectory(dataDir);
            AppInfo.Profiles = FileManager.LoadProfiles(profilesPath);
            if (!File.Exists(profilesPath))
                FileManager.SaveProfiles(AppInfo.Profiles, profilesPath);

            while (!ExitRequested)
            {
                if (AppInfo.CurrentProfileId is null && !SelectProfile(dataDir, profilesPath))
                    return;

                string? input = ReadInput(Prompt);
                if (input is null)
                    return;
                if (string.IsNullOrWhiteSpace(input))
                    continue;

                ICommand command = CommandParser.Parse(input);
                if (command is ChangeCommand change)
                    change.ExecuteAndRemember();
                else
                    command.Execute();
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Console.WriteLine($"Ошибка работы с данными: {error.Message}");
        }
    }

    private static bool SelectProfile(string dataDir, string profilesPath)
    {
        while (true)
        {
            string? choice = ReadInput("Войти в существующий профиль? [y/n] ")?.Trim().ToLowerInvariant();
            if (choice is null)
                return false;
            if (choice is not ("y" or "n"))
            {
                Console.WriteLine("Введите y или n.");
                continue;
            }

            string? login = ReadInput("Логин: ")?.Trim();
            if (login is null)
                return false;
            if (login.Length == 0)
            {
                Console.WriteLine("Логин не может быть пустым.");
                continue;
            }

            Profile? existing = AppInfo.Profiles.Find(p => p.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
            if (choice == "n" && existing is not null)
            {
                Console.WriteLine("Логин уже занят.");
                continue;
            }

            string? password = ReadPassword();
            if (password is null)
                return false;
            if (choice == "y")
            {
                if (existing is null || !existing.CheckPassword(password))
                {
                    Console.WriteLine("Неверный логин или пароль.");
                    continue;
                }
                OpenProfile(dataDir, existing);
                return true;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Пароль не может быть пустым.");
                continue;
            }

            string? firstName = ReadInput("Введите имя: ");
            string? lastName = ReadInput("Введите фамилию: ");
            if (firstName is null || lastName is null)
                return false;

            int year;
            while (true)
            {
                string? input = ReadInput("Введите год рождения: ");
                if (input is null)
                    return false;
                if (FileManager.TryParseBirthYear(input, out year))
                    break;
                Console.WriteLine("Введите корректный год рождения.");
            }

            var profile = Profile.Create(login, password, firstName, lastName, year);
            bool importLegacy = AppInfo.Profiles.Count == 0 &&
                FileManager.MatchesLegacyProfile(profile, Path.Combine(dataDir, "profile.txt"));

            OpenProfile(dataDir, profile, importLegacy);
            AppInfo.Profiles.Add(profile);
            FileManager.SaveProfiles(AppInfo.Profiles, profilesPath);
            return true;
        }
    }

    private static void OpenProfile(string dataDir, Profile profile, bool importLegacy = false)
    {
        string todoFilePath = Path.Combine(dataDir, $"todos_{profile.Id}.csv");
        TodoList todos = FileManager.LoadTodos(importLegacy ? Path.Combine(dataDir, "todo.csv") : todoFilePath);
        if (!File.Exists(todoFilePath))
            FileManager.SaveTodos(todos, todoFilePath);
        AppInfo.SignIn(profile, todos);
        FileManager.SubscribeToChanges(AppInfo.Todos, todoFilePath);
    }

    private static string? ReadInput(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }

    private static string? ReadPassword()
    {
        if (Console.IsInputRedirected)
            return ReadInput("Пароль: ");

        Console.Write("Пароль: ");
        var password = new System.Text.StringBuilder();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }
            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                password.Length--;
            else if (!char.IsControl(key.KeyChar))
                password.Append(key.KeyChar);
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
