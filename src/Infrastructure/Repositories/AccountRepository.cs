using Domain.Abstractions;
using Domain.Models.Account;

namespace Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly List<Account> _accounts = [];
    public void Save(Account account)
    {
        _accounts.Add(account);
    }

    public Account? Get(AccountNumber number)
    {
        return _accounts.FirstOrDefault(account => account.Number == number);
    }

    public IReadOnlyList<Account> GetAll()
    {
        return _accounts;
    }

    public void Delete(AccountNumber number)
    {
        foreach (var account in _accounts.Where(account => account.Number == number).ToList())
        {
            _accounts.Remove(account);
        }
    }
}