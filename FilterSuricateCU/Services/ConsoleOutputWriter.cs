using System.Net;
using FilterSuricateCU.Models;
using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU.Services;

public sealed class ConsoleOutputWriter : IOutputWriter
{
    public void WriteMatch(LogEntry entry, CidrRange matchedCidr)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(matchedCidr);

        Console.WriteLine();
        Console.WriteLine(new string('=', 80));
        Console.WriteLine("  🚨 MATCH DETECTADO");
        Console.WriteLine(new string('=', 80));
        Console.WriteLine($"  Fecha/Hora:     {entry.Timestamp:yyyy-MM-dd HH:mm:ss zzz}");
        Console.WriteLine($"  Nivel:          {entry.Level}");
        Console.WriteLine($"  Origen:         {entry.Source}");
        Console.WriteLine($"  Regla:          {entry.RuleId}");
        Console.WriteLine($"  Mensaje:        {entry.Message}");
        Console.WriteLine($"  Clasificación:  {entry.Classification}");
        Console.WriteLine($"  Prioridad:      {entry.Priority}");
        Console.WriteLine($"  Protocolo:      {entry.Protocol}");
        Console.WriteLine(new string('-', 80));
        Console.WriteLine("  Endpoints:");
        Console.WriteLine($"    Origen:       {FormatEndpoint(entry.SourceEndpoint)}");
        Console.WriteLine($"    Destino:      {FormatEndpoint(entry.DestinationEndpoint)}");
        Console.WriteLine(new string('-', 80));
        Console.WriteLine("  Resultado del filtro:");
        Console.WriteLine($"    IP origen:    {entry.SourceEndpoint.Address}");
        Console.WriteLine($"    CIDR match:   {matchedCidr}");
        Console.WriteLine(new string('=', 80));
    }

    private static string FormatEndpoint(IPEndPoint endpoint)
    {
        return $"{endpoint.Address}:{endpoint.Port}";
    }

    public void Dispose()
    {
        // Console no requiere liberación de recursos.
    }
}
