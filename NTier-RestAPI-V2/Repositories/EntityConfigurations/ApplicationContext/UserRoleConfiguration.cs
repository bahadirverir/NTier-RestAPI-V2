using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EntityConfigurations.ApplicationContext
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>> //=>Asp.NetUserRoles
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData(
                new IdentityUserRole<string>
                {
                    UserId = "2c1935c9-7b4a-4b41-864e-15c8d5e204ed",
                    RoleId = "d582517c-fa2b-46b7-8ad0-c12515b71a01"
                },
                new IdentityUserRole<string>
                {
                    UserId = "3f2945d2-6b12-4c8f-9f33-123abc456def", 
                    RoleId = "cd961689-2048-4ab0-a1fe-138f609d9e25"  
                },
                new IdentityUserRole<string>
                {
                    UserId = "4a3856e7-7c23-4d9a-8b44-234bcd567ghi", 
                    RoleId = "0f81a02b-5914-4cd5-8e8a-c2d8af4b0b8b"  
                }
            );
        }
    }
}
