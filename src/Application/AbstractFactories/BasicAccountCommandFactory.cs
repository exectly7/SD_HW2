using Application.AbstractFactories.Abstractions;
using Application.Commands.Create;
using Application.Commands.Delete;
using Application.Commands.Update;
using Application.Factories.Abstractions;
using Domain.Abstractions;
using Domain.Models.Account;
using Infrastructure.NumberGenerators;

namespace Application.AbstractFactories;

public class BasicAccountCommandFactory(
    AccountFactory factory,
    IAccountRepository repository,
    IAccountNumberGenerator generator)
    : AccountCommandFactory
{
    public override CreateAccountCommand Create(AccountName name) => new(factory, repository, name, generator);

    public override DeleteAccountCommand Delete(AccountNumber number) => new(repository, number);

    public override UpdateAccountCommand Update(AccountNumber number, AccountName name, Balance balance) => new(repository, factory, number, name, balance);
}