using System.Text;

namespace CateringSystem.Infrastructure;

/// <summary>
/// Generates RFC 4180 CSV output with protection against spreadsheet formula injection.
/// </summary>
public static class CsvExportHelper
{
    private static readonly char[] DangerousLeadingChars = ['=', '+', '-', '@', '\t', '\r'];

    public static string EscapeCell(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return "\"\"";
        }

        var sanitized = value;
        if (DangerousLeadingChars.Contains(sanitized[0]))
        {
            sanitized = "'" + sanitized;
        }

        sanitized = sanitized.Replace("\"", "\"\"");
        return $"\"{sanitized}\"";
    }

    public static byte[] BuildCsv<T>(IEnumerable<string> headers, IEnumerable<T> rows, Func<T, IEnumerable<string?>> rowSelector)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", headers.Select(EscapeCell)));

        foreach (var row in rows)
        {
            var cells = rowSelector(row).Select(EscapeCell);
            sb.AppendLine(string.Join(",", cells));
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }
}
