using Application.Commands.Get;
using Application.Commands.GetAll;

namespace Application.AbstractFactories.Abstractions;

public abstract class OperationQueryFactory
{
    public abstract GetOperationQuery Get(Guid id);
    public abstract GetAllOperationsQuery GetAll();
}