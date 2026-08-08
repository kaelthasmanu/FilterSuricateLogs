using System.Net;
using FilterSuricateCU.Models;
using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU.Services;

public sealed class CidrMatcher : ICidrMatcher
{
    private readonly IReadOnlyList<CidrRange> _ranges;

    public CidrMatcher(ICidrRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _ranges = repository.GetAll();
    }

    public CidrRange? FindMatch(IPAddress ip)
    {
        ArgumentNullException.ThrowIfNull(ip);

        foreach (CidrRange range in _ranges)
        {
            if (range.Contains(ip))
            {
                return range;
            }
        }

        return null;
    }
}
