using Application.Commands.Create;
using Application.Commands.Delete;
using Application.Commands.Update;
using Domain.Models.Category;

namespace Application.AbstractFactories.Abstractions;

public abstract class CategoryCommandFactory
{
    public abstract CreateCategoryCommand Create(CategoryName name, CategoryType type);
    public abstract DeleteCategoryCommand Delete(CategoryName name);
    public abstract UpdateCategoryCommand Update(CategoryName name, CategoryType type);
}