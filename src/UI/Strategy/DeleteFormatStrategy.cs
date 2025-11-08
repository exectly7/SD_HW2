using Application.Result;
using UI.Strategy.Abstractions;

namespace UI.Strategy;

public sealed class DeleteFormatStrategy : IResultFormatStrategy
{
    public string Format<T>(Result<T> result)
    {
        return result.Success
            ? $"[DELETED]\n{result.Value}"
            : $"[DELETE FAIL]\n{result.ErrorMessage}";
    }
}