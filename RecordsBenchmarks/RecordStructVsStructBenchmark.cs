using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class RecordStructVsStructBenchmark
{
    public const int BenchmarkSize = 1_000_000;

    [Benchmark]
    public void Create_Structs()
    {
        for (int i = 0; i < BenchmarkSize; i++)
        {
            var pr = new PointStruct(i *2 , i * 20);
            _ = pr.GetHashCode();
        }
    }

    [Benchmark]
    public void Create_RecordStructs()
    {
        for (int i = 0; i < BenchmarkSize; i++)
        {
            var pr = new PointRecordStruct(i * 2, i * 20);
            _ = pr.GetHashCode();
        }
    }

    [Benchmark]
    public void Equality_Structs()
    {
        var p1 = new PointStruct(3, 30);
        var p2 = new PointStruct(3, 30);
        for (int i = 0; i < BenchmarkSize; i++)
            _ = p1.Equals(p2);
    }

    [Benchmark]
    public void Equality_RecordStructs()
    {
        var p1 = new PointRecordStruct(3, 30);
        var p2 = new PointRecordStruct(3, 30);
        for (int i = 0; i < BenchmarkSize; i++)
            _ = p1 == p2;
    }
}