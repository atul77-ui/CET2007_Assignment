using CET2007_Assignment.Data;
using CET2007_Assignment.Services;
using CET2007_Assignment.UI;
using CET2007_Assignment.Logging;
using CET2007_Assignment.Sorting;

namespace CET2007_Assignment;

public static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            string path = Path.Combine(DataFolder.Location, "tasks.json");
            var manager = new TaskManager(
                new JsonTaskRepository(path), FileLogger.Instance, new SortByPriority(),
                new TaskSearcher(), TimeProvider.System);

            new ConsoleMenu(manager, Console.In, Console.Out).Run();
            return 0;
        }
        catch (StorageException ex)
        {
            Console.WriteLine(ex.Message);
            return 1;
        }
    }
}

