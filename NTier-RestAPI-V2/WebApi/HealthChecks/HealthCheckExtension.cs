using HealthChecks.UI.Client; 
using Microsoft.AspNetCore.Diagnostics.HealthChecks; 

namespace WebApi.HealthChecks
{
    public static class HealthCheckExtension
    {
        public static void ConfigureHealthChecks(this IServiceCollection services)
        {
            services.AddHealthChecks()
                .AddCheck<DatabaseHealthCheck>("DatabaseHealthCheck", tags: new[] { "database" })
                .AddCheck<EndpointHealthCheck>("EndpointHealthCheck", tags: new[] { "endpoint" });

            services.AddHealthChecksUI().AddInMemoryStorage();
        }

        public static void MapHealthChecksOptions(this IEndpointRouteBuilder app)
        {
            app.MapHealthChecks("/health", new HealthCheckOptions
            {
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });

            app.MapHealthChecksUI(options =>
            {
                options.UIPath = "/healthchecks-ui";
            });
        }
    }
}