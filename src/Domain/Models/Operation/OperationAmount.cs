namespace Domain.Models.Operation;

public sealed record OperationAmount
{
    public decimal Value { get; }

    public OperationAmount(string value)
    {
        if (!decimal.TryParse(value, out var result))
        {
            throw new ArgumentException($"{value} is not a valid amount");
        }
        if (result <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero");
        }
        Value = result;
    }
    
    public override string ToString() => $"{Value}";
}