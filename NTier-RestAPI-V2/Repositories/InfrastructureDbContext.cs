using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{ 
    public class InfrastructureDbContext : DbContext
    {
        public InfrastructureDbContext(DbContextOptions<InfrastructureDbContext> options) 
            : base(options)
        {
            
        }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Ignore<AppUser>();

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InfrastructureDbContext).Assembly,
                type => type.Namespace == "Repositories.EntityConfigurations.InfrastructureContext");
        }
    }
}
