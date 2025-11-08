using Domain.Models.Account;
using Domain.Models.Category;

namespace Domain.Models.Operation;

public sealed class Operation(
    Guid id,
    OperationType type,
    AccountNumber accountNumber,
    OperationAmount amount,
    DateTime date,
    Description description,
    CategoryName categoryName)
{
    public Guid Id { get; } = id;
    public OperationType Type { get; } = type;
    public AccountNumber AccountNumber { get; } = accountNumber;
    public OperationAmount Amount { get; } = amount;
    public DateTime Date { get; } = date;
    public Description Description { get; } = description;
    public CategoryName CategoryName { get; } = categoryName;
}