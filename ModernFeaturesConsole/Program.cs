
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

public class Program
{
    private const int Count = 1_000_000;
    public static void Main(string[] args)
    {
        RecordDemoService recordDemoService = new RecordDemoService();
        recordDemoService.RunBasicRecordTests();

        BenchmarkService benchmarkService = new BenchmarkService();
        benchmarkService.RunPointStructComparisons();
        benchmarkService.RunMoneyStructComparisons();

        Console.ReadKey();
    }
}