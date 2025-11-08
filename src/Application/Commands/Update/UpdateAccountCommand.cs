using Application.Commands.Abstractions;
using Application.Factories.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Account;

namespace Application.Commands.Update;

public sealed class UpdateAccountCommand(
    IAccountRepository accounts,
    AccountFactory factory,
    AccountNumber number,
    AccountName name,
    Balance balance)
    : ICommand<Account>
{
    public Result<Account> Execute()
    {
        var updated = factory.Create(number, name, balance);
        accounts.Save(updated);
        return Result<Account>.Ok(updated);
    }
}