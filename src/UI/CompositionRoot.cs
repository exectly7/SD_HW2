using Application.AbstractFactories;
using Application.AbstractFactories.Abstractions;
using Application.Commands;
using Application.Commands.Abstractions;
using Application.Facade;
using Application.Factories;
using Application.Factories.Abstractions;
using Domain.Abstractions;
using Infrastructure.NumberGenerators;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using UI.AbstractFactory;
using UI.Builder;
using Ui.InputHandlers;
using UI.InputHandlers;
using UI.Menus;
using UI.UIActions.Abstractions;
using UI.UIActions.Decoratots;
using UI.UIs;

namespace UI;

public static class CompositionRoot
{
    public static IServiceProvider Build()
    {
        var services = new ServiceCollection();
        
        // UI
        services.AddSingleton<IMenu, Menu>();
        services.AddSingleton<IUi, ConsoleUi>();
        services.AddSingleton<IMenuBuilder, MenuBuilder>();
        services.AddSingleton<IInputHandler, InputHandler>();
        services.AddSingleton<UiActionsFactory, BasicUiActionsFactory>();
        
        // Repositories
        services.AddSingleton<IAccountRepository, AccountRepository>();
        services.AddSingleton<ICategoryRepository, CategoryRepository>();
        services.AddSingleton<IOperationRepository, OperationRepository>();
        services.AddTransient<Func<IUiAction, IUiAction>>(
            _ => a => new UiActionsDecorator(a));
        services.AddSingleton<IMenuBuilder, MenuBuilder>();
        
        // Factories
        services.AddSingleton<AccountFactory, BasicAccountFactory>();
        services.AddSingleton<CategoryFactory, BasicCategoryFactory>();
        services.AddSingleton<OperationFactory, BasicOperationFactory>();
        
        // Abstract Factories
        services.AddSingleton<AccountCommandFactory, BasicAccountCommandFactory>();
        services.AddSingleton<AccountQueryFactory, BasicAccountQueryFactory>();
        services.AddSingleton<CategoryCommandFactory, BasicCategoryCommandFactory>();
        services.AddSingleton<CategoryQueryFactory, BasicCategoryQueryFactory>();
        services.AddSingleton<OperationCommandFactory, BasicOperationCommandFactory>();
        services.AddSingleton<OperationQueryFactory, BasicOperationQueryFactory>();
        
        // Commands
        services.AddSingleton<IInvoker, Invoker>();
        
        // Facade
        services.AddSingleton<IApplicationFacade, ApplicationFacade>();
        
        // Other
        services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();
        
        return services.BuildServiceProvider();
    }
}