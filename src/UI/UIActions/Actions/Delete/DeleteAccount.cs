using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Delete;

public sealed class DeleteAccount(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<string, AccountDto>("Delete Account", facade, inputHandler, printer)
{
    protected override string GetInput() 
        => InputHandler.AskNumber();

    protected override Result<AccountDto> Handle(string input) 
        => Facade.DeleteAccount(input);
}