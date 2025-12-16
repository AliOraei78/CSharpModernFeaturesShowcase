using System.Diagnostics;

public class BenchmarkService
{
    private const int Count = 1_000_000;

    public void RunPointStructComparisons()
    {
        Console.WriteLine("=== Noraml struct comparison ===");
        var stopwatch = Stopwatch.StartNew();
        var structList = new List<PointStruct>(Count);
        long memoryBefore = GC.GetTotalMemory(true);

        for (int i = 0; i < Count; i++)
            structList.Add(new PointStruct(i, i * 2));

        stopwatch.Stop();
        long memoryAfter = GC.GetTotalMemory(true);

        Console.WriteLine($"Creation Time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Memory usage: {memoryAfter - memoryBefore} bytes");
        Console.WriteLine("----------\n\n");

        var s1 = new PointStruct(12, 23);
        var s2 = new PointStruct(12, 23);
        Console.WriteLine($"s1 == s2 ? {s1.Equals(s2)}");

        Console.WriteLine("=== Record struct comparison ===");
        stopwatch = Stopwatch.StartNew();
        var recordStructList = new List<PointRecordStruct>(Count);
        memoryBefore = GC.GetTotalMemory(true);

        for (int i = 0; i < Count; i++)
            recordStructList.Add(new PointRecordStruct(i, i * 2));

        stopwatch.Stop();
        memoryAfter = GC.GetTotalMemory(true);

        Console.WriteLine($"Creation Time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Memory usage: {memoryAfter - memoryBefore} bytes");
        Console.WriteLine("----------\n\n");

        var rs1 = new PointRecordStruct(12, 23);
        var rs2 = new PointRecordStruct(12, 23);
        Console.WriteLine($"s1 == s2 ? {rs1.Equals(rs2)}");
    }

    public void RunMoneyStructComparisons()
    {
        Console.WriteLine("\n=== Money struct vs record struct comparison ===");
        var stopwatch = Stopwatch.StartNew();
        var moneyStructList = new List<MoneyStruct>(Count);
        long memoryBefore = GC.GetTotalMemory(true);

        for (int i = 0; i < Count; i++)
        {
            moneyStructList.Add(new MoneyStruct("USD", i * 1.5m));
        }

        stopwatch.Stop();
        long memoryAfter = GC.GetTotalMemory(true);

        Console.WriteLine("MoneyStruct:");
        Console.WriteLine($"Creation Time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Memory usage: {memoryAfter - memoryBefore} bytes");

        var ms1 = new MoneyStruct("USD", 100m);
        var ms2 = new MoneyStruct("USD", 100m);
        Console.WriteLine($"ms1 == ms2 ? {ms1.Equals(ms2)}");

        stopwatch = Stopwatch.StartNew();
        var moneyRecordStructList = new List<MoneyRecordStruct>(Count);
        memoryBefore = GC.GetTotalMemory(true);

        for (int i = 0; i < Count; i++)
        {
            moneyRecordStructList.Add(new MoneyRecordStruct("USD", i * 1.5m));
        }

        stopwatch.Stop();
        memoryAfter = GC.GetTotalMemory(true);

        Console.WriteLine("\nMoneyRecordStruct:");
        Console.WriteLine($"Creation Time: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Memory usage: {memoryAfter - memoryBefore} bytes");

        var mrs1 = new MoneyRecordStruct("USD", 100m);
        var mrs2 = new MoneyRecordStruct("USD", 100m);
        Console.WriteLine($"mrs1 == mrs2 ? {mrs1 == mrs2}");
    }
}