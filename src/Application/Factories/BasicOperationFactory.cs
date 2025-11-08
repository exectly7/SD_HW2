using Application.Factories.Abstractions;
using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.Factories;

public class BasicOperationFactory : OperationFactory
{
    public override Operation Create(Guid id, AccountNumber number, CategoryName name,
        OperationType type, OperationAmount amount, Description description)
        => new(id, type, number, amount, DateTime.Now, description, name);
}