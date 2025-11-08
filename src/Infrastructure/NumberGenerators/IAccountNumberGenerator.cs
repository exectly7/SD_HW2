using Domain.Models.Account;

namespace Infrastructure.NumberGenerators;

public interface IAccountNumberGenerator
{
    public AccountNumber Generate();
}