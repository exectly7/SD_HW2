using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Delete;

public sealed class DeleteCategory(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<string, CategoryDto>("Delete Category", facade, inputHandler, printer)
{
    protected override string GetInput() 
        => InputHandler.AskCategoryName();

    protected override Result<CategoryDto> Handle(string input) 
        => Facade.DeleteCategory(input);
}