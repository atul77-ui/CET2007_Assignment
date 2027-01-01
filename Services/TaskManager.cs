using CET2007_Assignment.Logging;
using CET2007_Assignment.Data;
using CET2007_Assignment.Models;
using CET2007_Assignment.Sorting;

namespace CET2007_Assignment.Services;

public sealed class TaskManager
{
    private readonly List<Project> _projects;
    private readonly ITaskRepository _repository;
    private readonly TimeProvider _clock;
    private readonly TaskSearcher _searcher;
    private readonly ILogger _logger;
    private ISortStrategy _sortStrategy;

    public TaskManager(
     ITaskRepository repository, ILogger logger, ISortStrategy sortStrategy,
     TaskSearcher searcher, TimeProvider clock)
    {
        _repository = repository;
        _logger = logger;
        _sortStrategy = sortStrategy;
        _searcher = searcher;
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
        _logger.Log($"PROJECT_CREATED | {project.Name}");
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
        _logger.Log($"PROJECT_DELETED | {project.Name}");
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
        _logger.Log($"TASK_CREATED | {task.Id} | {task.Title}");
        return task;
    }

    public TaskItem? GetTask(string id) => _searcher.SearchById(_projects, id);

    public List<TaskItem> Search(string keyword, TaskState? status) =>
        _searcher.SearchByKeyword(_projects, keyword, status);

    public void SetSortStrategy(ISortStrategy strategy) => _sortStrategy = strategy;

    public List<TaskItem> GetSortedTasks() =>
        _sortStrategy.Sort(_projects.SelectMany(project => project.Tasks));

    public bool UpdateTask(
        string id, string title, string description, DateOnly dueDate,
        Priority priority, string assignee, string projectId)
    {
        TaskItem? task = GetTask(id);
        if (task is null)
            return false;

        Project oldProject = FindProject(task.ProjectId);
        Project newProject = FindProject(projectId);
        string oldTitle = task.Title;
        string oldDescription = task.Description;
        DateOnly oldDueDate = task.DueDate;
        Priority oldPriority = task.Priority;
        string oldAssignee = task.Assignee;

        task.UpdateDetails(title, description, dueDate, priority, assignee);
        MoveTask(task, oldProject, newProject);
        SaveOrUndo(() =>
        {
            MoveTask(task, newProject, oldProject);
            task.UpdateDetails(oldTitle, oldDescription, oldDueDate, oldPriority, oldAssignee);
        });

        _logger.Log($"TASK_UPDATED | {task.Id} | {task.Title}");
        return true;
    }

    public bool UpdateStatus(string id, TaskState status)
    {
        TaskItem? task = GetTask(id);
        if (task is null)
            return false;

        TaskState oldStatus = task.Status;
        if (oldStatus == status)
            return true;

        task.UpdateStatus(status);
        SaveOrUndo(() => task.UpdateStatus(oldStatus));

        _logger.Log($"STATUS_CHANGED | {task.Id} | {oldStatus.ToDisplayText()} -> {status.ToDisplayText()}");
        return true;
    }

    public bool DeleteTask(string id)
    {
        TaskItem? task = GetTask(id);
        if (task is null)
            return false;

        Project project = FindProject(task.ProjectId);
        project.RemoveTask(task.Id);
        SaveOrUndo(() => project.AddTask(task));

        _logger.Log($"TASK_DELETED | {task.Id} | {task.Title}");
        return true;
    }

    private static void MoveTask(TaskItem task, Project from, Project to)
    {
        if (from == to)
            return;

        from.RemoveTask(task.Id);
        to.AddTask(task);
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