using System.Globalization;
using System.Text;

namespace TodoListApp;

public static class FileManager
{
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfiles(IEnumerable<Profile> profiles, string filePath)
    {
        var lines = new List<string> { "Id;Login;Password;FirstName;LastName;BirthYear" };
        foreach (Profile profile in profiles)
        {
            lines.Add($"{profile.Id};{Encode(profile.Login)};{Encode(profile.Password)};" +
                $"{Encode(profile.FirstName)};{Encode(profile.LastName)};{profile.BirthYear}");
        }
        WriteLines(filePath, lines);
    }

    public static List<Profile> LoadProfiles(string filePath)
    {
        var profiles = new List<Profile>();
        if (!File.Exists(filePath))
            return profiles;

        foreach (string line in File.ReadLines(filePath))
        {
            if (line.Length == 0 || line == "Id;Login;Password;FirstName;LastName;BirthYear")
                continue;
            string[] data = SplitRow(line);
            if (data.Length != 6 || !Guid.TryParse(data[0], out Guid id) || id == Guid.Empty ||
                !TryParseBirthYear(data[5], out int birthYear))
                throw new InvalidDataException("Неверная строка в profile.csv.");

            string login = Decode(data[1]);
            if (string.IsNullOrWhiteSpace(login) || profiles.Any(profile => profile.Id == id ||
                profile.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException("Неверный или повторяющийся логин в profile.csv.");

            profiles.Add(new Profile(id, login, Decode(data[2]), Decode(data[3]), Decode(data[4]), birthYear));
        }
        return profiles;
    }

    internal static bool MatchesLegacyProfile(Profile profile, string filePath)
    {
        if (!File.Exists(filePath))
            return false;

        string[] data = SplitRow(File.ReadAllText(filePath).TrimEnd('\r', '\n'));
        return data.Length == 3 && TryParseBirthYear(data[2], out int year) && year == profile.BirthYear &&
            Decode(data[0]) == profile.FirstName && Decode(data[1]) == profile.LastName;
    }

    internal static bool TryParseBirthYear(string input, out int year) =>
        int.TryParse(input, out year) && year > 0 && year <= DateTime.Now.Year;

    internal static void SubscribeToChanges(TodoList todos, string filePath)
    {
        void SaveTodoList(TodoItem _) => SaveTodos(todos, filePath);

        todos.OnTodoAdded += SaveTodoList;
        todos.OnTodoDeleted += SaveTodoList;
        todos.OnTodoUpdated += SaveTodoList;
        todos.OnStatusChanged += SaveTodoList;
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var lines = new List<string> { "Index;Text;Status;LastUpdate" };
        int index = 0;
        foreach (TodoItem item in todos)
        {
            lines.Add($"{index++};{Encode(item.Text)};{item.Status.ToString()};{item.LastUpdate:O}");
        }
        WriteLines(filePath, lines);
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath))
            return todos;

        foreach (string line in File.ReadLines(filePath))
        {
            if (line.Length == 0 || line.StartsWith("Index;", StringComparison.Ordinal))
                continue;
            string[] data = SplitRow(line);
            if (data.Length != 4 || !int.TryParse(data[0], out int index) || index != todos.Count ||
                !TryParseStoredStatus(data[2], out TodoStatus status) ||
                !DateTime.TryParse(data[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime date))
            {
                throw new InvalidDataException($"Неверная строка задач в файле {Path.GetFileName(filePath)}.");
            }
            todos.Add(new TodoItem(Decode(data[1]), status, date));
        }
        return todos;
    }

    private static bool TryParseStoredStatus(string value, out TodoStatus status)
    {
        if (bool.TryParse(value, out bool done))
        {
            status = done ? TodoStatus.Completed : TodoStatus.NotStarted;
            return true;
        }

        status = default;
        if (!Enum.TryParse<TodoStatus>(value, true, out var parsed) || !Enum.IsDefined(parsed))
            return false;
        status = Enum.Parse<TodoStatus>(value, true);
        return true;
    }

    private static void WriteLines(string filePath, IEnumerable<string> lines)
    {
        string temporary = filePath + ".tmp";
        File.WriteAllLines(temporary, lines);
        File.Move(temporary, filePath, overwrite: File.Exists(filePath));
    }

    private static string[] SplitRow(string line)
    {
        var columns = new List<string>();
        bool quoted = false;
        int start = 0;
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '"')
                quoted = !quoted;
            else if (line[i] == ';' && !quoted)
            {
                columns.Add(line[start..i]);
                start = i + 1;
            }
        }
        if (quoted)
            throw new InvalidDataException("Незакрытая кавычка в строке CSV.");
        columns.Add(line[start..]);
        return columns.ToArray();
    }

    private static string Encode(string text) =>
        "\"" + text.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\"", "\"\"") + "\"";

    private static string Decode(string field)
    {
        if (field.Length < 2 || field[0] != '"' || field[^1] != '"')
            return field;

        string text = field[1..^1].Replace("\"\"", "\"");
        var value = new StringBuilder(text.Length);
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '\\' || i + 1 == text.Length)
            {
                value.Append(text[i]);
                continue;
            }
            switch (text[++i])
            {
                case 'n': value.Append('\n'); break;
                case 'r': value.Append('\r'); break;
                case '\\': value.Append('\\'); break;
                default: value.Append('\\').Append(text[i]); break;
            }
        }
        return value.ToString();
    }
}
