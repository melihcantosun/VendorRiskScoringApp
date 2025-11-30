namespace VendorRisk.Application.Common;

public class AppResult
{
    public bool Success { get; }
    public string? ErrorCode { get; }
    public string? ErrorMessage { get; }

    protected AppResult(bool success, string? errorCode, string? errorMessage)
    {
        Success = success;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public static AppResult Ok() => new(true, null, null);

    public static AppResult Fail(string errorCode, string errorMessage)
        => new(false, errorCode, errorMessage);
}

public sealed class AppResult<T> : AppResult
{
    public T? Value { get; }

    private AppResult(bool success, string? errorCode, string? errorMessage, T? value)
        : base(success, errorCode, errorMessage)
    {
        Value = value;
    }

    public static AppResult<T> Ok(T value)
        => new(true, null, null, value);

    public static AppResult<T> Fail(string errorCode, string errorMessage)
        => new(false, errorCode, errorMessage, default);
}
