namespace Domain.Models.Account;

public sealed record Balance
{
    public decimal Value { get; }

    public Balance(string value)
    {
        if (!decimal.TryParse(value, out var result))
        {
            throw new ArgumentException($"{value} is not a valid balance");
        }
        if (result < 0)
        {
            throw new ArgumentException("Balance can not be less than zero");
        }
        Value = result;
    }
    
    public override string ToString() => $"{Value}";
    
}