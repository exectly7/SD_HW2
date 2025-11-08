using Application.Commands.Abstractions;
using Application.Factories.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Account;
using Infrastructure.NumberGenerators;

namespace Application.Commands.Create;

public class CreateAccountCommand(
    AccountFactory factory,
    IAccountRepository repository,
    AccountName name,
    IAccountNumberGenerator generator)
    : ICommand<AccountNumber>
{
    public Result<AccountNumber> Execute()
    {
        try
        {
            var number = generator.Generate();
            while (repository.Get(number) != null)
            {
                number = generator.Generate();
            }
            var account = factory.Create(number, name, new Balance("0"));
            repository.Save(account);
            return Result<AccountNumber>.Ok(account.Number);
        }
        catch (ArgumentException e)
        {
            return Result<AccountNumber>.Fail(e.Message);
        }
    }
}