using Application.Facade;
using UI.InputHandlers;
using UI.Strategy;
using UI.Strategy.Abstractions;
using UI.UIActions.Actions.Create;
using UI.UIActions.Actions.Delete;
using UI.UIActions.Actions.Get;
using UI.UIActions.Actions.List;
using UI.UIActions.Actions.Update;

namespace UI.AbstractFactory;

public class BasicUiActionsFactory(IInputHandler input, IApplicationFacade facade) : UiActionsFactory
{
    private static ResultPrinter P(IResultFormatStrategy s) { return new ResultPrinter(s); }

    public override CreateAccount CreateAccount() => new(facade, input, P(new CreateFormatStrategy()));

    public override CreateCategory CreateCategory() => new(facade, input, P(new CreateFormatStrategy()));

    public override CreateOperation CreateOperation() => new(facade, input, P(new CreateFormatStrategy()));

    public override GetAccount GetAccount() => new(facade, input, P(new GetFormatStrategy()));

    public override GetCategory GetCategory() => new(facade, input, P(new GetFormatStrategy()));

    public override GetOperation GetOperation() => new(facade, input, P(new GetFormatStrategy()));

    public override DeleteAccount DeleteAccount() => new(facade, input, P(new DeleteFormatStrategy()));

    public override DeleteCategory DeleteCategory() => new(facade, input, P(new DeleteFormatStrategy()));

    public override DeleteOperation DeleteOperation() => new(facade, input, P(new DeleteFormatStrategy()));

    public override ListAccounts ListAccounts() => new(facade, input,P(new ListFormatStrategy()));

    public override ListCategories ListCategories() => new(facade, input,P(new ListFormatStrategy()));

    public override ListOperations ListOperations() => new(facade, input,P(new ListFormatStrategy()));

    public override UpdateAccount UpdateAccount() => new(facade, input, P(new UpdateFormatStrategy()));

    public override UpdateCategory UpdateCategory() => new(facade, input, P(new UpdateFormatStrategy()));

    public override UpdateOperation UpdateOperation() => new(facade, input, P(new UpdateFormatStrategy()));
}