using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;

namespace UI.UIActions.Abstractions;

public abstract class UiActionTemplateMethod<T, T1>(
    string title,
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : IUiAction
{
    public string Title { get; } = title;

    protected readonly IApplicationFacade Facade = facade;
    protected readonly IInputHandler InputHandler = inputHandler;

    public void Run()
    {
        var input = GetInput();
        var result = Handle(input);
        printer.Print(result);
    }
    
    protected abstract T GetInput();
    protected abstract Result<T1> Handle(T input);
}