using Domain.Models.Operation;

namespace Domain.Abstractions;

public interface IOperationRepository
{
    public void Save(Operation operation);
    public Operation? Get(Guid id);
    public IReadOnlyList<Operation> GetAll();
    public void Delete(Guid id);
}