namespace DeviceMonitor.Application.Common;

public enum ErrorType
{
    Invalid = 1,
    Conflict = 2
}

public record Error(ErrorType Type, string Message);

public record Result<T>(T? Value, Error? Error)
{
    public static Result<T> Success(T value) => new(value, null);
    
    public static Result<T> Failure(ErrorType type, string message) =>
        new(default, new(type, message));
}