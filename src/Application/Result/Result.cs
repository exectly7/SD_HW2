namespace Application.Result;

public sealed class Result<T>
{
    public bool Success  { get; }
    public T? Value { get; }
    public string? ErrorMessage { get; }

    private Result(bool success, T? value, string? errorMessage)
    {
        Success = success;
        Value = value;
        ErrorMessage = errorMessage;
    }

    public static Result<T> Ok(T value) => new(true, value, null);
    public static Result<T> Fail(string? message) => new(false, default, message);
}