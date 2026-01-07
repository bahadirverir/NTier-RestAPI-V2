using Hangfire;
using Hangfire.MySql;
using Services.Abstract; 
using System.Transactions;

namespace WebApi.ServiceExtensions
{ 
    public static class HangfireServiceExtension
    {
        public static void ConfigureHangfire(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Infrastructure");

            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseStorage(new MySqlStorage(connectionString, new MySqlStorageOptions
                {
                    TransactionIsolationLevel = IsolationLevel.ReadCommitted,
                    QueuePollInterval = TimeSpan.FromSeconds(30),
                    JobExpirationCheckInterval = TimeSpan.FromHours(1),
                    CountersAggregateInterval = TimeSpan.FromMinutes(5),
                    PrepareSchemaIfNecessary = true,
                    DashboardJobListLimit = 50000,
                    TransactionTimeout = TimeSpan.FromMinutes(1),
                    TablesPrefix = "Hangfire"
                })));

            services.AddHangfireServer();
        }

        public static void RegisterRecurringJobs(this IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
                
                recurringJobManager.AddOrUpdate<IBackgroundJobService>(
                    "Token-Cleanup-Job",
                    service => service.CleanExpiredTokensAsync(),
                    Cron.Minutely() 
                );

                recurringJobManager.AddOrUpdate<IBackgroundJobService>(
                    "User-Cleanup-Job",
                    service => service.DeleteUnconfirmedUsersAsync(),
                    Cron.Minutely() 
                );
            }
        }
    }
}