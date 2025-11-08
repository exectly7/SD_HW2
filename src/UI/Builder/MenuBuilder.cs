using UI.AbstractFactory;
using UI.Menus;
using UI.UIActions.Abstractions;

namespace UI.Builder;

public class MenuBuilder(Func<IUiAction, IUiAction> decorate, UiActionsFactory factory) : IMenuBuilder
{
    public IMenu Build()
    {
        List<IUiAction> menu =
        [
            decorate(factory.CreateAccount()),
            decorate(factory.CreateCategory()),
            decorate(factory.CreateOperation()),
            decorate(factory.GetAccount()),
            decorate(factory.GetCategory()),
            decorate(factory.GetOperation()),
            decorate(factory.DeleteAccount()),
            decorate(factory.DeleteCategory()),
            decorate(factory.DeleteOperation()),
            decorate(factory.ListAccounts()),
            decorate(factory.ListCategories()),
            decorate(factory.ListOperations()),
            decorate(factory.UpdateAccount()),
            decorate(factory.UpdateCategory()),
            decorate(factory.UpdateOperation())
        ];
        return new Menu(menu);
    }
}