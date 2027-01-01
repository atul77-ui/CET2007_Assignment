using CET2007_Assignment.Models;

namespace CET2007_Assignment.Sorting;

public sealed class SortByPriority : ISortStrategy
{
    public List<TaskItem> Sort(IEnumerable<TaskItem> tasks) =>
        tasks.OrderByDescending(task => task.Priority)
            .ThenBy(Task => Task.Id, StringComparer.Ordinal)
            .ToList();
}