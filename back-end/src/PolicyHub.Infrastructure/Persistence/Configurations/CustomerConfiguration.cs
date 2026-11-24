using back_end.src.PolicyHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace back_end.src.PolicyHub.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<CustomerEntity>
{
    public void Configure(EntityTypeBuilder<CustomerEntity> c)
    {
        c.ToTable("Customers");
        c.HasKey(x => x.Id);

        c.Property(x => x.NationalId).HasMaxLength(13).IsRequired();
        c.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        c.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        c.Property(x => x.Email).HasMaxLength(200).IsRequired();
        c.Property(x => x.Phone).HasMaxLength(20);

        // unique เฉพาะรายการที่ไม่ถูกลบ (SQL Server filtered index)
        c.HasIndex(x => x.NationalId).IsUnique().HasFilter("[IsDeleted] = 0");
        c.HasIndex(x => x.Email).IsUnique().HasFilter("[IsDeleted] = 0");

        c.Property(x => x.CreatedAt).IsRequired();
        c.HasQueryFilter(x => !x.IsDeleted); // global soft-delete filter
    }
}