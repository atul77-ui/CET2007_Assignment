using CET2007_Assignment.Data;
using CET2007_Assignment.Models;
using CET2007_Assignment.Services;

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

    private readonly TaskManager _manager;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleMenu(TaskManager manager, TextReader input, TextWriter output)
    {
        _manager = manager;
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
                running = HandleChoice(Prompt("Choose an option"));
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
        _output.WriteLine("7. Delete a project");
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
                case "7": HandleDeleteProject();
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
            _output.WriteLine("There is no project to delete");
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

    private string Prompt(string text)
    {
        _output.Write(text);
        return _input.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private string PromptRequired(string label)
    {
        while (true)
        {
            string value = Prompt($"{label}: ");
            if (value.Length > 0)
                return value;

            _output.WriteLine($"{label} is required.");
        }
    }

    private DateOnly PromptDate(string label)
    {
        while (true)
        {
            string value = Prompt($"{label}");
            if (IsoDate.TryParse(value, out DateOnly date) && date != default)
                return date;

            _output.WriteLine($"Enter a real date, for example {DateTime.Now}");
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