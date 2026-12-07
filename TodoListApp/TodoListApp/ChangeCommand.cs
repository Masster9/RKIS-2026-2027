namespace TodoListApp;

public abstract class ChangeCommand : ICommand
{
    protected static TodoList Todos => AppInfo.Todos;
    protected bool Changed { get; set; }

    public void Execute()
    {
        Changed = false;
        Apply();
        if (Changed)
            Save();
    }

    public void Unexecute()
    {
        Revert();
        Save();
    }

    protected abstract void Apply();
    protected abstract void Revert();

    internal void ExecuteAndRemember()
    {
        Execute();
        if (Changed)
        {
            AppInfo.UndoStack.Push(this);
            AppInfo.RedoStack.Clear();
        }
    }

    private static void Save() => FileManager.SaveTodos(Todos, Program.TodoFilePath);
}
