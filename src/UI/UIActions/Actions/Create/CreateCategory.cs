using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Create;

public sealed class CreateCategory(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<(string name, string type), Unit>("Create Category", facade, inputHandler, printer)
{
    protected override (string name, string type) GetInput()
    {
        var name = InputHandler.AskCategoryName();
        var type = InputHandler.AskCategoryType();
        return (name, type);
    }

    protected override Result<Unit> Handle((string name, string type) input)
        => Facade.CreateCategory(input.name, input.type);
}