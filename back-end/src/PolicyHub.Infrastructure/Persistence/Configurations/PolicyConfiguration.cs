using back_end.src.PolicyHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace back_end.src.PolicyHub.Infrastructure.Persistence.Configurations;

public class PolicyConfiguration : IEntityTypeConfiguration<PoliciesEntity>
{
    public void Configure(EntityTypeBuilder<PoliciesEntity> p)
    {
        p.ToTable("Policies");
        p.HasKey(x => x.Id);

        p.Property(x => x.PolicyNumber).HasMaxLength(30).IsRequired();
        p.HasIndex(x => x.PolicyNumber).IsUnique();

        p.Property(x => x.SumInsured).HasColumnType("decimal(18,2)").IsRequired();
        p.Property(x => x.Premium).HasColumnType("decimal(18,2)").IsRequired();
        p.Property(x => x.CancelReason).HasMaxLength(500).IsRequired(false);

        // RowVersion สำหรับ optimistic concurrency (SQL Server)
        p.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        p.HasOne<CustomerEntity>()
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        p.HasIndex(x => x.CustomerId);
        p.HasIndex(x => x.Status);
        p.HasIndex(x => x.ProductType);

        p.HasQueryFilter(x => !x.IsDeleted);
    }
}