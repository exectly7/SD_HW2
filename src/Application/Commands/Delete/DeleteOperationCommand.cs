using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Operation;

namespace Application.Commands.Delete;

public class DeleteOperationCommand(IOperationRepository repository, Guid id) : ICommand<Operation>
{
    public Result<Operation> Execute()
    {
        var op = repository.Get(id);
        if (op is null)
        {
            return Result<Operation>.Fail($"There is no operation with id {id}");
        }
        repository.Delete(id);
        return Result<Operation>.Ok(op);
    }
}