using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Infrastructure.Persistence;
using back_end.src.PolicyHub.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace PolicyHub.UnitTests.Infrastructure;

public class PoliciesRepositoryPolicyNumberTests
{
    [Fact]
    public async Task GeneratePolicyNumberAsync_ShouldReturnExpectedFormat()
    {
        await using var fixture = await TestDb.CreateAsync(new DateTimeOffset(2026, 11, 25, 8, 0, 0, TimeSpan.Zero));
        var repo = new PoliciesRepository(fixture.Context, fixture.Time);

        var number = await repo.GeneratePolicyNumberAsync(CancellationToken.None);

        number.Should().Be("POL-20261125-0001");
    }

    [Fact]
    public async Task GeneratePolicyNumberAsync_SameDay_ShouldIncrementRunningNumber()
    {
        await using var fixture = await TestDb.CreateAsync(new DateTimeOffset(2026, 11, 25, 8, 0, 0, TimeSpan.Zero));
        var repo = new PoliciesRepository(fixture.Context, fixture.Time);

        var n1 = await repo.GeneratePolicyNumberAsync(CancellationToken.None);
        var n2 = await repo.GeneratePolicyNumberAsync(CancellationToken.None);
        var n3 = await repo.GeneratePolicyNumberAsync(CancellationToken.None);

        n1.Should().Be("POL-20261125-0001");
        n2.Should().Be("POL-20261125-0002");
        n3.Should().Be("POL-20261125-0003");
    }

    [Fact]
    public async Task GeneratePolicyNumberAsync_NewDay_ShouldResetRunningNumber()
    {
        await using var fixture = await TestDb.CreateAsync(new DateTimeOffset(2026, 11, 25, 8, 0, 0, TimeSpan.Zero));
        var repo = new PoliciesRepository(fixture.Context, fixture.Time);

        var day1 = await repo.GeneratePolicyNumberAsync(CancellationToken.None);
        fixture.Time.SetUtcNow(new DateTimeOffset(2026, 11, 26, 0, 0, 0, TimeSpan.Zero));
        var day2 = await repo.GeneratePolicyNumberAsync(CancellationToken.None);

        day1.Should().Be("POL-20261125-0001");
        day2.Should().Be("POL-20261126-0001");
    }

    private sealed class TestPolicyHubDbContext : PolicyHubDbContext
    {
        public TestPolicyHubDbContext(DbContextOptions<PolicyHubDbContext> options, IConfiguration config)
            : base(options, config)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure only what this test needs to avoid SQL Server-specific config on Sqlite.
            modelBuilder.Entity<PolicyDailyCounter>(pc =>
            {
                pc.ToTable("PolicyDailyCounters");
                pc.HasKey(x => x.DateKey);
                pc.Property(x => x.DateKey).IsRequired();
                pc.Property(x => x.LastNumber).IsRequired();
                pc.Property(x => x.RowVersion).IsRequired(false);
            });
        }
    }

    private sealed class TestDb : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private TestDb(SqliteConnection connection, TestPolicyHubDbContext context, FakeTimeProvider time)
        {
            _connection = connection;
            Context = context;
            Time = time;
        }

        public TestPolicyHubDbContext Context { get; }
        public FakeTimeProvider Time { get; }

        public static async Task<TestDb> CreateAsync(DateTimeOffset now)
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<PolicyHubDbContext>()
                .UseSqlite(connection)
                .Options;

            var config = Mock.Of<IConfiguration>();
            var context = new TestPolicyHubDbContext(options, config);
            await context.Database.EnsureCreatedAsync();

            return new TestDb(connection, context, new FakeTimeProvider(now));
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
