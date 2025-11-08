using Application.DTOs;
using Application.Facade;
using Application.Result;
using UI.InputHandlers;
using UI.Strategy.Abstractions;
using UI.UIActions.Abstractions;

namespace UI.UIActions.Actions.Update;

public sealed class UpdateCategory(
    IApplicationFacade facade,
    IInputHandler inputHandler,
    ResultPrinter printer)
    : UiActionTemplateMethod<(string name, string type), CategoryDto>("Update Category", facade, inputHandler,
        printer)
{
    protected override (string name, string type) GetInput()
    {
        var name = InputHandler.AskCategoryName();
        var type = InputHandler.AskCategoryType();
        return (name, type);
    }

    protected override Result<CategoryDto> Handle((string name, string type) input) 
        => Facade.UpdateCategory(input.name, input.type);
}