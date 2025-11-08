using UI.InputHandlers;

namespace Ui.InputHandlers;

public class InputHandler : IInputHandler
{
    private const string Number = "Enter account number: ";
    private const string AccountName = "Enter account name: ";
    private const string CategoryName = "Enter category name: ";
    private const string CategoryType = "Enter category type (Income/Expense): ";
    private const string OperationType = "Enter operation type (Income/Expense): ";
    private const string OperationId = "Enter operation id (Guid): ";
    private const string Amount = "Enter amount: ";
    private const string Description = "Enter description (optional): ";
    private const string Balance = "Enter balance: ";
    
    private static string Prompt(string message)
    {
        Console.Write(message);
        var result = Console.ReadLine() ?? string.Empty;
        return result;
    }

    public string AskNumber() => Prompt(Number);

    public string AskAccountName() => Prompt(AccountName);

    public string AskCategoryName() => Prompt(CategoryName);
    
    public string AskCategoryType() => Prompt(CategoryType);
    
    public string AskOperationType() => Prompt(OperationType);

    public string AskAmount() => Prompt(Amount);

    public string AskDescription() => Prompt(Description);
    
    public string AskOperationId() => Prompt(OperationId);
    public string AskBalance() => Prompt(Balance);
}