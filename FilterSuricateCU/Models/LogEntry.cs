using System.Net;

namespace FilterSuricateCU.Models;

public sealed class LogEntry
{
    public string RawLine { get; }
    public DateTimeOffset Timestamp { get; }
    public string Level { get; }
    public string Source { get; }
    public string RuleId { get; }
    public string Message { get; }
    public string Classification { get; }
    public int Priority { get; }
    public string Protocol { get; }
    public IPEndPoint SourceEndpoint { get; }
    public IPEndPoint DestinationEndpoint { get; }

    public LogEntry(
        string rawLine,
        DateTimeOffset timestamp,
        string level,
        string source,
        string ruleId,
        string message,
        string classification,
        int priority,
        string protocol,
        IPEndPoint sourceEndpoint,
        IPEndPoint destinationEndpoint)
    {
        RawLine = rawLine ?? throw new ArgumentNullException(nameof(rawLine));
        Timestamp = timestamp;
        Level = level ?? throw new ArgumentNullException(nameof(level));
        Source = source ?? throw new ArgumentNullException(nameof(source));
        RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
        Message = message ?? throw new ArgumentNullException(nameof(message));
        Classification = classification ?? throw new ArgumentNullException(nameof(classification));
        Priority = priority;
        Protocol = protocol ?? throw new ArgumentNullException(nameof(protocol));
        SourceEndpoint = sourceEndpoint ?? throw new ArgumentNullException(nameof(sourceEndpoint));
        DestinationEndpoint = destinationEndpoint ?? throw new ArgumentNullException(nameof(destinationEndpoint));
    }
}
