using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class RecordVsClassBenchmark
{
    public const int BenchmarkSize = 1_000_000;

    [Benchmark]
    public void Create_Classes()
    {
        for (int i = 0; i < BenchmarkSize; i++)
        {
            var pr = new PersonClass($"User{i}", 30, i);
            _ = pr.GetHashCode();
    }
}

    [Benchmark]
    public void Create_Records()
    {
        for (int i = 0; i < BenchmarkSize; i++)
        {
            var pr  = new Person($"User{i}", 30, i);
            _ = pr.GetHashCode();
        }
    }

    [Benchmark]
    public void Equality_Classes()
    { 
        var p1 = new PersonClass("Alex", 30, 2);
        var p2 = new PersonClass("Alex", 30, 2);
        for(int i = 0;i < BenchmarkSize;i++)
            _ = p1.Equals(p2);
    }

    [Benchmark]
    public void Equality_Records()
    { 
        var p1 = new Person("Alex", 30, 3);
        var p2 = new Person("Alex", 30, 3);
        for (int i = 0; i < BenchmarkSize; i++)
            _ = p1 == p2;
    }
}