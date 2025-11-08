using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Update;

public sealed class UpdateOperation(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<(string id, string type, string number, string name, string amount, string
        description), OperationDto>("Update Operation", facade, inputHandler, printer)
{
    protected override (string id, string type, string number, string name, string amount, string description) GetInput()
    {
        var id = InputHandler.AskOperationId();
        var type = InputHandler.AskOperationType();
        var number = InputHandler.AskNumber();
        var categoryName = InputHandler.AskCategoryName();
        var amount = InputHandler.AskAmount();
        var description = InputHandler.AskDescription();
        return (id, type, number, categoryName, amount, description);
    }

    protected override Result<OperationDto> Handle(
        (string id, string type, string number, string name, string amount, string description) input) 
        => Facade.UpdateOperation(input.id, input.type, input.number,
            input.name, input.amount, input.description);
}