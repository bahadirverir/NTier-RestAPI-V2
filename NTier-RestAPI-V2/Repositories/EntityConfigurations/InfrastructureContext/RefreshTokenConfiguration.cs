using Entities.Models; 
using Microsoft.EntityFrameworkCore; 
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EntityConfigurations.InfrastructureContext 
{ 
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken> 
    {   
        public void Configure(EntityTypeBuilder<RefreshToken> builder) 
        { 
            builder.HasKey(r=> r.Id); 
            builder.Property(r=> r.Token).HasMaxLength(200); 
            builder.HasIndex(r=> r.Token).IsUnique(); 
            builder.Property(r => r.UserId).IsRequired().HasMaxLength(255); 
        } 
    } 
}