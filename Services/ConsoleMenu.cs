using CET2007_Assignment.Data;
using CET2007_Assignment.Models;
using CET2007_Assignment.Services;
using CET2007_Assignment.Sorting;

namespace CET2007_Assignment.UI;

public sealed class ConsoleMenu
{
    private static readonly (string Text, Priority Value)[] PriorityOptions =
    {
        ("Low", Priority.Low),
        ("Medium", Priority.Medium),
        ("High", Priority.High),
        ("Critical", Priority.Critical)
    };

    private static readonly (string Text, TaskState Value)[] StatusOptions =
    {
        ("To Do", TaskState.ToDo),
        ("In Progress", TaskState.InProgress),
        ("Done", TaskState.Done)
    };

    private static readonly (string Text, TaskState? Value)[] StatusFilterOptions =
    {
        ("Any", null),
        ("To Do", TaskState.ToDo),
        ("In Progress", TaskState.InProgress),
        ("Done", TaskState.Done)
    };

    private static readonly (string Text, ISortStrategy Value)[] SortOptions =
    {
        ("Priority", new SortByPriority()),
        ("Due date", new SortByDueDate())
    };

    private readonly TaskManager _manager;
    private readonly string _reportFolder;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleMenu(
    TaskManager manager, string reportFolder, TextReader input, TextWriter output)
    {
        _manager = manager;
        _reportFolder = reportFolder;
        _input = input;
        _output = output;
    }

    public void Run()
    {
        try
        {
            bool running = true;
            while (running)
            {
                ShowMenu();
                running = HandleChoice(Prompt("Choose an option: "));
            }
        }
        catch (EndOfStreamException)
        {
            _output.WriteLine();
        }

        _output.WriteLine("Goodbye. All changes are saved");
    }

    private void ShowMenu()
    {
        _output.WriteLine();
        _output.WriteLine("== Task & Project Tracker ===");
        _output.WriteLine("1. Create a project");
        _output.WriteLine("2. View projects");
        _output.WriteLine("3. Create a task");
        _output.WriteLine("4. Update a task");
        _output.WriteLine("5. Update a task's status");
        _output.WriteLine("6. Delete a task");
        _output.WriteLine("7. Delete a project");
        _output.WriteLine("8. Search tasks");
        _output.WriteLine("9. List and sort tasks");
        _output.WriteLine("10. Overdue and upcoming report");
        _output.WriteLine("0. Exit");
    }

    // Return false when user wants to exit
    private bool HandleChoice(string choice)
    {
        try
        {
            switch (choice)
            {
                case "1": HandleCreateProject(); 
                    break;
                case "2": HandleViewProjects();
                    break;
                case "3": HandleCreateTask();
                    break;
                case "4": HandleUpdateTask();
                    break;
                case "5": HandleUpdateStatus();
                    break;
                case "6": HandleDeleteTask();
                    break;
                case "7": HandleDeleteProject();
                    break;
                case "8": HandleSearch();
                    break;
                case "9":
                    HandleSort();
                    break;
                case "10": HandleExport();
                    break;
                case "0": return false;
                default: _output.WriteLine("Please choose an option from the menu.");
                    break;
            }
        }
        catch (Exception ex) when (
            ex is StorageException or ArgumentException or KeyNotFoundException)
        {
            _output.WriteLine(ex.Message);
        }

        return true;
    }

    private void HandleCreateProject()
    {
        string name = PromptRequired("Project name");
        string description = Prompt("Description (optional): ");

        Project project = _manager.CreateProject(name, description);
        _output.WriteLine($"Project created: {project.Name}");
    }

    private void HandleViewProjects()
    {
        List<Project> projects = _manager.GetProjects();
        if (projects.Count == 0)
        {
            _output.WriteLine("There are no projects yet. Use option 1 to create one.");
            return;
        }

        foreach (Project project in projects)
        {
            _output.WriteLine();
            _output.WriteLine($"{project.Name} ({project.Tasks.Count} task(s)");
            foreach(TaskItem task in project.Tasks)
                _output.WriteLine($" {ShortId(task)} {task.GetSummary()}");
        }
    }

    private void HandleDeleteProject()
    {
        List<Project> projects = _manager.GetProjects();
        if (projects.Count == 0)
        {
            _output.WriteLine("There is no project to delete.");
            return;
        }

        (string Text, string Value)[] options = projects
            .Select(project => (project.Name, project.Id))
            .ToArray();

        string id = PromptChoice("Project", options, projects[0].Id);
        Project selected = projects.First(project => project.Id == id);

        string answer = Prompt(
            $"Delete {selected.Name} and its {selected.Tasks.Count} task(s)? Type yes to confirm: ");
        if (!answer.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            _output.WriteLine("The project was not deleted.");
            return;
        }

        _manager.DeleteProject(id);
        _output.WriteLine("Project deleted.");
    }

    private void HandleCreateTask()
    {
        List<Project> projects = _manager.GetProjects();
        if (projects.Count == 0)
        {
            _output.WriteLine("Create a project first with option 1.");
            return;
        }

        (string Text, string Value)[] projectOptions = projects
            .Select(project => (project.Name, project.Id))
            .ToArray();

        string projectId = PromptChoice("Project", projectOptions, projects[0].Id);
        string title = PromptRequired("Title");
        string description = Prompt("Description (Optional): ");
        DateOnly dueDate = PromptDate("Due date (yyyy-MM-dd)");
        Priority priority = PromptChoice("Priority", PriorityOptions, Priority.Medium);
        string assignee = PromptRequired("Assignee");

        TaskItem task = _manager.CreateTask(
            projectId, title, description, dueDate, priority, assignee);
        _output.WriteLine($"Task created. Id: {ShortId(task)}");
    }

