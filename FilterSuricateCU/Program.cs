using FilterSuricateCU.Services;
using FilterSuricateCU.Services.Interfaces;

namespace FilterSuricateCU;

class Program
{
    private const string LogFile = "./suricata.log";
    private const string CsvOutputFile = "./matches.csv";

    static void Main()
    {
        using IOutputWriter csvWriter = new CsvOutputWriter(CsvOutputFile);
        using IOutputWriter compositeWriter = new CompositeOutputWriter(
            new ConsoleOutputWriter(),
            csvWriter);

        ILogProcessor processor = BuildProcessor(compositeWriter);
        processor.Process(LogFile);
    }

    private static ILogProcessor BuildProcessor(IOutputWriter outputWriter)
    {
        ICidrRepository repository = new CidrRepository();
        ILogLineParser parser = new SuricataLogLineParser();
        ICidrMatcher matcher = new CidrMatcher(repository);

        return new LogProcessor(parser, matcher, outputWriter);
    }
}