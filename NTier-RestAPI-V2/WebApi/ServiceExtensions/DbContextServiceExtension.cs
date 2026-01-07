using Microsoft.EntityFrameworkCore;
using Repositories;

namespace WebApi.ServiceExtensions 
{ 
    public static class DbContextServiceExtension
    {
        public static void ConfigureMySqlContext(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            });
        }

        public static void ConfigureInfrastructureContext(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<InfrastructureDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("Infrastructure");
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            });
        }
    }
}