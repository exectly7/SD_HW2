using Application.Commands.Get;
using Application.Commands.GetAll;
using Domain.Models.Account;

namespace Application.AbstractFactories.Abstractions;

public abstract class AccountQueryFactory
{ 
    public abstract GetAccountQuery Get(AccountNumber number);
    public abstract GetAllAccountsQuery GetAll();
}