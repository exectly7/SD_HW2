using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Operation;

namespace Application.Commands.GetAll;

public sealed class GetAllOperationsQuery(IOperationRepository repository) : IQuery<IReadOnlyList<Operation>>
{
    public Result<IReadOnlyList<Operation>> Execute()
    {
        var all = repository.GetAll();
        return all.Count == 0 ? Result<IReadOnlyList<Operation>>.Fail("No operations found.") : Result<IReadOnlyList<Operation>>.Ok(all);
    }
}