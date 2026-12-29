using CET2007_Assignment.Data;
using CET2007_Assignment.Models;

string path = Path.Combine(DataFolder.Location, "task.json");
Console.WriteLine($"File: {path}");

var project = new Project("p1","Website", "Test project");
project.AddTask(new TaskItem(
    "t1", "Fix Login", "", DateTime.Now, new DateOnly(2027, 1, 8),
    Priority.High, TaskState.InProgress, "Ram", "p1"));

try
{
    var repository = new JsonTaskRepository(path);
    repository.Save(new List<Project> { project });
    Console.WriteLine("Saaved");

    List<Project> loaded = repository.Load();
    Console.WriteLine($"Loaded: {loaded[0].Name}");
    Console.WriteLine(loaded[0].Tasks[0].GetSummary());
}
catch (StorageException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine($"Cause: {ex.InnerException?.Message}");
}