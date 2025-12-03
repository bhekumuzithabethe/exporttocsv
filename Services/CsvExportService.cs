using System.Text;
using System.Reflection;

namespace MyNewCvScanner.FrontEnd.Services;

public class CsvExportService
{
    public byte[] ExportToCsv<T>(List<T> data)
    {
        var properties = typeof(T).GetProperties();
        var sb = new StringBuilder();

        // Headers (no escaping needed for property names)
        sb.AppendLine(string.Join(",", properties.Select(p => p.Name)));

        // Rows
        foreach (var item in data)
        {
            var row = properties.Select(p => EscapeCsvField(p.GetValue(item)?.ToString()));
            sb.AppendLine(string.Join(",", row));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private string EscapeCsvField(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        // If value contains comma, quote, or newline, wrap in quotes and escape existing quotes
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}