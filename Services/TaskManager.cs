using CET2007_Assignment.Data;
using CET2007_Assignment.Models;

namespace CET2007_Assignment.Services;

public sealed class TaskManager
{
    private readonly List<Project> _projects;
    private readonly ITaskRepository _repository;
    private readonly TimeProvider _clock;

    public TaskManager(ITaskRepository repository, TimeProvider clock)
    {
        _repository = repository;
        _clock = clock;
        _projects = repository.Load();
    }

    public List<Project> GetProjects() => _projects.ToList();

    public Project CreateProject(string name, string description)
    {
        var project = new Project(Guid.NewGuid().ToString(), name, description);

        if (_projects.Any(existing =>
            existing.Name.Equals(project.Name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("A project with this name already exists.");
        }

        _projects.Add(project);
        SaveOrUndo(() => _projects.Remove(project));
        return project;
    }

    public bool DeleteProject(string id)
    {
        int index = _projects.FindIndex(project => project.Id == id);
        if (index < 0)
            return false;

        Project project = _projects[index];
        _projects.RemoveAt(index);
        SaveOrUndo(() => _projects.Insert(index, project));
        return true;
    }

    public TaskItem CreateTask(
        string projectId, string title, string description, 
        DateOnly dueDate, Priority priority, string assignee)
    {
        Project project = FindProject(projectId);
        var task = new TaskItem(
            Guid.NewGuid().ToString(), title, description, _clock.GetLocalNow().DateTime,
            dueDate, priority, TaskState.ToDo, assignee, project.Id);

        project.AddTask(task);
        SaveOrUndo(() => project.RemoveTask(task.Id));
        return task;
    }

    private Project FindProject(string id) =>
        _projects.FirstOrDefault(project => project.Id == id)
        ?? throw new KeyNotFoundException("No projet was found with that id");

    private void SaveOrUndo(Action undo)
    {
        try
        {
            _repository.Save(_projects);
        }
        catch (StorageException)
        {
            undo();
            throw;
        }
    }
}