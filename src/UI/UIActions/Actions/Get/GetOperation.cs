using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Get;

public sealed class GetOperation(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<string, OperationDto>("Find Operation by Id", facade, inputHandler, printer)
{
    protected override string GetInput() 
        => InputHandler.AskOperationId();

    protected override Result<OperationDto> Handle(string input) 
        => Facade.GetOperation(input);
}