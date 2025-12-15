using System.Linq.Expressions;

public class Program
{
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

        Console.WriteLine("with-expression");
        Console.WriteLine(person2);
        Console.WriteLine(book2);
        Console.WriteLine(point2);
        Console.WriteLine();
        Console.WriteLine("----------\n\n");

        Console.WriteLine("Equality");
        Console.WriteLine($"person == person2 ? {person == person2}");
        Console.WriteLine($"person == person ? {person == person}");

        Console.ReadKey();
    }
}