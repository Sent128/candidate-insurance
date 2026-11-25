using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Domain.Enums;
using back_end.src.PolicyHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace back_end.src.PolicyHub.Infrastructure.Persistence.Seed;

public static class PolicyHubSeed
{
    private static string MakeValidThaiId(long seed)
    {
        var base12 = seed.ToString("000000000000"); // 12 digits
        var sum = 0;
        for (var i = 0; i < 12; i++)
            sum += (base12[i] - '0') * (13 - i);
        var check = (11 - (sum % 11)) % 10;
        return base12 + check;
    }

    public static async Task SeedAsync(PolicyHubDbContext db, CancellationToken ct = default)
    {
        if (await db.Customers.AnyAsync(ct)) return;

        var customers = Enumerable.Range(1, 10).Select(i => new CustomerEntity
        {
            Id = Guid.NewGuid(),
            NationalId = MakeValidThaiId(100000000000 + i),
            FirstName = $"First{i}",
            LastName = $"Last{i}",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Email = $"customer{i}@example.com",
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        }).ToList();

        db.Customers.AddRange(customers);

        var policies = Enumerable.Range(1, 20).Select(i => new PoliciesEntity
        {
            Id = Guid.NewGuid(),
            PolicyNumber = $"POL-20260101-{i:0000}",
            CustomerId = customers[i % customers.Count].Id,
            ProductType = ProductTypeEnum.Health,
            SumInsured = 100000m,
            Premium = 1000m,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            Status = StatusTypeEnum.Draft,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        }).ToList();

        db.Policies.AddRange(policies);
        await db.SaveChangesAsync(ct);
    }
}