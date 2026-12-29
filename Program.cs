using CET2007_Assignment.Models;

var project = new Project("p1", "Website", "Test project");
var task = new TaskItem(
    "t1", "Fix login","", DateTime.Now, new DateOnly(2027, 1, 8),
    Priority.High, TaskState.InProgress, "Ram", "p1");

project.AddTask(task);
Console.WriteLine(task.GetSummary());
Console.WriteLine($"Tasks in project: {project.Tasks.Count}");

try
{
    task.UpdateDetails("", "", new DateOnly(2027, 1, 8), Priority.Low, "Ram");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error updating task: {ex.Message}");
}