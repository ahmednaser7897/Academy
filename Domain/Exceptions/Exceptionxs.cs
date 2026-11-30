
using System.Net;

namespace Domain.Exceptions;

// 400 - Bad Request
// Use when the request contains invalid data or violates business rules.
public class BadRequestException(
    string message = BadRequestException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "The request is invalid.";
    public const int CustomStatusCode = (int)HttpStatusCode.BadRequest;
}

// 401 - Unauthorized
// Use when authentication is required but the user is not authenticated.
public class UnauthorizedException(
    string message = UnauthorizedException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "Unauthorized. A valid access token is required.";
    public const int CustomStatusCode = (int)HttpStatusCode.Unauthorized;
}

// 403 - Forbidden
// Use when the authenticated user does not have permission to perform an action.
public class ForbiddenException(
    string message = ForbiddenException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "You do not have permission to perform this action.";
    public const int CustomStatusCode = (int)HttpStatusCode.Forbidden;
}

// 404 - Not Found
// Use when the requested resource does not exist.
public class NotFoundException(
    string? resourceName = null,
    object? id = null,
    string? message = null) : CustomException(
        message ?? $"The resource {resourceName ?? ""} with id {id ?? ""} was not found.",
        CustomStatusCode)
{
    public const string CustomMessage = "The requested resource was not found.";
    public const int CustomStatusCode = (int)HttpStatusCode.NotFound;
}

// 408 - Request Timeout
// Use when the request takes longer than the allowed time to complete.
public class RequestTimeoutException(
    string message = RequestTimeoutException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "The request timed out.";
    public const int CustomStatusCode = (int)HttpStatusCode.RequestTimeout;
}

// 409 - Conflict
// Use when the request conflicts with the current state of the resource.
public class ConflictException(
    string message = ConflictException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "The request conflicts with the current resource state.";
    public const int CustomStatusCode = (int)HttpStatusCode.Conflict;
}

// 415 - Unsupported Media Type
// Use when the request contains an unsupported content type or file format.
public class UnsupportedMediaTypeException(
    string message = UnsupportedMediaTypeException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "The provided media type is not supported.";
    public const int CustomStatusCode = (int)HttpStatusCode.UnsupportedMediaType;
}

// 422 - Unprocessable Entity
// Use when the request format is valid but the provided data cannot be processed.
public class UnprocessableEntityException(
    string message = UnprocessableEntityException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "The provided data cannot be processed.";
    public const int CustomStatusCode = (int)HttpStatusCode.UnprocessableEntity;
}

// 429 - Too Many Requests
// Use when the client exceeds the allowed request rate.
public class RateLimiterException(
    string message = RateLimiterException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "Too many requests. Please try again later.";
    public const int CustomStatusCode = (int)HttpStatusCode.TooManyRequests;
}

// 500 - Internal Server Error
// Use when an internal server error needs to be represented explicitly.
// Prefer GlobalExceptionHandling for unexpected exceptions.
public class InternalServerErrorException(
    string message = InternalServerErrorException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "An unexpected error occurred.";
    public const int CustomStatusCode = (int)HttpStatusCode.InternalServerError;
}

// 503 - Service Unavailable
// Use when the server is temporarily unable to handle the request.
public class ServiceUnavailableException(
    string message = ServiceUnavailableException.CustomMessage) : CustomException(message, CustomStatusCode)
{
    public const string CustomMessage = "The service is temporarily unavailable.";
    public const int CustomStatusCode = (int)HttpStatusCode.ServiceUnavailable;
}
