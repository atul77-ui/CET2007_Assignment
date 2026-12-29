namespace CET2007_Assignment.Models;

public sealed class Project
{
    private readonly List<TaskItem> _tasks = new();

    public Project(string id, string name, string? description)
    {
        Id = Guard.Required(id, "Project ID");
        Name = Guard.Required(name, "Project Name");
        Description = (description ?? string.Empty).Trim();
    }

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public IReadOnlyList<TaskItem> Tasks => _tasks;

    public void AddTask(TaskItem task)
    {
        if (_tasks.Any(existing => existing.Id == task.Id))
            throw new ArgumentException("The project already contains this task.");

        task.MoveToProject(Id);
        _tasks.Add(task);
    }
    public bool RemoveTask(string id) => _tasks.RemoveAll(task => task.Id == id) > 0;
}