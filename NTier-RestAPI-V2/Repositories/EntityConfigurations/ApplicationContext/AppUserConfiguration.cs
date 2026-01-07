using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Entities.Models;

namespace Repositories.EntityConfigurations.ApplicationContext
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser> //=>Asp.NetUsers
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            var hasher = new PasswordHasher<AppUser>();

            var admin = new AppUser
            {
                Id = "2c1935c9-7b4a-4b41-864e-15c8d5e204ed",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@test.com",
                NormalizedEmail = "ADMIN@TEST.COM",
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "User",
                TwoFactorEnabled = false
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var manager = new AppUser
            {
                Id = "3f2945d2-6b12-4c8f-9f33-123abc456def",
                UserName = "manager",
                NormalizedUserName = "MANAGER",
                Email = "manager@test.com",
                NormalizedEmail = "MANAGER@TEST.COM",
                EmailConfirmed = true,
                FirstName = "Manager",
                LastName = "User",
                TwoFactorEnabled = false
            };
            manager.PasswordHash = hasher.HashPassword(manager, "Manager123!");

            var user = new AppUser
            {
                Id = "4a3856e7-7c23-4d9a-8b44-234bcd567ghi",
                UserName = "user",
                NormalizedUserName = "USER",
                Email = "user@test.com",
                NormalizedEmail = "USER@TEST.COM",
                EmailConfirmed = true,
                FirstName = "Default",
                LastName = "User",
                TwoFactorEnabled = false
            };
            user.PasswordHash = hasher.HashPassword(user, "User123!");

            builder.HasData(admin, manager, user);
        }
    }
}
