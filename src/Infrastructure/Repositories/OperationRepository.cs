using Domain.Abstractions;
using Domain.Models.Operation;

namespace Infrastructure.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly List<Operation> _operations = [];

    public void Save(Operation operation)
    {
        _operations.Add(operation);
    }

    public Operation? Get(Guid id)
    {
        return _operations.FirstOrDefault(op => op.Id == id);
    }

    public IReadOnlyList<Operation> GetAll()
    {
        return _operations;
    }

    public void Delete(Guid id)
    {
        foreach (var op in _operations.Where(op => op.Id == id).ToList())
        {
            _operations.Remove(op);
        }
    }
}