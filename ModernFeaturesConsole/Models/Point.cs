public record Point(int X, int Y)
{
    public double Distance { get; init; }
    public virtual void Introduce() => Console.WriteLine($"X: {X}, Y: {Y}, Distance: {Distance}");

    public Point Move(int x, int y) => this with { X = X, Y = y };

}