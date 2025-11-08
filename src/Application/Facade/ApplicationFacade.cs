using Application.AbstractFactories.Abstractions;
using Application.Commands.Abstractions;
using Application.DTOs;
using Application.Result;
using Domain.Models.Account;
using Domain.Models.Category;
using Domain.Models.Operation;

namespace Application.Facade;

public class ApplicationFacade(
    IInvoker invoker,
    AccountCommandFactory accountCommandFactory,
    AccountQueryFactory accountQueryFactory,
    CategoryCommandFactory categoryCommandFactory,
    CategoryQueryFactory categoryQueryFactory,
    OperationCommandFactory operationCommandFactory,
    OperationQueryFactory operationQueryFactory)
    : IApplicationFacade
{
    public Result<AccountNumber> CreateAccount(string name)
    {
        try
        {
            var accountName = new AccountName(name);
            var result = invoker.Invoke(accountCommandFactory.Create(accountName));
            return result;
        }
        catch (Exception e)
        {
            return Result<AccountNumber>.Fail(e.Message);
        }
    }
    
    public Result<Unit> CreateCategory(string name, string type)
    {
        try
        {
            var categoryName = new CategoryName(name);
            if (!Enum.TryParse<CategoryType>(type, out var categoryType))
            {
                return Result<Unit>.Fail("Category type can only be Income or Expense");
            }
            if (invoker.Invoke(categoryQueryFactory.Get(categoryName)).Success)
            {
                return Result<Unit>.Fail("Category already exists");
            }
            var result = invoker.Invoke(categoryCommandFactory.Create(categoryName, categoryType));
            return result;
        }
        catch (Exception e)
        {
            return Result<Unit>.Fail(e.Message);
        }
    }

    public Result<Guid> CreateOperation(string number, string amount, string description, string name)
    {
        try
        {
            var accountNumber = new AccountNumber(number);
            var operationAmount = new OperationAmount(amount);
            var operationDescription = new Description(description);
            var categoryName = new CategoryName(name);
            var account = invoker.Invoke(accountQueryFactory.Get(accountNumber));
            if (!account.Success)
            {
                return Result<Guid>.Fail($"Account {accountNumber} doesn't exists");
            }
            var category = invoker.Invoke(categoryQueryFactory.Get(categoryName));
            if (!category.Success)
            {
                return Result<Guid>.Fail($"Category {categoryName} doesn't exist");
            }
            if (!Enum.TryParse<OperationType>(category.Value!.Type.ToString(), out var operationType))
            {
                return Result<Guid>.Fail("Operation type can only be Income or Expense");
            }
            var result = invoker.Invoke(operationCommandFactory.Create(accountNumber, categoryName, operationDescription, operationType, operationAmount));
            return result;
        }
        catch (Exception e)
        {
            return Result<Guid>.Fail(e.Message);
        }
    }

    public Result<AccountDto> GetAccount(string number) 
    {
        try
        {
            var accountNumber = new AccountNumber(number);
            var result = invoker.Invoke(accountQueryFactory.Get(accountNumber));
            return result.Success ?
                Result<AccountDto>.Ok(result.Value!.ToDto()):
                Result<AccountDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<AccountDto>.Fail(e.Message);
        }
    }

    public Result<CategoryDto> GetCategory(string name)
    {
        try
        {
            var categoryName = new CategoryName(name);
            var result = invoker.Invoke(categoryQueryFactory.Get(categoryName));
            return result.Success ?
                Result<CategoryDto>.Ok(result.Value!.ToDto()) :
                Result<CategoryDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<CategoryDto>.Fail(e.Message);
        }
    }

    public Result<OperationDto> GetOperation(string id)
    {
        try
        {
            var guid = Guid.Parse(id);
            var result = invoker.Invoke(operationQueryFactory.Get(guid));
            return result.Success ?
                Result<OperationDto>.Ok(result.Value!.ToDto()) :
                Result<OperationDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<OperationDto>.Fail(e.Message);
        }
    }

    public Result<AccountDto> DeleteAccount(string number)
    {
        try
        {
            var accountNumber = new AccountNumber(number);
            var result = invoker.Invoke(accountCommandFactory.Delete(accountNumber));
            return result.Success ? 
                Result<AccountDto>.Ok(result.Value!.ToDto()) :
                Result<AccountDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<AccountDto>.Fail(e.Message);
        }
    }

    public Result<CategoryDto> DeleteCategory(string name)
    {
        try
        {
            var categoryName = new CategoryName(name);
            var result = invoker.Invoke(categoryCommandFactory.Delete(categoryName));
            return result.Success ?
                Result<CategoryDto>.Ok(result.Value!.ToDto()) :
                Result<CategoryDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<CategoryDto>.Fail(e.Message);
        }
    }

    public Result<OperationDto> DeleteOperation(string id)
    {
        try
        {
            var guid = Guid.Parse(id);
            var result = invoker.Invoke(operationCommandFactory.Delete(guid));
            return result.Success ?
                Result<OperationDto>.Ok(result.Value!.ToDto()) :
                Result<OperationDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<OperationDto>.Fail(e.Message);
        }
    }

    public Result<IReadOnlyList<AccountDto>> GetAllAccounts()
    {
        try
        {
            var result = invoker.Invoke(accountQueryFactory.GetAll());
            return result.Success ?
                Result<IReadOnlyList<AccountDto>>.Ok(result.Value!.ToDto()) :
                Result<IReadOnlyList<AccountDto>>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<IReadOnlyList<AccountDto>>.Fail(e.Message);
        }
    }

    public Result<IReadOnlyList<CategoryDto>> GetAllCategories()
    {
        try
        {
            var result = invoker.Invoke(categoryQueryFactory.GetAll());
            return result.Success ? 
                Result<IReadOnlyList<CategoryDto>>.Ok(result.Value!.ToDto()) :
                Result<IReadOnlyList<CategoryDto>>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<IReadOnlyList<CategoryDto>>.Fail(e.Message);
        }
    }

    public Result<IReadOnlyList<OperationDto>> GetAllOperations()
    {
        try
        {
            var result = invoker.Invoke(operationQueryFactory.GetAll());
            return result.Success ? 
                Result<IReadOnlyList<OperationDto>>.Ok(result.Value!.ToDto()) :
                Result<IReadOnlyList<OperationDto>>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<IReadOnlyList<OperationDto>>.Fail(e.Message);
        }
    }

    public Result<AccountDto> UpdateAccount(string number, string name, string balance)
    {
        try
        {
            var accountNumber = new AccountNumber(number);
            var accountName   = new AccountName(name);
            var accountBalance = new Balance(balance);
            if (!invoker.Invoke(accountQueryFactory.Get(accountNumber)).Success)
            {
                return Result<AccountDto>.Fail("Account must exist to update");
            }
            invoker.Invoke(accountCommandFactory.Delete(accountNumber));
            var result = invoker.Invoke(accountCommandFactory.Update(accountNumber, accountName, accountBalance));
            return result.Success ? 
                Result<AccountDto>.Ok(result.Value!.ToDto()) :
                Result<AccountDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<AccountDto>.Fail(e.Message);
        }
    }

    public Result<CategoryDto> UpdateCategory(string name, string type)
    {
        try
        {
            var categoryType = Enum.Parse<CategoryType>(type);
            var categoryName = new CategoryName(name);
            if (!invoker.Invoke(categoryQueryFactory.Get(categoryName)).Success)
            {
                return Result<CategoryDto>.Fail("Category must exist to update");
            }
            invoker.Invoke(categoryCommandFactory.Delete(categoryName));
            var result = invoker.Invoke(categoryCommandFactory.Update(categoryName, categoryType));
            return result.Success ? 
                Result<CategoryDto>.Ok(result.Value!.ToDto()) :
                Result<CategoryDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<CategoryDto>.Fail(e.Message);
        }
    }

    public Result<OperationDto> UpdateOperation(
        string id,
        string type,
        string number,
        string name,
        string amount,
        string description)
    {
        try
        {
            var operationType   = Enum.Parse<OperationType>(type);
            var guid = Guid.Parse(id);
            var accountNumber  = new AccountNumber(number);
            var categoryName  = new CategoryName(name);
            var operationAmount= new OperationAmount(amount);
            var operationDescription = new Description(description);
            if (!invoker.Invoke(accountQueryFactory.Get(accountNumber)).Success)
            {
                return Result<OperationDto>.Fail("Account must exist to update");
            }
            if (!invoker.Invoke(categoryQueryFactory.Get(categoryName)).Success)
            {
                return Result<OperationDto>.Fail("Category must exist to update");
            }
            if (!invoker.Invoke(operationQueryFactory.Get(guid)).Success)
            {
                return Result<OperationDto>.Fail("Operation must exist to update");
            }
            invoker.Invoke(operationCommandFactory.Delete(guid));
            var result = invoker.Invoke(
                operationCommandFactory.Update(guid, operationType, accountNumber, categoryName, operationAmount, operationDescription)
            );

            return result.Success ? 
                Result<OperationDto>.Ok(result.Value!.ToDto()) :
                Result<OperationDto>.Fail(result.ErrorMessage);
        }
        catch (Exception e)
        {
            return Result<OperationDto>.Fail(e.Message);
        }
    }
}