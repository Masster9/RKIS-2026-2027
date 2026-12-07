#nullable enable
namespace TodoListApp;

class Program
{
    const string Prompt = "> ";
    internal static bool ExitRequested { get; set; }

    static void Main()
    {
        Console.WriteLine("Работу выполнили Киснер и Маркелов");
        Profile? entered = ReadProfile();
        if (entered is null)
            return;
        var todos = new TodoList();
        while (!ExitRequested)
        {
            string? input = ReadInput(Prompt);
            if (input is null)
                break;
            if (string.IsNullOrWhiteSpace(input))
                continue;

            ICommand command = CommandParser.Parse(input, todos, entered);
            command.Execute();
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
