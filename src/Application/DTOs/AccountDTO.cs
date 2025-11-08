namespace Application.DTOs;

public class AccountDto
{
    public string Number { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public decimal Balance { get; init; }

    public override string ToString()
    {
        return $"number: {Number} name: {Name} balance: {Balance}";
    }
}