using BenchmarkDotNet.Running;

public class Program
{
    public static void Main(string[] args)
    {
       // var summary = BenchmarkRunner.Run<RecordVsClassBenchmark>();
       var summary = BenchmarkRunner.Run<RecordStructVsStructBenchmark>();
    }
}