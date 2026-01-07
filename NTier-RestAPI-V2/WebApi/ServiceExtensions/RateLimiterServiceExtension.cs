using System.Threading.RateLimiting;
using Entities.ErrorModel;

namespace WebApi.ServiceExtensions
{
    public static class RateLimiterServiceExtension
    {
        public static IServiceCollection ConfigureIpRateLimiting(this IServiceCollection services)
        {
            int permitLimit = 40;
            int windowSeconds = 60;
            int queueLimit = 2;

            services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(windowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = queueLimit
                    });
                });

                options.RejectionStatusCode = 429;
                options.OnRejected = async (context, cancellationToken) =>
                {
                    context.HttpContext.Response.ContentType = "application/json";
                    context.HttpContext.Response.StatusCode = 429;
                    var errorDetails = new ErrorDetails
                    {
                        StatusCode = 429,
                        Message = "Too many requests. Limit Exceeded."
                    };
                    var json = System.Text.Json.JsonSerializer.Serialize(errorDetails);
                    await context.HttpContext.Response.WriteAsync(json, cancellationToken);
                };
            });

            return services;
        }
    }
}