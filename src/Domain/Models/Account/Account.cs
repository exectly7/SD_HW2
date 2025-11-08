namespace Domain.Models.Account;

public sealed class Account(AccountNumber number, AccountName name, Balance balance)
{
    public AccountNumber Number { get; } = number;
    public AccountName Name { get; } = name;
    public Balance Balance { get; } = balance;
}