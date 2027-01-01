using CET2007_Assignment.Data;
using CET2007_Assignment.Logging;
using CET2007_Assignment.Reporting;
using CET2007_Assignment.Services;
using CET2007_Assignment.Sorting;
using CET2007_Assignment.UI;

namespace CET2007_Assignment;

public static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            string path = Path.Combine(DataFolder.Location, "tasks.json");

            var manager = new TaskManager(
                new JsonTaskRepository(path), FileLogger.Instance, new CsvReportGenerator(),
                new SortByPriority(), new TaskSearcher(), TimeProvider.System);

            string reportFolder = Path.Combine(DataFolder.Location, "reports");
            new ConsoleMenu(manager, reportFolder, Console.In, Console.Out).Run();
            return 0;
        }
        catch (StorageException ex)
        {
            Console.WriteLine(ex.Message);
            return 1;
        }
    }
}