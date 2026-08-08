using FilterSuricateCU.Models;
using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU.Services;

public sealed class CompositeOutputWriter : IOutputWriter, IDisposable
{
    private readonly IReadOnlyList<IOutputWriter> _writers;

    public CompositeOutputWriter(params IOutputWriter[] writers)
    {
        ArgumentNullException.ThrowIfNull(writers);
        _writers = writers;
    }

    public void WriteMatch(LogEntry entry, CidrRange matchedCidr)
    {
        foreach (IOutputWriter writer in _writers)
        {
            writer.WriteMatch(entry, matchedCidr);
        }
    }

    public void Dispose()
    {
        foreach (IOutputWriter writer in _writers)
        {
            if (writer is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}
