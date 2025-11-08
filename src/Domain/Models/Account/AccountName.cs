namespace Domain.Models.Account;

public sealed record AccountName
{
    private string Value { get; }

    public AccountName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Account name cannot be empty");
        }
        Value = name;
    }
    
    public override string ToString() => $"{Value}";
}