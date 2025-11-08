using System.Text;
using Domain.Models.Account;

namespace Infrastructure.NumberGenerators;

public class AccountNumberGenerator : IAccountNumberGenerator
{
    private const int NumberLength = 16;
    public AccountNumber Generate()
    {
        var r = new Random();
        var result = new StringBuilder();
        for (var i = 0; i < NumberLength; ++i)
        {
            result.Append(r.Next(9));
        }
        return new AccountNumber(result.ToString());
    }
}