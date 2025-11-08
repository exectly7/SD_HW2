namespace Application.DTOs;

public class CategoryDto
{
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;

    public override string ToString()
    {
        return $"name: {Name} type: {Type}";
    }
}