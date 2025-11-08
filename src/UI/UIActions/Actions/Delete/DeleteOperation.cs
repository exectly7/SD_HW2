using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Delete;

public sealed class DeleteOperation(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<string, OperationDto>("Delete Operation", facade, inputHandler, printer)
{
    protected override string GetInput() 
        => InputHandler.AskOperationId();

    protected override Result<OperationDto> Handle(string input) 
        => Facade.DeleteOperation(input);
}