using System.Net;
using System.Net.Sockets;

namespace FilterSuricateCU.Models;

public sealed class CidrRange
{
    public IPAddress Network { get; }
    public int PrefixLength { get; }

    private readonly uint _networkValue;
    private readonly uint _mask;

    public CidrRange(IPAddress network, int prefixLength)
    {
        ArgumentNullException.ThrowIfNull(network);

        if (network.AddressFamily != AddressFamily.InterNetwork)
        {
            throw new ArgumentException("Only IPv4 networks are supported.", nameof(network));
        }

        if (prefixLength is < 0 or > 32)
        {
            throw new ArgumentOutOfRangeException(nameof(prefixLength), "Prefix length must be between 0 and 32.");
        }

        Network = network;
        PrefixLength = prefixLength;

        byte[] networkBytes = network.GetAddressBytes();
        _networkValue = ToUInt32(networkBytes);
        _mask = prefixLength == 0 ? 0 : uint.MaxValue << (32 - prefixLength);
    }

    public bool Contains(IPAddress ip)
    {
        ArgumentNullException.ThrowIfNull(ip);

        if (ip.AddressFamily != AddressFamily.InterNetwork)
        {
            return false;
        }

        uint ipValue = ToUInt32(ip.GetAddressBytes());
        return (ipValue & _mask) == (_networkValue & _mask);
    }

    public override string ToString() => $"{Network}/{PrefixLength}";

    private static uint ToUInt32(byte[] bytes)
    {
        return ((uint)bytes[0] << 24) |
               ((uint)bytes[1] << 16) |
               ((uint)bytes[2] << 8) |
               bytes[3];
    }
}
