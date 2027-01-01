using CET2007_Assignment.Models;

namespace CET2007_Assignment.Sorting;

public sealed class SortByDueDate : ISortStrategy
{
    public List<TaskItem> Sort(IEnumerable<TaskItem> tasks) =>
        tasks.OrderBy(task => task.DueDate)
            .ThenBy(task => task.Id, StringComparer.Ordinal)
            .ToList();
}