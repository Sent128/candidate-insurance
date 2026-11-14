using back_end.src.PolicyHub.Application.Dtos;
using back_end.src.PolicyHub.Domain.Entities;

namespace back_end.src.PolicyHub.Domain.Interfaces;

public interface ICustomerRepository
{
    CustomerEntity CreateCustomer(CustomerEntity customer);
}