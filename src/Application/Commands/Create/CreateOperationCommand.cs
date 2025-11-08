using Application.Commands.Abstractions;
using Application.Factories.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.Commands.Create;

public class CreateOperationCommand(
    OperationFactory factory,
    IOperationRepository repository,
    AccountNumber number,
    OperationAmount amount,
    Description description,
    CategoryName name,
    OperationType type)
    : ICommand<Guid>
{
    public Result<Guid> Execute()
    {
        try
        {
            var id = Guid.NewGuid();
            var operation = factory.Create(id, number, name, type,  amount, description);
            repository.Save(operation);
            return Result<Guid>.Ok(operation.Id);
        }
        catch (ArgumentException e)
        {
            return Result<Guid>.Fail(e.Message);
        }
    }
}