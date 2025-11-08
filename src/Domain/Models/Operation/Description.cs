namespace Domain.Models.Operation;

public sealed record Description
{
    private string Value { get; }

    public Description(string? value)
    {
        Value = value ?? string.Empty;
    }
    public override string ToString() => $"{Value}";
}