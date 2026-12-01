namespace PersonalFinanceAPI.Common;

public enum ServiceError
{
    None,
    NotFound,
    Conflict,
    Validation
}

public class ServiceResult
{
    public ServiceError Error { get; protected init; } = ServiceError.None;
    public string? Message { get; protected init; }
    public bool IsSuccess => Error == ServiceError.None;

    public static ServiceResult Success() => new();

    public static ServiceResult Fail(ServiceError error, string message) =>
        new() { Error = error, Message = message };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Value { get; private init; }

    public static ServiceResult<T> Success(T value) => new() { Value = value };

    public new static ServiceResult<T> Fail(ServiceError error, string message) =>
        new() { Error = error, Message = message };
}