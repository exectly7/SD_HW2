using Application.Result;
using UI.Strategy.Abstractions;

namespace UI.Strategy;

public sealed class UpdateFormatStrategy : IResultFormatStrategy
{
    public string Format<T>(Result<T> result)
    {
        return result.Success
            ? $"[UPDATED]\n{result.Value}"
            : $"[UPDATE FAIL]\n{result.ErrorMessage}";
    }
}