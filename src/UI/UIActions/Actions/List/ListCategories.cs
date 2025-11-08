using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.List;

public sealed class ListCategories(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<Unit, IReadOnlyList<CategoryDto>>("List Categories", facade, inputHandler, printer)
{
    protected override Unit GetInput() => new();

    protected override Result<IReadOnlyList<CategoryDto>> Handle(Unit input) => Facade.GetAllCategories();
}