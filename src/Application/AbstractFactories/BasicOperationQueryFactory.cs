using Application.AbstractFactories.Abstractions;
using Application.Commands.Get;
using Application.Commands.GetAll;
using Domain.Abstractions;

namespace Application.AbstractFactories;

public sealed class BasicOperationQueryFactory(IOperationRepository repository) : OperationQueryFactory
{
    public override GetOperationQuery Get(Guid id) => new(repository, id);

    public override GetAllOperationsQuery GetAll() => new(repository);
}