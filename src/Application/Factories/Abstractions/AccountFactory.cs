using Domain.Models.Account;

namespace Application.Factories.Abstractions;

public abstract class AccountFactory
{
    public abstract Account Create(AccountNumber number, AccountName name, Balance balance);
}