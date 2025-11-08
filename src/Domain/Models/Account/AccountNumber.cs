namespace Domain.Models.Account;

public sealed record AccountNumber
{
    private string Value { get; }

    public AccountNumber(string value)
    {
        Value = value;
    }
    
    public override string ToString() => $"{Value}";
}