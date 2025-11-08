using Application.AbstractFactories.Abstractions;
using Application.Commands.Get;
using Application.Commands.GetAll;
using Domain.Abstractions;
using Domain.Models.Category;

namespace Application.AbstractFactories;

public sealed class BasicCategoryQueryFactory(ICategoryRepository repository) : CategoryQueryFactory
{
    public override GetCategoryQuery Get(CategoryName name) => new(repository, name);
    
    public override GetAllCategoriesQuery GetAll() => new(repository);
}