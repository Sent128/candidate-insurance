using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Dtos.Base;
using System.Net;

namespace back_end.src.PolicyHub.Application.Interfaces;

public interface ICustomerService
{
    Task<ListResponseDto<CustomerResDto>> GetListCustomer(ListFilterReqDto filter, CancellationToken cancellationToken);
    Task<CustomerResDto?> CreateCustomer(CustomerReqDto customer, CancellationToken cancellationToken);
    Task<CustomerResDto> GetCustomerById(Guid id, CancellationToken cancellationToken);
    Task<CustomerResDto> UpdateCustomer(Guid id, CustomerReqDto customer, CancellationToken cancellationToken);
    Task DeleteCustomerById(Guid id, CancellationToken cancellationToken);
}