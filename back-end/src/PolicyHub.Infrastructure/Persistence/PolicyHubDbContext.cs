using back_end.src.PolicyHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace back_end.src.PolicyHub.Infrastructure.Persistence;

public class PolicyHubDbContext : DbContext
{
    private readonly IConfiguration _config;

    public PolicyHubDbContext(
        DbContextOptions<PolicyHubDbContext> options,
        IConfiguration config) : base(options)
    {
        _config = config;
    }

    public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
    public DbSet<PoliciesEntity> Policies => Set<PoliciesEntity>();
    public DbSet<PolicyDailyCounter> PolicyDailyCounters => Set<PolicyDailyCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PolicyHubDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

    }
}