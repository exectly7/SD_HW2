using UI.UIActions.Abstractions;

namespace UI.UIActions.Decoratots;

public class UiActionsDecorator(IUiAction action) : IUiAction
{
    public string Title => action.Title;

    public void Run()
    {
        Console.Clear();
        action.Run();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey(true);
        Console.Clear();
    }
}