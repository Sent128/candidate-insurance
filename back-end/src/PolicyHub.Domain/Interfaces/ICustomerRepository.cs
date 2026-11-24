using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Application.Dtos.Base;

namespace back_end.src.PolicyHub.Domain.Interfaces;

public interface ICustomerRepository
{
    Task<CustomerEntity?> CreateCustomer(CustomerEntity customer, CancellationToken cancellationToken);
    Task<(IReadOnlyList<CustomerEntity> items, int totalCount)> GetListCustomer(ListFilterReqDto filter, CancellationToken cancellationToken);
    Task<CustomerEntity?> GetCustomerById(Guid id, CancellationToken cancellationToken);
    Task<bool> UpdateCustomer(CustomerEntity customer, CancellationToken cancellationToken);
    Task<bool> ExistsByNationalIdOrEmail(string nationalId, string email, CancellationToken cancellationToken);
}