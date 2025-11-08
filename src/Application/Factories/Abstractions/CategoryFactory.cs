using Domain.Models.Category;

namespace Application.Factories.Abstractions;

public abstract class CategoryFactory
{
    public abstract Category Create(CategoryName categoryName, CategoryType categoryType);
}