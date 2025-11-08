using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.List;

public sealed class ListAccounts(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<Unit, IReadOnlyList<AccountDto>>("List Accounts", facade, inputHandler, printer)
{
    protected override Unit GetInput() => new();

    protected override Result<IReadOnlyList<AccountDto>> Handle(Unit input) => Facade.GetAllAccounts();
}