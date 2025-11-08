using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Account;

namespace Application.Commands.GetAll;

public sealed class GetAllAccountsQuery(IAccountRepository repository) : IQuery<IReadOnlyList<Account>>
{
    public Result<IReadOnlyList<Account>> Execute()
    {
        var all = repository.GetAll();
        return all.Count == 0 ? Result<IReadOnlyList<Account>>.Fail("No accounts found.") : Result<IReadOnlyList<Account>>.Ok(all);
    }
}