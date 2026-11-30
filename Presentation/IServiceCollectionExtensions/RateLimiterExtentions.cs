using System.Threading.RateLimiting;
using Application.DTOs.Response;
using Domain.Exceptions;

namespace Presentation.IServiceCollectionExtensions;

public static class RateLimiterExtentions
{
    public static void AddRateLimiterWithFixedWindow(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.GlobalLimiter =
                PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    var key = context.User.Identity?.IsAuthenticated == true
                        ? context.User.FindFirst(
                            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                            ?? "unknown-user"
                        : context.Connection.RemoteIpAddress?.ToString()
                            ?? "unknown-ip";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        key,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 3,
                            Window = TimeSpan.FromSeconds(5),
                            AutoReplenishment = true,
                            QueueLimit = 0
                        });
                });
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode =
                 StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType =
                    "application/json";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    BaseApiResponse<bool>.Fail(RateLimiterException.CustomMessage, RateLimiterException.CustomStatusCode),
                    cancellationToken
                );
            };
        });
    }
}
