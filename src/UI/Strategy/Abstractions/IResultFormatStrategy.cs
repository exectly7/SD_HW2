using Application.Result;

namespace UI.Strategy.Abstractions;

public interface IResultFormatStrategy
{
    string Format<T>(Result<T> result);
}