using System.Globalization;
using FilterSuricateCU.Models;
using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU.Services;

public sealed class CsvOutputWriter : IOutputWriter, IDisposable
{
    private readonly StreamWriter _writer;
    private bool _headerWritten;

    public CsvOutputWriter(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _writer = new StreamWriter(filePath, append: false);
    }

    public void WriteMatch(LogEntry entry, CidrRange matchedCidr)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(matchedCidr);

        if (!_headerWritten)
        {
            WriteHeader();
            _headerWritten = true;
        }

        _writer.WriteLine(
            $"{Escape(entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture))}," +
            $"{Escape(entry.Level)},{Escape(entry.Source)},{Escape(entry.RuleId)},{Escape(entry.Message)}," +
            $"{Escape(entry.Classification)},{entry.Priority},{Escape(entry.Protocol)}," +
            $"{entry.SourceEndpoint.Address},{entry.SourceEndpoint.Port}," +
            $"{entry.DestinationEndpoint.Address},{entry.DestinationEndpoint.Port}," +
            $"{Escape(matchedCidr.ToString())}");

        _writer.Flush();
    }

    public void Dispose()
    {
        _writer.Dispose();
    }

    private void WriteHeader()
    {
        _writer.WriteLine(
            "Timestamp,Level,Source,RuleId,Message,Classification,Priority,Protocol," +
            "SourceIp,SourcePort,DestinationIp,DestinationPort,MatchedCidr");
    }

    private static string Escape(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (value.Contains('"'))
        {
            value = value.Replace("\"", "\"\"");
        }

        if (value.Contains(',') || value.Contains('\n') || value.Contains('\r') || value.Contains('"'))
        {
            value = $"\"{value}\"";
        }

        return value;
    }
}
