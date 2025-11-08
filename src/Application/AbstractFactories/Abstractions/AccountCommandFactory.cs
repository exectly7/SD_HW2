using Application.Commands.Create;
using Application.Commands.Delete;
using Application.Commands.Update;
using Domain.Models.Account;

namespace Application.AbstractFactories.Abstractions;

public abstract class AccountCommandFactory
{
    public abstract CreateAccountCommand Create(AccountName name);
    public abstract DeleteAccountCommand Delete(AccountNumber number);
    public abstract UpdateAccountCommand Update(AccountNumber number, AccountName name, Balance balance);
}