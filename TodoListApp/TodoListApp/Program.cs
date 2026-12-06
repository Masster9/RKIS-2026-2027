namespace TodoListApp;

class Program
{
    const int InitialCapacity = 2;
    const int GrowthFactor = 2;
    const string Prompt = "> ";

    const string HelpCommand = "help";
    const string ProfileCommand = "profile";
    const string AddCommand = "add";
    const string ViewCommand = "view";
    const string ExitCommand = "exit";

    static void Main(string[] args)
    {
        Console.WriteLine("Работу выполнили Киснер и Маркелов");

        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine();
        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine();
        Console.Write("Введите год рождения: ");
        int birthYear = int.Parse(Console.ReadLine());

        int age = DateTime.Now.Year - birthYear;
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

        string[] todos = new string[InitialCapacity];
        int todoCount = 0;

        while (true)
        {
            Console.Write(Prompt);
            string[] inputParts = Console.ReadLine().Split(' ', 2);
            string command = inputParts[0];
            string argument = inputParts.Length > 1 ? inputParts[1] : string.Empty;

            if (command == ExitCommand)
            {
                break;
            }

            if (command == HelpCommand)
            {
                Console.WriteLine("Доступные команды:");
                Console.WriteLine($"  {HelpCommand,-8} - список команд");
                Console.WriteLine($"  {ProfileCommand,-8} - данные пользователя");
                Console.WriteLine($"  {AddCommand} \"текст задачи\" - добавить задачу");
                Console.WriteLine($"  {ViewCommand,-8} - показать все задачи");
                Console.WriteLine($"  {ExitCommand,-8} - выход из программы");
            }
            else if (command == ProfileCommand)
            {
                Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            }
            else if (command == AddCommand)
            {
                string todoText = argument.Trim().Trim('"');
                if (todoText == string.Empty)
                {
                    Console.WriteLine($"Укажите текст задачи: {AddCommand} \"текст задачи\"");
                    continue;
                }

                if (todoCount == todos.Length)
                {
                    string[] expandedTodos = new string[todos.Length * GrowthFactor];
                    for (int i = 0; i < todoCount; i++)
                    {
                        expandedTodos[i] = todos[i];
                    }
                    todos = expandedTodos;
                }

                todos[todoCount] = todoText;
                todoCount++;
                Console.WriteLine($"Задача добавлена: {todoText}");
            }
            else if (command == ViewCommand)
            {
                Console.WriteLine("Задачи:");
                for (int i = 0; i < todoCount; i++)
                {
                    Console.WriteLine($"  {todos[i]}");
                }
            }
            else
            {
                Console.WriteLine($"Неизвестная команда. Введите {HelpCommand}, чтобы увидеть список команд");
            }
        }
    }
}
