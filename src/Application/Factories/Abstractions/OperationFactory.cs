using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.Factories.Abstractions;

public abstract class OperationFactory
{
    public abstract Operation Create(Guid id,
        AccountNumber accountNumber, 
        CategoryName categoryName,
        OperationType operationType,
        OperationAmount operationAmount,
        Description description);
}