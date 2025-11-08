using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Category;

namespace Application.Commands.Get;

public class GetCategoryQuery(ICategoryRepository repository, CategoryName name) : IQuery<Category>
{
    public Result<Category> Execute()
    {
        var category = repository.Get(name);
        return category is null ?
            Result<Category>.Fail($"There is no category with name {name}") : 
            Result<Category>.Ok(category);
    }
}