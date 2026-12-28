namespace CET2007_Assignment.Models;

internal static class Guard
{
    public static string Required(string? text, string fieldname)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException($"{fieldname} is required.");

        return text.Trim();
    }

    public static T Defined<T>(T value, string fieldname) where T: struct, Enum
    {
        if (!Enum.IsDefined(value))
            throw new ArgumentException($"{fieldname} is not valid.");

        return value;
    }
}