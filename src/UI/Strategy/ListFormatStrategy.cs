using Application.DTOs;
using Application.Result;
using UI.Strategy.Abstractions;

namespace UI.Strategy;

public sealed class ListFormatStrategy : IResultFormatStrategy
{
    public string Format<T>(Result<T> result)
    {
        if (!result.Success)
        {
            return $"[LIST FAIL]\n{result.ErrorMessage}";
        }
        return result.Value switch
        {
            IReadOnlyList<AccountDto> accounts => FormatList(accounts),
            IReadOnlyList<CategoryDto> categories => FormatList(categories),
            IReadOnlyList<OperationDto> operations => FormatList(operations),
            _ => throw new ArgumentException(
                "Must provide a list of IReadOnlyList<AccountDto|CategoryDto|OperationDto>.")
        };
    }

    private static string FormatList<TItem>(IReadOnlyList<TItem> items)
    {
        if (items.Count == 0)
        {
            return "[LIST EMPTY]";
        }
        var result = items.Select((x, i) => $"#{i + 1} {x}");
        return $"[LIST {items.Count}]\n" + string.Join(Environment.NewLine, result);
    }
}