using Application.Commands.Get;
using Application.Commands.GetAll;
using Domain.Models.Category;

namespace Application.AbstractFactories.Abstractions;

public abstract class CategoryQueryFactory
{
    public abstract GetCategoryQuery Get(CategoryName name);
    public abstract GetAllCategoriesQuery GetAll();
}