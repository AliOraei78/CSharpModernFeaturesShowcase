public class RecordDemoService
{
    public void RunBasicRecordTests()
    {
        Console.WriteLine("=== Record ToString ===");
        var person = new Person("Alex", 30, 1);
        var book = new Book("C#", "Johanson", 1987, true);
        var point = new Point(12, 233);

        Console.WriteLine("Record");
        Console.WriteLine(person);
        Console.WriteLine(book);
        Console.WriteLine(point);
        Console.WriteLine("----------\n\n");


        Console.WriteLine("=== With-expression ===");
        var person2 = person with { Name = "Emma" };
        var book2 = book with { Title = "C++", IsAvailable = false };
        var point2 = point with { Distance = 32 };

        Console.WriteLine(person2);
        Console.WriteLine(book2);
        Console.WriteLine(point2);
        Console.WriteLine();
        Console.WriteLine("----------\n\n");

        Console.WriteLine("=== Equality ===");
        Console.WriteLine($"person == person2 ? {person == person2}");
        Console.WriteLine($"person == person ? {person == person}");
        Console.WriteLine("----------\n\n");

        Console.WriteLine("=== EmployeeRecord Test ===");
        var emp = new EmployeeRecord("Joel", 34, 222, 1000m, "ShopKeeper");
        emp.Introduce();
        var emp2 = emp with { Salary = 201111m };
        emp2.Introduce();
        Console.WriteLine("----------\n\n");

        Console.WriteLine("=== Custom With Methods ===");
        var person3 = person.WithUpdatedAge(33);
        var book3 = book.WithNewAvailability(false);
        var point3 = point.Move(430, 44);

        person.Introduce();
        person3.Introduce();
        Console.WriteLine("----------");
        book.Introduce();
        book3.Introduce();
        Console.WriteLine("----------");
        point.Introduce();
        point3.Introduce();
        Console.WriteLine("----------\n\n");

        Console.WriteLine("=== Equality test on inherited record ===");
        var emp4 = new EmployeeRecord("Jack", 30, 1, 100000m, "Developer");
        var emp5 = emp4 with { Salary = 120000m };
        var emp6 = new EmployeeRecord("Jack", 30, 1, 100000m, "Developer");

        Console.WriteLine($"emp1 == emp2 ? {emp4 == emp5}");
        Console.WriteLine($"emp1 == emp3 ? {emp4 == emp6}");
        Console.WriteLine($"emp1.Equals(emp3) ? {emp4.Equals(emp6)}");
        Console.WriteLine("----------\n\n");

    }
}