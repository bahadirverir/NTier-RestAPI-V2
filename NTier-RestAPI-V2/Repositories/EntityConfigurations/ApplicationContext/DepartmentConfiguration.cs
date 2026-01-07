using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.EntityConfigurations.ApplicationContext
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasMany(d => d.Employees)
                .WithOne(e => e.Department)
                .HasForeignKey(e => e.DepartmentID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(d => d.Jobs)
                .WithOne(j => j.Department)
                .HasForeignKey(j => j.DepartmentID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(d => d.DepartmentName).IsUnique();

            builder.HasData(
                new Department { DepartmentID = 1, DepartmentName = "IT", EmailAddress = "it@example.com", PhoneNumber = "+90 212 111 1111", CreatedAt = new DateTime(2025, 2, 24) },
                new Department { DepartmentID = 2, DepartmentName = "İnsan Kaynakları", EmailAddress = "hr@example.com", PhoneNumber = "+90 212 222 2222", CreatedAt = new DateTime(2025, 3, 15) },
                new Department { DepartmentID = 3, DepartmentName = "Yazılım", EmailAddress = "software@example.com", PhoneNumber = "+90 212 333 3333", CreatedAt = new DateTime(2025, 11, 13) },
                new Department { DepartmentID = 4, DepartmentName = "Finans", EmailAddress = "finance@example.com", PhoneNumber = "+90 212 444 4444", CreatedAt = new DateTime(2025, 2, 25) },
                new Department { DepartmentID = 5, DepartmentName = "Pazarlama", EmailAddress = "marketing@example.com", PhoneNumber = "+90 212 555 5555", CreatedAt = new DateTime(2025, 11, 10) },
                new Department { DepartmentID = 6, DepartmentName = "Satış", EmailAddress = "sales@example.com", PhoneNumber = "+90 212 666 6666", CreatedAt = new DateTime(2025, 1, 2) },
                new Department { DepartmentID = 7, DepartmentName = "Müşteri Hizmetleri", EmailAddress = "customer@example.com", PhoneNumber = "+90 212 777 7777", CreatedAt = new DateTime(2025, 7, 27) },
                new Department { DepartmentID = 8, DepartmentName = "Lojistik", EmailAddress = "logistics@example.com", PhoneNumber = "+90 212 888 8888", CreatedAt = new DateTime(2025, 4, 14) },
                new Department { DepartmentID = 9, DepartmentName = "Mali İşler", EmailAddress = "finance@example.com", PhoneNumber = "+90 212 999 9999", CreatedAt = new DateTime(2025, 4, 12) },
                new Department { DepartmentID = 10, DepartmentName = "Ar-Ge", EmailAddress = "rnd@example.com", PhoneNumber = "+90 212 101 0101", CreatedAt = new DateTime(2025, 5, 20) }
            );
        }
    }
}
