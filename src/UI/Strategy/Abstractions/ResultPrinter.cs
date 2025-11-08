using Application.Result;

namespace UI.Strategy.Abstractions;

public sealed class ResultPrinter(IResultFormatStrategy strategy)
{
    public void Print<T>(Result<T> result)
    {
        Console.Clear();
        Console.WriteLine(strategy.Format(result));
    }
}