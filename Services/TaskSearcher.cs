using CET2007_Assignment.Models;

namespace CET2007_Assignment.Services;

public sealed class TaskSearcher
{
    // Accepts the full ID or the start of it.
    // Returns null if no task matches, or if more than one does.
    public TaskItem? SearchById(List<Project> projects, string id)
    {
        string text = id.Trim();
        if (text.Length == 0)
            return null;

        List<TaskItem> matches = projects
            .SelectMany(project => project.Tasks)
            .Where(task => task.Id.StartsWith(text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return matches.Count == 1 ? matches[0] : null;
    }
}