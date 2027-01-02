using CET2007_Assignment.Models;

namespace CET2007_Assignment.Tests;

internal static class TestData
{
    public static readonly DateOnly Today = new(2027, 1, 1);

    public static TaskItem CreateTask(
        string id = "t1",
        string title = "Test task",
        string assignee = "Ram",
        Priority priority = Priority.Medium,
        TaskState status = TaskState.ToDo,
        DateOnly? dueDate = null) =>
        new(id, title, "", new DateTime(2027, 1, 1), dueDate ?? Today, priority, status, assignee, "p1");
}