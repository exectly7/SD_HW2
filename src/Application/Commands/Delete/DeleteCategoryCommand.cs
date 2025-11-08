using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Category;

namespace Application.Commands.Delete;

public class DeleteCategoryCommand(ICategoryRepository repository, CategoryName name) : ICommand<Category>
{
    public Result<Category> Execute()
    {
        var category = repository.Get(name);
        if (category is null)
        {
            return Result<Category>.Fail($"There is no category with name {name}");
        }
        repository.Delete(name);
        return Result<Category>.Ok(category);
    }
}