using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU.Services;

public sealed class LogProcessor : ILogProcessor
{
    private readonly ILogLineParser _parser;
    private readonly ICidrMatcher _matcher;
    private readonly IOutputWriter _outputWriter;

    public LogProcessor(
        ILogLineParser parser,
        ICidrMatcher matcher,
        IOutputWriter outputWriter)
    {
        _parser = parser ?? throw new ArgumentNullException(nameof(parser));
        _matcher = matcher ?? throw new ArgumentNullException(nameof(matcher));
        _outputWriter = outputWriter ?? throw new ArgumentNullException(nameof(outputWriter));
    }

    public void Process(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine(Directory.GetCurrentDirectory());
            return;
        }

        foreach (string line in File.ReadLines(filePath))
        {
            ProcessLine(line);
        }
    }

    private void ProcessLine(string line)
    {
        var entry = _parser.Parse(line);

        if (entry is null)
        {
            return;
        }

        var matchedCidr = _matcher.FindMatch(entry.SourceEndpoint.Address);

        if (matchedCidr is not null)
        {
            _outputWriter.WriteMatch(entry, matchedCidr);
        }
    }
}
