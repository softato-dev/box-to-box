namespace MailMigrator.Core.Common;

/// <summary>
/// Represents the result of an operation with success/failure status.
/// </summary>
/// <typeparam name="T">The type of the result value.</typeparam>
public class Result<T>
{
    public bool IsSuccess { get; init; }
    public T? Value { get; init; }
    public string? Error { get; init; }
    public List<string> Warnings { get; init; } = new();

    private Result(bool isSuccess, T? value, string? error, List<string> warnings)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
        Warnings = warnings;
    }

    public static Result<T> Success(T value, List<string>? warnings = null) =>
        new(true, value, null, warnings ?? new List<string>());

    public static Result<T> Failure(string error, List<string>? warnings = null) =>
        new(false, default, error, warnings ?? new List<string>());
}

/// <summary>
/// Represents the result of an operation without a return value.
/// </summary>
public class Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }
    public List<string> Warnings { get; init; } = new();

    private Result(bool isSuccess, string? error, List<string> warnings)
    {
        IsSuccess = isSuccess;
        Error = error;
        Warnings = warnings;
    }

    public static Result Success(List<string>? warnings = null) =>
        new(true, null, warnings ?? new List<string>());

    public static Result Failure(string error, List<string>? warnings = null) =>
        new(false, error, warnings ?? new List<string>());
}
