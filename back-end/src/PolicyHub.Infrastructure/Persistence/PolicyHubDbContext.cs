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

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        var conn = Environment.GetEnvironmentVariable("ConnectionString")
                    ?? _config.GetConnectionString("DefaultConnection")
                    ?? _config["ConnectionString"];

        if (string.IsNullOrWhiteSpace(conn))
        {
            throw new Exception("Connection string not found");
        }

        optionsBuilder.UseSqlServer(conn, sql => sql.CommandTimeout(30));
    }
}