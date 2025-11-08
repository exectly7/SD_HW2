using Application.Commands.Abstractions;
using Application.Result;
using Domain.Abstractions;
using Domain.Models.Category;

namespace Application.Commands.GetAll;

public sealed class GetAllCategoriesQuery(ICategoryRepository repository) : IQuery<IReadOnlyList<Category>>
{
    public Result<IReadOnlyList<Category>> Execute()
    {
        var all = repository.GetAll();
        return all.Count == 0 ? Result<IReadOnlyList<Category>>.Fail("No categories found.") : Result<IReadOnlyList<Category>>.Ok(all);
    }
}