    private void HandleUpdateTask()
    {
        TaskItem? task = PromptTask();
        if (task is null)
            return;

        (string Text, string Value)[] projectOptions = _manager.GetProjects()
            .Select(project => (project.Name, project.Id))
            .ToArray();

        _output.WriteLine("Press Enter to keep the value shown in [brackets].");
        string projectId = PromptChoice("Project", projectOptions, task.ProjectId);
        string title = PromptRequired("Title", task.Title);
        string description = PromptDescription(task.Description);
        DateOnly dueDate = PromptDate("Due date (yyyy-MM-dd)", task.DueDate);
        Priority priority = PromptChoice("Priority", PriorityOptions, task.Priority);
        string assignee = PromptRequired("Assignee", task.Assignee);

        _manager.UpdateTask(
            task.Id, title, description, dueDate, priority, assignee, projectId);
        _output.WriteLine("Task updated.");
    }

    private void HandleUpdateStatus()
    {
        TaskItem? task = PromptTask();
        if (task is null)
            return;

        TaskState status = PromptChoice("New status", StatusOptions, task.Status);
        _manager.UpdateStatus(task.Id, status);
        _output.WriteLine($"Status is now {status.ToDisplayText()}.");
    }

    private void HandleDeleteTask()
    {
        TaskItem? task = PromptTask();
        if (task is null)
            return;

        string answer = Prompt("Delete this task permanently? Type yes to confirm: ");
        if (!answer.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            _output.WriteLine("The task was not deleted.");
            return;
        }

        _manager.DeleteTask(task.Id);
        _output.WriteLine("Task deleted.");
    }

    private void HandleSearch()
    {
        string keyword = Prompt("Keyword or task ID (blank for all): ");
        TaskState? status = PromptChoice("Status", StatusFilterOptions, null);
        ShowTasks(_manager.Search(keyword, status));
    }

    private void HandleSort()
    {
        _manager.SetSortStrategy(PromptChoice("Sort by", SortOptions, SortOptions[0].Value));
        ShowTasks(_manager.GetSortedTasks());
    }

    private void HandleExport()
    {
        _output.WriteLine();
        _output.WriteLine("OVERDUE");
        ShowTasks(_manager.GetOverdueTasks());

        _output.WriteLine();
        _output.WriteLine($"UPCOMING (today and the next {TaskManager.UpcomingDays} days)");
        ShowTasks(_manager.GetUpcomingTasks());

        string path = Path.Combine(
            _reportFolder, $"task-report-{IsoDate.ToText(_manager.Today)}.csv");
        _manager.GenerateReport(path);
        _output.WriteLine();
        _output.WriteLine($"Report saved to: {path}");
    }

    private void ShowTasks(List<TaskItem> tasks)
    {
        if (tasks.Count == 0)
        {
            _output.WriteLine("No tasks to show.");
            return;
        }

        foreach (TaskItem task in tasks)
            _output.WriteLine($" {ShortId(task)} {task.GetSummary()}");

        _output.WriteLine($"{tasks.Count} tasks(s) found.");
    }

    private TaskItem? PromptTask()
    {
        TaskItem? task = _manager.GetTask(Prompt("Task ID (first 8 characters): "));
        _output.WriteLine(task is null
            ? "No single task matches that ID. Use option 2 to see task IDs."
            : task.GetSummary());
        return task;
    }

    private string PromptDescription(string current)
    {
        string value = Prompt($"Description [{current}] (enter - to clear): ");
        if (value == "-")
            return "";

        return value.Length > 0 ? value : current;
    }

    private string Prompt(string text)
    {
        _output.Write(text);
        return _input.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private string PromptRequired(string label, string? current = null)
    {
        while (true)
        {
            string value = Prompt(current is null ? $"{label}: " : $"{label} [{current}]: ");
            if (value.Length > 0)
                return value;
            if (current is not null)
                return current;

            _output.WriteLine($"{label} is required.");
        }
    }

    private DateOnly PromptDate(string label, DateOnly? current = null)
    {
        while (true)
        {
            string value = Prompt(current is null
                ? $"{label}: "
                : $"{label} [{IsoDate.ToText(current.Value)}]: ");

            if (value.Length == 0 && current is not null)
                return current.Value;
            if (IsoDate.TryParse(value, out DateOnly date) && date != default)
                return date;

            _output.WriteLine("Enter a real date, for example 2027-01-08.");
        }
    }

    private T PromptChoice<T>(string label, (string Text, T Value)[] options, T defaultValue)
    {
        string choices = string.Join(", ", options.Select((option, i) => $"{i + 1}={option.Text}"));
        string defaultText = options
            .First(option => EqualityComparer<T>.Default.Equals(option.Value, defaultValue))
            .Text;

        while (true)
        {
            string value = Prompt($"{label} ({choices}) [{defaultText}]: ");
            if (value.Length == 0)
                return defaultValue;
            if (int.TryParse(value, out int number) && number >= 1 && number <= options.Length)
                return options[number - 1].Value;

            _output.WriteLine($"Enter a number from 1 to {options.Length}.");
        }
    }

    private static string ShortId(TaskItem task) =>
        task.Id.Length <= 8 ? task.Id : task.Id[..8];
}