using Domain.Models.Category;

namespace Domain.Abstractions;

public interface ICategoryRepository
{
    public void Save(Category category);
    public Category? Get(CategoryName name);
    public IReadOnlyList<Category> GetAll();
    public void Delete(CategoryName name);
}