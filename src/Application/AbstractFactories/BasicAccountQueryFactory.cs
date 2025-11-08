using Application.AbstractFactories.Abstractions;
using Application.Commands.Get;
using Application.Commands.GetAll;
using Domain.Abstractions;
using Domain.Models.Account;

namespace Application.AbstractFactories;

public sealed class BasicAccountQueryFactory(IAccountRepository repository) : AccountQueryFactory
{
    public override GetAccountQuery Get(AccountNumber number) => new(repository, number);

    public override GetAllAccountsQuery GetAll() => new(repository);
}