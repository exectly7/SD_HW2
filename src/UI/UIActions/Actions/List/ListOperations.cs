using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.List;

public sealed class ListOperations(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<Unit, IReadOnlyList<OperationDto>>("List Operations", facade, inputHandler, printer)
{
    protected override Unit GetInput() => new();

    protected override Result<IReadOnlyList<OperationDto>> Handle(Unit input) => Facade.GetAllOperations();
}