namespace CET2007_Assignment.Data;

public static class DataFolder
{
    public static string Location =>
        Path.Combine(Directory.GetCurrentDirectory(), "app-data");
}