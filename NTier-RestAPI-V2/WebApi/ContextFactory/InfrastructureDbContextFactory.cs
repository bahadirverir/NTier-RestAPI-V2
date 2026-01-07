using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Repositories;

namespace WebApi.ContextFactory
{
    public class InfrastructureDbContextFactory: IDesignTimeDbContextFactory<InfrastructureDbContext>
    {
        public InfrastructureDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("Infrastructure");

            var builder = new DbContextOptionsBuilder<InfrastructureDbContext>()
                .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
                prj => prj.MigrationsAssembly("WebApi"));

            return new InfrastructureDbContext(builder.Options);
        }
    }
}
