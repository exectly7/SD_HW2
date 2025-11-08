using Microsoft.Extensions.DependencyInjection;
using UI.UIs;

namespace UI;

public static class Program
{
    private static void Main()
    {
        var serviceProvider = CompositionRoot.Build();
        var ui = serviceProvider.GetRequiredService<IUi>();
            
        ui.Run();
    }
}