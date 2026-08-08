using System.Net;
using FilterSuricateCU.Models;

namespace FilterSuricateCU.Services.Interfaces;

public interface ICidrMatcher
{
    CidrRange? FindMatch(IPAddress ip);
}
