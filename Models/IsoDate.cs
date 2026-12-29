using System.Globalization;

namespace CET2007_Assignment.Models;

public static class IsoDate
{
    private const string Format = "yyyy-MM-dd";

    public static string ToText(DateOnly date) =>
        date.ToString(Format, CultureInfo.InvariantCulture);

    public static bool TryParse(string text, out DateOnly date) =>
        DateOnly.TryParseExact(
            text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}

