using Application.Commands.Create;
using Application.Commands.Delete;
using Application.Commands.Update;
using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.AbstractFactories.Abstractions;

public abstract class OperationCommandFactory
{
    public abstract CreateOperationCommand Create(AccountNumber number,
        CategoryName name,
        Description description,
        OperationType type,
        OperationAmount amount);
    public abstract DeleteOperationCommand Delete(Guid id);
    public abstract UpdateOperationCommand Update(Guid id,
        OperationType type,
        AccountNumber number,
        CategoryName name,
        OperationAmount amount,
        Description description);

}