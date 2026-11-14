using back_end.src.PolicyHub.Application.Dtos;
using back_end.src.PolicyHub.Domain.Entities;

namespace back_end.src.PolicyHub.Application.Interfaces;

public interface ICustomerService
{
    CustomerEntity CreateCustomer(CustomerReqDto customer);
}