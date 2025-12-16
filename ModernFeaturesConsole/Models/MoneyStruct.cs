public struct MoneyStruct
{
    public string Currency { get; set; }
    public decimal Amount { get; set; }

    public MoneyStruct(string currency, decimal amount)
    {
        Currency = currency;
        Amount = amount;
    }

    public void Introduce() => Console.WriteLine($"Currency: {Currency}, Amount: {Amount}");
}
