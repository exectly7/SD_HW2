using Application.Commands.Abstractions;
using Application.Factories.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.Commands.Update;

public sealed class UpdateOperationCommand(
    IOperationRepository operations,
    OperationFactory factory,
    Guid id,
    OperationType type,
    AccountNumber number,
    CategoryName name,
    OperationAmount amount,
    Description description)
    : ICommand<Operation>
{
    public Result<Operation> Execute()
    {
        var updated = factory.Create(id, number, name,type, amount, description);
        operations.Save(updated);
        return Result<Operation>.Ok(updated);
    }
}