public record struct PointRecordStruct(int X, int Y)
{
    public void Introduce() => Console.WriteLine($"X: {X}, Y: {Y}");
}
