using UI.UIActions.Actions.Create;
using UI.UIActions.Actions.Delete;
using UI.UIActions.Actions.Get;
using UI.UIActions.Actions.List;
using UI.UIActions.Actions.Update;

namespace UI.AbstractFactory;

public abstract class UiActionsFactory
{
    public abstract CreateAccount CreateAccount();
    public abstract CreateCategory CreateCategory();
    public abstract CreateOperation CreateOperation();
    
    public abstract GetAccount GetAccount();
    public abstract GetCategory GetCategory();
    public abstract GetOperation GetOperation();
    
    public abstract DeleteAccount DeleteAccount();
    public abstract DeleteCategory DeleteCategory();
    public abstract DeleteOperation DeleteOperation();
    
    public abstract ListAccounts ListAccounts();
    public abstract ListCategories ListCategories();
    public abstract ListOperations ListOperations();

    public abstract UpdateAccount UpdateAccount();
    public abstract UpdateCategory UpdateCategory();
    public abstract UpdateOperation UpdateOperation();
}