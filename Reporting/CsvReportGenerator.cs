using System.Text;
using CET2007_Assignment.Data;
using CET2007_Assignment.Models;

namespace CET2007_Assignment.Reporting;

public sealed class CsvReportGenerator : IReportGenerator
{
    public void Export(List<Project> projects, DateOnly today, int days, string path)
    {
        var csv = new StringBuilder();
        csv.AppendLine("Group,Title,Project,Assignee,DueDate,Priority,Status");
        AddRows(csv, "Overdue", projects, task => task.IsOverdue(today));
        AddRows(csv, "Upcoming", projects, task => task.IsUpcoming(today, days));

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StorageException(
                "The report could not be saved. If it is open in Excel, close it and try again.", ex);
        }
    }

    private static void AddRows(
        StringBuilder csv, string group, List<Project> projects, Func<TaskItem, bool> belongs)
    {
        foreach (Project project in projects)
        {
            foreach (TaskItem task in project.Tasks.Where(belongs).OrderBy(task => task.DueDate))
            {
                string[] values =
                {
                    group, task.Title, project.Name, task.Assignee,
                    IsoDate.ToText(task.DueDate), task.Priority.ToString(),
                    task.Status.ToDisplayText()
                };
                csv.AppendLine(string.Join(",", values.Select(Escape)));
            }
        }
    }

    // Text with a comma or quote must be inside quotes, or Excel splits it.
    private static string Escape(string value) =>
        value.Contains(',') || value.Contains('"')
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
}