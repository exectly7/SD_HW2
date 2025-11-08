using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Account;

namespace Application.Commands.Delete;

public class DeleteAccountCommand(IAccountRepository repository, AccountNumber number) : ICommand<Account>
{
    public Result<Account> Execute()
    {
        var account = repository.Get(number);
        if (account is null)
        {
            return Result<Account>.Fail($"There is no account with number {number}");
        }
        repository.Delete(number);
        return Result<Account>.Ok(account);
    }
}