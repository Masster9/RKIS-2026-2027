#nullable enable
namespace TodoListApp;

public static class AppInfo
{
    private static readonly Dictionary<Guid, List<TodoItem>> profileTodos = new();

    public static TodoList Todos { get; private set; } = new();
    public static List<Profile> Profiles { get; set; } = new();
    public static Guid? CurrentProfileId { get; private set; }
    public static Profile CurrentProfile => Profiles.Single(profile => profile.Id == CurrentProfileId);
    public static Stack<ICommand> UndoStack { get; } = new();
    public static Stack<ICommand> RedoStack { get; } = new();

    internal static void SignIn(Profile profile, TodoList todos)
    {
        profileTodos[profile.Id] = todos.ToList();
        Todos = new TodoList(profileTodos[profile.Id]);
        CurrentProfileId = profile.Id;
        UndoStack.Clear();
        RedoStack.Clear();
    }

    internal static void SignOut()
    {
        CurrentProfileId = null;
        UndoStack.Clear();
        RedoStack.Clear();
        Todos = new TodoList();
    }
}
