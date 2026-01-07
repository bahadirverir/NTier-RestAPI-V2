using Microsoft.Extensions.Diagnostics.HealthChecks;
using MySqlConnector;

namespace WebApi.HealthChecks
{
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly IConfiguration _configuration;
        public DatabaseHealthCheck(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync(cancellationToken);
                return HealthCheckResult.Healthy("Database connection is Healthy.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"Database connection Failed: {ex.Message}");
            }
        }
    }
}
