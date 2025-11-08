using Application.Result;

namespace Application.Commands.Abstractions;

public interface ICommand<T>
{
    public Result<T> Execute();
}