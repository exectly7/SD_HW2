using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.DTOs;

public static class DomainToDtoExtensions
{
    public static AccountDto ToDto(this Account account)
    {
        return new AccountDto
        {
            Number = account.Number.ToString(),
            Name = account.Name.ToString(),
            Balance = account.Balance.Value
        };
    }

    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto
        {
            Name = category.Name.ToString(),
            Type = category.Type.ToString()
        };
    }

    public static OperationDto ToDto(this Operation operation)
    {
        return new OperationDto
        {
            Id = operation.Id,
            Type = operation.Type.ToString(),
            AccountNumber = operation.AccountNumber.ToString(),
            CategoryName = operation.CategoryName.ToString(),
            Amount = operation.Amount.Value,
            Date = operation.Date,
            Description = operation.Description.ToString()
        };
    }

    public static IReadOnlyList<AccountDto> ToDto(this IEnumerable<Account> accounts)
        => accounts.Select(a => a.ToDto()).ToList();

    public static IReadOnlyList<CategoryDto> ToDto(this IEnumerable<Category> categories)
        => categories.Select(c => c.ToDto()).ToList();

    public static IReadOnlyList<OperationDto> ToDto(this IEnumerable<Operation> operations)
        => operations.Select(o => o.ToDto()).ToList();
}