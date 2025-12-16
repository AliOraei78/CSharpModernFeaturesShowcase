public record Person(string Name, int Age, int Id)
{    
    public virtual void Introduce() => Console.WriteLine($"Name: {Name}, Age: {Age}, Id: {Id}");

    public Person WithUpdatedAge(int newAge) => this with { Age = newAge };
}