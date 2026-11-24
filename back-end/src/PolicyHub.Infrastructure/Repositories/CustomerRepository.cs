using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Infrastructure.Persistence;
using back_end.src.PolicyHub.Application.Dtos.Base;
using Microsoft.EntityFrameworkCore;
using back_end.src.Helper;

namespace back_end.src.PolicyHub.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly PolicyHubDbContext _context;

    public CustomerRepository(PolicyHubDbContext context)
    {
        _context = context;
    }
    public async Task<CustomerEntity?> CreateCustomer(CustomerEntity customer, CancellationToken cancellationToken)
    {
        var query = await _context.Customers.AsNoTracking().Where(x => !x.IsDeleted).Where(x => EF.Functions.Like(x.NationalId, customer.NationalId)).AnyAsync(cancellationToken);
        if (query) return null;
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return customer;
    }
    public async Task<(IReadOnlyList<CustomerEntity> items, int totalCount)> GetListCustomer(ListFilterReqDto filter, CancellationToken cancellationToken)
    {
        var query = _context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string keyword = filter.Search.Trim();
            string likePattern = $"%{EscapeLikePatternExtensions.EscapeLikePattern(keyword)}%";

            query = query.Where(x =>
                EF.Functions.Like(x.NationalId, likePattern) ||
                EF.Functions.Like(x.FirstName, likePattern) ||
                EF.Functions.Like(x.LastName, likePattern) ||
                EF.Functions.Like(x.Email, likePattern));
        }
        query = query.Where(x => !x.IsDeleted);
        query = query.OrderByDescending(x => x.Id);
        int totalCount = await query.CountAsync(cancellationToken);

        // ป้องกัน overflow และไม่ให้ skip เกิน total
        long skip = (long)(filter.Page - 1) * filter.PageSize;
        if (skip > totalCount)
        {
            return (Array.Empty<CustomerEntity>(), totalCount);
        }

        var items = await query
            .Skip((int)skip)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
    public Task<CustomerEntity?> GetCustomerById(Guid id, CancellationToken cancellationToken)
    {
        return _context.Customers.AsNoTracking().Where(x => !x.IsDeleted && x.Id == id).FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<bool> UpdateCustomer(CustomerEntity customer, CancellationToken cancellationToken)
    {
        var query = await _context.Customers.AsNoTracking().Where(x => !x.IsDeleted).Where(x => EF.Functions.Like(x.NationalId, customer.NationalId)).AnyAsync(cancellationToken);
        if (query) return false;
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
    public Task<bool> ExistsByNationalIdOrEmail(string nationalId, string email, CancellationToken cancellationToken)
    {
        return _context.Customers
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .AnyAsync(c => c.NationalId.Equals(nationalId, StringComparison.OrdinalIgnoreCase) || c.Email.Equals(email, StringComparison.OrdinalIgnoreCase), cancellationToken);
    }

}