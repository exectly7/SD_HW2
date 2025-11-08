using Application.Commands.Abstractions;
using Application.Factories.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Category;

namespace Application.Commands.Create;

public class CreateCategoryCommand(
    CategoryFactory factory,
    ICategoryRepository repository,
    CategoryName name,
    CategoryType type)
    : ICommand<Unit>
{
    public Result<Unit> Execute()
    {
        try
        {
            var category = factory.Create(name, type);
            repository.Save(category);
            return Result<Unit>.Ok(Unit.Value);
        }
        catch (ArgumentException e)
        {
            return Result<Unit>.Fail(e.Message);
        }
    }
}