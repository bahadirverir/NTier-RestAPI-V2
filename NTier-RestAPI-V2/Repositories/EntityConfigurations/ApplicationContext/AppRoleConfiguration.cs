using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EntityConfigurations.ApplicationContext
{
    public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole> //=>Asp.NetRoles
    {
        public void Configure(EntityTypeBuilder<AppRole> builder)
        {
            builder.HasData(
                new AppRole
                {
                    Id = "0f81a02b-5914-4cd5-8e8a-c2d8af4b0b8b",
                    Name = "User",
                    NormalizedName = "USER",
                    Description = "Default role for newly registered users"
                },
                new AppRole
                {
                    Id = "cd961689-2048-4ab0-a1fe-138f609d9e25",
                    Name = "Manager",
                    NormalizedName = "MANAGER",
                    Description = "Manager role with elevated permissions"
                },
                new AppRole
                {
                    Id = "d582517c-fa2b-46b7-8ad0-c12515b71a01",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    Description = "Administrator role with full permissions"
                }
            );
        }
    }
}
