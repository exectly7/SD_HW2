using Application.AbstractFactories.Abstractions;
using Application.Commands.Create;
using Application.Commands.Delete;
using Application.Commands.Update;
using Application.Factories.Abstractions;
using Domain.Abstractions;
using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.AbstractFactories;

public sealed class BasicOperationCommandFactory(OperationFactory factory, IOperationRepository repository)
    : OperationCommandFactory
{
    public override CreateOperationCommand Create(AccountNumber number, CategoryName name,
        Description description, OperationType type, OperationAmount amount)
        => new(factory, repository, number, amount, description, name, type);

    public override DeleteOperationCommand Delete(Guid id) => new(repository, id);

    public override UpdateOperationCommand Update(Guid id, OperationType type, AccountNumber number,
        CategoryName name, OperationAmount amount, Description description)
        => new(repository, factory, id, type, number, name, amount, description);
}
