using Application.Result;

namespace Application.Commands.Abstractions;

public interface IInvoker
{
    public Result<T> Invoke<T>(ICommand<T> command);
    public Result<T> Invoke<T>(IQuery<T> query);
}