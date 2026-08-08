using FilterSuricateCU.Models;

namespace FilterSuricateCU.Services.Interfaces;

public interface ICidrRepository
{
    IReadOnlyList<CidrRange> GetAll();
}
