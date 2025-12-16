
using System.Diagnostics;
public struct PointStruct
{
    public int X { get; set; }
    public int Y { get; set; }

    public PointStruct(int x, int y)
    {
        X = x; 
        Y = y; 
    }

    public void Introduce() => Console.WriteLine($"X: {X}, Y: {Y}");
}

public record struct PointRecordStruct(int  X, int Y)
{
    public void Introduce() => Console.WriteLine($"X: {X}, Y: {Y}");
}

public struct MoneyStruct
{
    public string Currency { get; set; }
    public decimal Amount { get; set; }

    public MoneyStruct(string currency, decimal amount)
    {
        Currency = currency;
        Amount = amount;
    }

    public void Introduce() => Console.WriteLine($"Currency: {Currency}, Amount: {Amount}");
}

public record struct MoneyRecordStruct(string Currency, decimal Amount)
{
    public void Introduce() => Console.WriteLine($"Currency: {Currency}, Amount: {Amount}");
}


public class Program
{
    private const int Count = 1_000_000;
    public static void Main(string[] args)
    {
        var person = new Person("Alex", 30, 1);
        var book = new Book("C#", "Johanson", 1987, true);
        var point = new Point(12, 233);

        Console.WriteLine("Record");
        Console.WriteLine(person);
        Console.WriteLine(book);
        Console.WriteLine(point);
        Console.WriteLine("----------\n\n");

        var person2 = person with { Name = "Emma" };
        var book2 = book with { Title = "C++", IsAvailable = false };
        var point2 = point with { Distance = 32 };

        Console.WriteLine("With-expression");
        Console.WriteLine(person2);
        Console.WriteLine(book2);
        Console.WriteLine(point2);
        Console.WriteLine();
        Console.WriteLine("----------\n\n");

        Console.WriteLine("Equality");
        Console.WriteLine($"person == person2 ? {person == person2}");
        Console.WriteLine($"person == person ? {person == person}");
        Console.WriteLine("----------\n\n");

        Console.WriteLine("New record: EmployeeRecord");
        var emp = new EmployeeRecord("Joel", 34, 222, 1000m, "ShopKeeper");
        emp.Introduce();
        var emp2 = emp with { Salary = 201111m };
        emp2.Introduce();
        Console.WriteLine("----------\n\n");

        Console.WriteLine("New records using With methods");
        var person3 = person.WithUpdatedAge(33);
        var book3 = book.WithNewAvailability(false);
        var point3 = point.Move(430,44);

        person.Introduce();
        person3.Introduce();
        Console.WriteLine("----------");
        book.Introduce();
        book3.Introduce();
        Console.WriteLine("----------");
        point.Introduce();
        point3.Introduce();
        Console.WriteLine("----------\n\n");

        Console.WriteLine("Equality test on inherited record");
        var emp4 = new EmployeeRecord("Jack", 30, 1, 100000m, "Developer");
        var emp5 = emp4 with { Salary = 120000m };
        var emp6 = new EmployeeRecord("Jack", 30, 1, 100000m, "Developer");

        Console.WriteLine($"emp1 == emp2 ? {emp4 == emp5}");
        Console.WriteLine($"emp1 == emp3 ? {emp4 == emp6}");
        Console.WriteLine($"emp1.Equals(emp3) ? {emp4.Equals(emp6)}");
        Console.WriteLine("----------\n\n");

        Console.WriteLine("Noraml struct comparison");
        var stopwatch = Stopwatch.StartNew();
        var structList = new List<PointStruct>(Count);
        long memoryBefore = GC.GetTotalMemory(true);

        for (int i = 0; i < Count; i++)
            structList.Add(new PointStruct(i, i * 2));

        stopwatch.Stop();
        long memoryAfter = GC.GetTotalMemory(true);

        Console.WriteLine($"CreationTime: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Memory usage: {memoryAfter - memoryBefore} bytes");
        Console.WriteLine("----------\n\n");

        var s1 = new PointStruct(12, 23);
        var s2 = new PointStruct(12, 23);
        Console.WriteLine($"s1 == s2 ? {s1.Equals(s2)}");

        Console.WriteLine("Record struct comparison");
        stopwatch = Stopwatch.StartNew();
        var recordStructList = new List<PointRecordStruct>(Count);
        memoryBefore = GC.GetTotalMemory(true);

        for(int i = 0; i < Count; i++)
            recordStructList.Add(new PointRecordStruct(i, i * 2));

        stopwatch.Stop();
        memoryAfter = GC.GetTotalMemory(true);

        Console.WriteLine($"CreationTime: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Memory usage: {memoryAfter - memoryBefore} bytes");
        Console.WriteLine("----------\n\n");

        var rs1 = new PointRecordStruct(12, 23);
        var rs2 = new PointRecordStruct(12, 23);
        Console.WriteLine($"s1 == s2 ? {rs1.Equals(rs2)}");

        Console.ReadKey();
    }
}