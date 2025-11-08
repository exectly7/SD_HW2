using Application.DTOs;
using Application.Result;
using Domain.Models.Account;

namespace Application.Facade;

public interface IApplicationFacade
{
    public Result<AccountNumber> CreateAccount(string name);
    public Result<Unit> CreateCategory(string name, string type);

    public Result<Guid> CreateOperation(string number, string amount, string description, string name);
    
    public Result<AccountDto> GetAccount(string number);
    public Result<CategoryDto> GetCategory(string name);
    public Result<OperationDto> GetOperation(string id);
    
    public Result<AccountDto> DeleteAccount(string number);
    public Result<CategoryDto> DeleteCategory(string name);
    public Result<OperationDto> DeleteOperation(string id);
    
    public Result<IReadOnlyList<AccountDto>> GetAllAccounts();
    public Result<IReadOnlyList<CategoryDto>> GetAllCategories();
    public Result<IReadOnlyList<OperationDto>> GetAllOperations();

    public Result<AccountDto> UpdateAccount(string number, string name, string balance);
    public Result<CategoryDto> UpdateCategory(string name, string type);

    public Result<OperationDto> UpdateOperation(
        string id,
        string type,
        string number,
        string name,
        string amount,
        string description);
}