using Application.Factories.Abstractions;
using Domain.Models.Category;

namespace Application.Factories;

public class BasicCategoryFactory : CategoryFactory
{
    public override Category Create(CategoryName name, CategoryType type) => new(name, type);
}