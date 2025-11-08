using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Account;

namespace Application.Commands.Get;

public class GetAccountQuery(IAccountRepository repository, AccountNumber number) : IQuery<Account>
{
    public Result<Account> Execute()
    {
        var account = repository.Get(number);
        return account is null
            ? Result<Account>.Fail($"There is no account with number {number}")
            : Result<Account>.Ok(account);
    }
}