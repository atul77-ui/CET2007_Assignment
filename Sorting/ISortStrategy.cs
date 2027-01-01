using CET2007_Assignment.Models;

namespace CET2007_Assignment.Sorting;

public interface ISortStrategy
{
    List<TaskItem> Sort(IEnumerable<TaskItem> tasks);
}