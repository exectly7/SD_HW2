using Application.Commands.Abstractions;
using Application.Result;

namespace Application.Commands;

public class Invoker : IInvoker
{
    public Result<T> Invoke<T>(ICommand<T> command)
    {
        return command.Execute();
    }

    public Result<T> Invoke<T>(IQuery<T> query)
    {
        return query.Execute();
    }
}