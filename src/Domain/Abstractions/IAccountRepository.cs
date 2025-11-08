using Domain.Models.Account;

namespace Domain.Abstractions;

public interface IAccountRepository
{
    public void Save(Account account);
    public Account? Get(AccountNumber number);
    public IReadOnlyList<Account> GetAll();
    public void Delete(AccountNumber number);
}