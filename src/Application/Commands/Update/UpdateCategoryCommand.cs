using Application.Commands.Abstractions;
using Application.Factories.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Category;

namespace Application.Commands.Update;

public sealed class UpdateCategoryCommand(
    ICategoryRepository categories,
    CategoryFactory factory,
    CategoryName name,
    CategoryType type)
    : ICommand<Category>
{
    public Result<Category> Execute()
    {
        var updated = factory.Create(name, type);
        categories.Save(updated);
        return Result<Category>.Ok(updated);
    }
}