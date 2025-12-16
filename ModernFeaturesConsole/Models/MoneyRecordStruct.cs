public record struct MoneyRecordStruct(string Currency, decimal Amount)
{
    public void Introduce() => Console.WriteLine($"Currency: {Currency}, Amount: {Amount}");
}
