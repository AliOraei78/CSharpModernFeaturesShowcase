public record Book(string Title, string Author, int Year, bool IsAvailable)
{
    public bool IsAvailable { get; init; } = IsAvailable;
    public virtual void Introduce() => Console.WriteLine($"Title: {Title}, Author: {Author}, Year: {Year}, Available: {IsAvailable}");

    public Book WithNewAvailability(bool available) => this with { IsAvailable = available };

}