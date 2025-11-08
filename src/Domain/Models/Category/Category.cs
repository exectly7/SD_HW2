namespace Domain.Models.Category;

public sealed class Category(CategoryName name, CategoryType type)
{
    public CategoryName Name { get; } = name;
    public CategoryType Type { get;} = type;
}