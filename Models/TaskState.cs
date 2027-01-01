namespace CET2007_Assignment.Models;

public enum TaskState
{
    ToDo,
    InProgress,
    Done
}

public static class  TaskStateExtensions
{
    public static string ToDisplayText(this TaskState state) => state switch
    {
        TaskState.ToDo => "To Do",
        TaskState.InProgress => "In Progress",
          _ => state.ToString()
    };
}