using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Get;

public sealed class GetCategory(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<string, CategoryDto>("Find Category by Name", facade, inputHandler, printer)
{
    protected override string GetInput() 
        => InputHandler.AskCategoryName();

    protected override Result<CategoryDto> Handle(string input) 
        => Facade.GetCategory(input);
}