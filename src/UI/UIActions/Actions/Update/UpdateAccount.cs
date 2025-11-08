using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Update;

public sealed class UpdateAccount(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<(string number, string name, string balance),
        AccountDto>("Update Account", facade, inputHandler, printer)
{
    protected override (string number, string name, string balance) GetInput()
    {
        var number = InputHandler.AskNumber();
        var name = InputHandler.AskAccountName();
        var balance = InputHandler.AskBalance();
        return (number, name, balance);
    }

    protected override Result<AccountDto> Handle((string number, string name, string balance) input) 
        => Facade.UpdateAccount(input.number, input.name, input.balance);
}