using back_end.src.PolicyHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace back_end.src.PolicyHub.Infrastructure.Persistence.Configurations;

public class PolicyDailyCounterConfiguration : IEntityTypeConfiguration<PolicyDailyCounter>
{
    public void Configure(EntityTypeBuilder<PolicyDailyCounter> pc)
    {
        pc.ToTable("PolicyDailyCounters");
        pc.HasKey(x => x.DateKey);
        pc.Property(x => x.DateKey).IsRequired();
        pc.HasIndex(x => x.DateKey).IsUnique();

        pc.Property(x => x.LastNumber).IsRequired();
        pc.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();
    }
}