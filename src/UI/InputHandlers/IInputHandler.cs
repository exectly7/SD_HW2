namespace UI.InputHandlers;

public interface IInputHandler
{
    public string AskNumber();

    public string AskAccountName();

    public string AskCategoryName();
    
    public string AskCategoryType();
    
    public string AskOperationType();
    public string AskOperationId();

    public string AskAmount();

    public string AskDescription();
    public string AskBalance();
}