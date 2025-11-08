using UI.Builder;
using UI.Menus;

namespace UI.UIs;

public class ConsoleUi(IMenuBuilder menuBuilder) : IUi
{
    private readonly IMenu _menu = menuBuilder.Build();

    public void Run()
    {
        while (true)
        {
            _menu.Display();
            var input = Console.ReadLine() ??  string.Empty;
            _menu.Run(input);
        }
        // ReSharper disable once FunctionNeverReturns
    }
}