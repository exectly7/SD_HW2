using Application.Facade;
using Application.Result;
using Domain.Models.Account;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Create;

public sealed class CreateAccount(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<string, AccountNumber>("Create Account", facade, inputHandler, printer)
{
    protected override string GetInput()
        => InputHandler.AskAccountName();

    protected override Result<AccountNumber> Handle(string input)
        => Facade.CreateAccount(input);
}