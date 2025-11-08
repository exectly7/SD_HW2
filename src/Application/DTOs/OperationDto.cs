namespace Application.DTOs;

public class OperationDto
{
    public Guid Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public string AccountNumber { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime Date { get; init; }
    public string Description { get; init; } = string.Empty;

    public override string ToString()
    {
        return string.IsNullOrWhiteSpace(Description) ? 
            $"id: {Id} time: {Date} type: {Type} account number: {AccountNumber} amount: {Amount} category: {CategoryName}" :
            $"id: {Id} time: {Date} type: {Type} account number: {AccountNumber} amount: {Amount} category: {CategoryName} description: {Description}";
    }
}