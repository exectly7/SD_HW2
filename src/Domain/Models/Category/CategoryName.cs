namespace Domain.Models.Category;

public sealed record CategoryName
{
    private string Value { get; }

    public CategoryName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name cannot be empty");
        }
        Value = name;
    }
    
    public override string ToString() => $"{Value}";
}