using Domain.Abstractions;
using Domain.Models.Category;

namespace Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly List<Category> _categories = [];

    public void Save(Category category)
    {
        _categories.Add(category);
    }

    public Category? Get(CategoryName name)
    {
        return _categories.FirstOrDefault(category => category.Name == name);
    }

    public IReadOnlyList<Category> GetAll()
    {
        return _categories;
    }

    public void Delete(CategoryName name)
    {
        foreach (var category in _categories.Where(category => category.Name == name).ToList())
        {
            _categories.Remove(category);
        }
    }
}