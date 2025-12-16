public record EmployeeRecord(string Name, int Age, int Id, decimal Salary, string Role)
    : Person(Name, Age, Id)
{

    public virtual void Introduce()
    {
        base.Introduce();
        Console.WriteLine($"Salary: {Salary:C}, Role: {Role}");
    }
}