public class PersonClass
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    public PersonClass(string name, int age, int id)
    {
        Id = id;
        Name = name;
        Age = age;
    }
    public virtual void Introduce() => Console.WriteLine($"Name: {Name}, Age: {Age}, Id: {Id}");
}