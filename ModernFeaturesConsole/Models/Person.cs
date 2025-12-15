public record Person(string Name, int Age, int Id)
{
    public int Id { get; init; } = Id;
    
    public virtual void Introduce() => Console.WriteLine($"Name: {Name}, Age: {Age}, Id: {Id}");
}