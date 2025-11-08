using Application.Result;
using UI.Strategy.Abstractions;

namespace UI.Strategy;

public sealed class CreateFormatStrategy : IResultFormatStrategy
{
    public string Format<T>(Result<T> result)
    {
        return result.Success
            ? $"[CREATED]\n{result.Value}"
            : $"[CREATE FAIL]\n{result.ErrorMessage}";
    }
}