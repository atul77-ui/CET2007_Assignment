using System.Globalization;
using CET2007_Assignment.Data;

namespace CET2007_Assignment.Logging;

public sealed class FileLogger : ILogger
{
    private static readonly FileLogger instance = new();
    private readonly string _filePath;

    private FileLogger()
    {
        _filePath = Path.Combine(DataFolder.Location, "actions.txt");
    }

    public static FileLogger Instance => instance;

    public void Log(string message)
    {
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        try
        {
            Directory.CreateDirectory(DataFolder.Location);
            File.AppendAllText(_filePath, $"{time} | {message}{Environment.NewLine}");
        }
        catch(Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Warning: the log file cannot be written");
        }
    }
}