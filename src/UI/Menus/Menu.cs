using UI.UIActions.Abstractions;

namespace UI.Menus;

public class Menu(List<IUiAction> actions) : IMenu
{
    public void Display()
    {
        Console.WriteLine("==== Menu ====");
        for (var i = 0; i < actions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {actions[i].Title}");
        }
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Choose action: ");
    }

    public void Run(string input)
    {
        if (!int.TryParse(input, out var n))
        {
            return;
        }
        switch (n)
        {
            case 0:
                Console.Clear();
                Environment.Exit(0);
                break;
            case >= 1 when n <= actions.Count:
                actions[n - 1].Run();
                break;
        }
    }
}