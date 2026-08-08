using FilterSuricateCU.Models;

namespace FilterSuricateCU.Services.Interfaces;

public interface ILogLineParser
{
    LogEntry? Parse(string line);
}
