using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Infrastructure.Persistence;

namespace back_end.src.PolicyHub.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly PolicyHubDbContext _context;

    public CustomerRepository(PolicyHubDbContext context)
    {
        _context = context;
    }
    public CustomerEntity CreateCustomer(CustomerEntity customer)
    {
        throw new NotImplementedException();
    }
}