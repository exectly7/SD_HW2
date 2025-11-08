using Application.AbstractFactories.Abstractions;
using Application.Commands.Create;
using Application.Commands.Delete;
using Application.Commands.Update;
using Application.Factories.Abstractions;
using Domain.Abstractions;
using Domain.Models.Category;

namespace Application.AbstractFactories;

public sealed class BasicCategoryCommandFactory(CategoryFactory factory, ICategoryRepository repository)
    : CategoryCommandFactory
{
    public override CreateCategoryCommand Create(CategoryName name, CategoryType type) => new(factory, repository, name, type);

    public override DeleteCategoryCommand Delete(CategoryName name) => new(repository, name);

    public override UpdateCategoryCommand Update(CategoryName name, CategoryType type) => new(repository, factory, name, type);
}