using FilterSuricateCU.Models;

namespace FilterSuricateCU.Services.Interfaces;

public interface IOutputWriter : IDisposable
{
    void WriteMatch(LogEntry entry, CidrRange matchedCidr);
}
