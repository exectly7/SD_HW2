using Application.Result;
using UI.Strategy.Abstractions;

namespace UI.Strategy;

public sealed class GetFormatStrategy : IResultFormatStrategy
{
    public string Format<T>(Result<T> result)
    {
        return result.Success
            ? $"[FOUND]\n{result.Value}"
            : $"[NOT FOUND]\n{result.ErrorMessage}";
    }
}