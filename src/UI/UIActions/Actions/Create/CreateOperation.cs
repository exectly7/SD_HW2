using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Create;

public sealed class CreateOperation(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<(string number, string amount, string description, string name), Guid>("Create Operation",
        facade, inputHandler, printer)
{
    protected override (string number, string amount, string description, string name) GetInput()
    {
        var number = InputHandler.AskNumber();
        var amount = InputHandler.AskAmount();
        var category = InputHandler.AskCategoryName();
        var description = InputHandler.AskDescription();
        return (number, amount, description, category);
    }

    protected override Result<Guid> Handle((string number, string amount, string description, string name) input)
        => Facade.CreateOperation(input.number, input.amount, input.description, input.name);
}