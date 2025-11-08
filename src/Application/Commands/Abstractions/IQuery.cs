using Application.Result;

namespace Application.Commands.Abstractions;

public interface IQuery<T>
{
    public Result<T> Execute();
}