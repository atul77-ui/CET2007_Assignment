using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using CET2007_Assignment.Models;
using Microsoft.VisualBasic;

namespace CET2007_Assignment.Data;

public sealed class JsonTaskRepository : ITaskRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = {new JsonStringEnumConverter()}
    };

    private readonly string _filePath;

    public JsonTaskRepository(string filePath)
    {
        _filePath = Path.GetFullPath(filePath);
    }

    public List<Project> Load()
    {
        // No file yet meand nothing has been saved, That is not an error.
        if (!File.Exists(_filePath))
            return new List<Project>();

        try
        {
            string json = File.ReadAllText(_filePath);
            List<StoredProject>? stored =
                JsonSerializer.Deserialize<List<StoredProject>>(json, Options);

            if (stored is null)
                throw DamagedFile("It is empty");

            List<Project> projects = stored.Select(ToProject).ToList();
            CheckIdsAreUnique(projects);
            return projects;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NullReferenceException)
        {
            throw DamagedFile("It contains invalid data", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StorageException($"The task file could not be opened: {_filePath}", ex);
        }
    }


    public void Save(List<Project> projects)
    {
        string json = JsonSerializer.Serialize(projects.Select(ToStored).ToList(), Options);
        string temporaryPath = _filePath + ".tmp";

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

            // Write a new file first, then swap it in, so an interrupted save doesnot damage the old file
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        catch(Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StorageException($"The change could not be saved to: {_filePath}", ex);
        }
    }

    private static Project ToProject(StoredProject stored)
    {
        var project = new Project(stored.Id, stored.Name, stored.Description);

        foreach (StoredTask task in stored.Tasks)
        {
            project.AddTask(new TaskItem(
                task.Id, task.Title, task.Description, task.CreatedAt,
                task.DueDate, task.Priority, task.Status, task.Assignee, project.Id));
        }

        return project;
    }

    private static StoredProject ToStored(Project project) => new()
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description,
        Tasks = project.Tasks.Select(task => new StoredTask
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            CreatedAt = task.CreatedAt,
            DueDate = task.DueDate,
            Priority = task.Priority,
            Status = task.Status,
            Assignee = task.Assignee
        }).ToList()
    };

    private void CheckIdsAreUnique(List<Project> projects)
    {
        List<string> ids = projects.Select(project => project.Id)
            .Concat(projects.SelectMany(project => project.Tasks).Select(task => task.Id))
            .ToList();

        if (ids.Distinct().Count() != ids.Count)
            throw DamagedFile("An ID is used more than once.");
    }

    private StorageException DamagedFile(string reason, Exception? innerException = null) =>
        new($"The task file cannot be used because {reason}. It was not changed: {_filePath}",
            innerException);

    // These two classes describe what the JSON file looks like.
    private sealed class StoredProject
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public string Description { get; set; } = "";
        public required List<StoredTask> Tasks { get; set; }
    }

    private sealed class StoredTask
    {
        public required string Id { get; set; }
        public required string Title { get; set; }
        public string Description { get; set; } = "";
        public required DateTime CreatedAt { get; set; }
        public required DateOnly DueDate { get; set;  }
        public required Priority Priority { get; set; } 
        public required TaskState Status { get; set; }
        public required string Assignee { get; set; }
    }
}