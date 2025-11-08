namespace UI.UIActions.Abstractions;

public interface IUiAction
{
    public string Title { get; }
    public void Run();
}