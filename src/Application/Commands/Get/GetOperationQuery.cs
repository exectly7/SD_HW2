using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Operation;

namespace Application.Commands.Get;

public class GetOperationQuery(IOperationRepository repository, Guid id) : IQuery<Operation>
{
    public Result<Operation> Execute()
    {
        var operation = repository.Get(id);
        return operation is null
            ? Result<Operation>.Fail($"There is no operation with id {id}")
            : Result<Operation>.Ok(operation);
    }
}