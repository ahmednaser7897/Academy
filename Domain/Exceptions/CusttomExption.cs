namespace Domain.Exceptions;

public abstract class CustomException : Exception
{
    public readonly int StatusCode;

    protected CustomException(
        string? message,
        int statusCode)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
