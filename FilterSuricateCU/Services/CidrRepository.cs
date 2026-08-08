using System.Net;
using FilterSuricateCU.Models;
using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU.Services;

public sealed class CidrRepository : ICidrRepository
{
    private static readonly string[] CidrStrings =
    {
        "152.206.0.0/15",
        "169.158.0.0/16",
        "181.225.224.0/19",
        "190.6.64.0/20",
        "190.6.80.0/20",
        "190.15.144.0/20",
        "190.92.112.0/20",
        "190.107.0.0/20",
        "196.1.112.0/24",
        "196.1.135.0/24",
        "196.3.152.0/24",
        "200.0.16.0/24",
        "200.0.24.0/22",
        "200.5.12.0/22",
        "200.13.144.0/21",
        "200.14.48.0/21",
        "200.55.128.0/19",
        "200.55.160.0/20",
        "200.55.176.0/20",
        "201.220.192.0/20",
        "201.220.208.0/20"
    };

    private readonly Lazy<IReadOnlyList<CidrRange>> _cidrs;

    public CidrRepository()
    {
        _cidrs = new Lazy<IReadOnlyList<CidrRange>>(LoadCidrs);
    }

    public IReadOnlyList<CidrRange> GetAll() => _cidrs.Value;

    private static IReadOnlyList<CidrRange> LoadCidrs()
    {
        var ranges = new List<CidrRange>(CidrStrings.Length);

        foreach (string cidr in CidrStrings)
        {
            string[] parts = cidr.Split('/');

            if (parts.Length != 2)
            {
                throw new FormatException($"Invalid CIDR format: {cidr}");
            }

            if (!IPAddress.TryParse(parts[0], out IPAddress? network))
            {
                throw new FormatException($"Invalid network address: {parts[0]}");
            }

            if (!int.TryParse(parts[1], out int prefixLength))
            {
                throw new FormatException($"Invalid prefix length: {parts[1]}");
            }

            ranges.Add(new CidrRange(network, prefixLength));
        }

        return ranges.AsReadOnly();
    }
}
