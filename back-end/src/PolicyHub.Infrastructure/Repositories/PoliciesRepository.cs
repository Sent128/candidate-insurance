using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Infrastructure.Persistence;
using back_end.src.PolicyHub.Application.Dtos.Base;
using Microsoft.EntityFrameworkCore;
using back_end.src.Helper;
using Microsoft.AspNetCore.Mvc;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Infrastructure.Repositories;

public class PoliciesRepository : IPoliciesRepository
{
    private readonly PolicyHubDbContext _context;
    private readonly TimeProvider _time;

    public PoliciesRepository(PolicyHubDbContext context, TimeProvider time)
    {
        _context = context;
        _time = time;
    }
    public async Task<PoliciesEntity?> CreatePolicies(PoliciesEntity Policies, CancellationToken cancellationToken)
    {
        var query = await _context.Policies.AsNoTracking().Where(x => x.PolicyNumber == Policies.PolicyNumber).AnyAsync(cancellationToken);
        if (query) return null;
        _context.Policies.Add(Policies);
        await _context.SaveChangesAsync(cancellationToken);
        return Policies;
    }
    public async Task<(IReadOnlyList<PoliciesEntity> items, int totalCount)> GetListPolicies(PoliciesListReqDto filter, CancellationToken cancellationToken)
    {
        var query = _context.Policies.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string keyword = filter.Search.Trim();
            string likePattern = $"%{EscapeLikePatternExtensions.EscapeLikePattern(keyword)}%";

            query = query.Where(x =>
                EF.Functions.Like(x.PolicyNumber, likePattern)
            );
        }
        if (filter.CustomerId.HasValue) query = query.Where(x => x.CustomerId == filter.CustomerId);
        if (filter.ProductType.HasValue) query = query.Where(x => x.ProductType == filter.ProductType);
        if (filter.Status.HasValue) query = query.Where(x => x.Status == filter.Status);

        query = query.Where(x => !x.IsDeleted);
        query = query.OrderByDescending(x => x.Id);
        int totalCount = await query.CountAsync(cancellationToken);

        // ป้องกัน overflow และไม่ให้ skip เกิน total
        long skip = (long)(filter.Page - 1) * filter.PageSize;
        if (skip > totalCount)
        {
            return (Array.Empty<PoliciesEntity>(), totalCount);
        }

        var items = await query
            .Skip((int)skip)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
    public Task<PoliciesEntity?> GetPoliciesById(Guid id, CancellationToken cancellationToken)
    {
        return _context.Policies.AsNoTracking().Where(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<bool> UpdatePolicies(PoliciesEntity Policies, CancellationToken cancellationToken)
    {
        var query = await _context.Policies.AsNoTracking().Where(x => x.PolicyNumber == Policies.PolicyNumber && x.Id != Policies.Id).AnyAsync(cancellationToken);
        if (query) return false;
        _context.Policies.Update(Policies);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
    public async Task<bool> DeletePolicies(PoliciesEntity Policies, CancellationToken cancellationToken)
    {
        var query = await _context.Policies.AsNoTracking().Where(x => x.Id == Policies.Id).FirstOrDefaultAsync(cancellationToken);
        if (query == null) return false;
        _context.Policies.Update(Policies);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
    public async Task<int> GetCountPolicies(DateTime date, CancellationToken cancellationToken)
    {
        return await _context.Policies.AsNoTracking().Where(x => x.CreatedAt.Date == date.Date && !x.IsDeleted).CountAsync(cancellationToken);
    }
    public async Task<bool> HasActivePoliciesByCustomerId(Guid customerId, CancellationToken cancellationToken)
    {
        return await _context.Policies.AsNoTracking().AnyAsync(p => p.CustomerId == customerId
            && !p.IsDeleted
            && p.Status == StatusTypeEnum.Active, cancellationToken);
    }
    public async Task<string> GeneratePolicyNumberAsync(CancellationToken ct)
    {
        var dateKey = DateOnly.FromDateTime(_time.GetUtcNow().UtcDateTime).ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

        await using var tx = await _context.Database.BeginTransactionAsync(ct);

        var counter = _context.Database.IsSqlServer()
            ? await _context.PolicyDailyCounters
                .FromSqlInterpolated($"SELECT * FROM PolicyDailyCounters WITH (UPDLOCK, ROWLOCK) WHERE DateKey = {dateKey}")
                .SingleOrDefaultAsync(ct)
            : await _context.PolicyDailyCounters
                .SingleOrDefaultAsync(x => x.DateKey == dateKey, ct);

        if (counter == null)
        {
            counter = new PolicyDailyCounter { DateKey = dateKey, LastNumber = 1 };
            _context.PolicyDailyCounters.Add(counter);
        }
        else
        {
            counter.LastNumber++;
        }

        await _context.SaveChangesAsync(ct);

        var number = $"POL-{dateKey}-{counter.LastNumber:0000}";
        await tx.CommitAsync(ct);
        return number;
    }
}