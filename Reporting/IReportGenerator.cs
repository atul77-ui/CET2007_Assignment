using CET2007_Assignment.Models;

namespace CET2007_Assignment.Reporting;

public interface IReportGenerator
{
    void Export(List<Project> projects, DateOnly today, int dayts, string path);
}