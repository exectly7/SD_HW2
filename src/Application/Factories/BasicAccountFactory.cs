using Application.Factories.Abstractions;
using Domain.Models.Account;

namespace Application.Factories;

public class BasicAccountFactory : AccountFactory
{
    public override Account Create(AccountNumber number, AccountName name, Balance balance) => new(number, name, balance);
}