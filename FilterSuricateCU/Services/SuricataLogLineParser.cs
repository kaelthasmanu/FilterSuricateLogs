using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using FilterSuricateCU.Models;
using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU.Services;

public sealed partial class SuricataLogLineParser : ILogLineParser
{
    private const string ArrowSeparator = " -> ";

    [GeneratedRegex(@"^(?:\[(?<drop>Drop)\]\s+)?\[(?<ruleId>\d+:\d+:\d+)\]\s+(?<message>.+?)\s+\[Classification:\s*(?<classification>[^\]]+)\]\s+\[Priority:\s*(?<priority>\d+)\]\s+\{(?<protocol>[^}]+)\}\s+(?<srcEndpoint>.+?)\s+->\s+(?<dstEndpoint>.+)$", RegexOptions.Compiled)]
    private static partial Regex LogDetailsRegex();

    public LogEntry? Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        string[] parts = line.Split('\t', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 4)
        {
            return null;
        }

        if (!DateTimeOffset.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset timestamp))
        {
            return null;
        }

        string level = parts[1].Trim();
        string source = parts[2].Trim();
        string details = parts[3].Trim();

        Match match = LogDetailsRegex().Match(details);

        if (!match.Success)
        {
            return null;
        }

        string ruleId = match.Groups["ruleId"].Value;
        string message = match.Groups["message"].Value.Trim();
        string classification = match.Groups["classification"].Value.Trim();
        int priority = int.Parse(match.Groups["priority"].Value, CultureInfo.InvariantCulture);
        string protocol = match.Groups["protocol"].Value.Trim();

        IPEndPoint? sourceEndpoint = ParseEndpoint(match.Groups["srcEndpoint"].Value.Trim());
        IPEndPoint? destinationEndpoint = ParseEndpoint(match.Groups["dstEndpoint"].Value.Trim());

        if (sourceEndpoint is null || destinationEndpoint is null)
        {
            return null;
        }

        if (sourceEndpoint.Address.AddressFamily != AddressFamily.InterNetwork)
        {
            return null;
        }

        return new LogEntry(
            line,
            timestamp,
            level,
            source,
            ruleId,
            message,
            classification,
            priority,
            protocol,
            sourceEndpoint,
            destinationEndpoint);
    }

    private static IPEndPoint? ParseEndpoint(string endpoint)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return null;
        }

        int colonPosition = endpoint.LastIndexOf(':');

        if (colonPosition == -1)
        {
            return null;
        }

        string ipPart = endpoint.Substring(0, colonPosition);
        string portPart = endpoint.Substring(colonPosition + 1);

        if (!IPAddress.TryParse(ipPart, out IPAddress? address))
        {
            return null;
        }

        if (!int.TryParse(portPart, CultureInfo.InvariantCulture, out int port))
        {
            return null;
        }

        return new IPEndPoint(address, port);
    }
}
