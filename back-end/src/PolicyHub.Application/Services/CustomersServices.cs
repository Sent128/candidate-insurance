
using back_end.src.PolicyHub.Application.Dtos;
using back_end.src.PolicyHub.Application.Interfaces;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Domain.Entities;

namespace back_end.src.PolicyHub.Application.Services

{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public CustomerEntity CreateCustomer(CustomerReqDto customer)
        {
            var customerEntity = new CustomerEntity
            {
                NationalId = customer.NationalId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                DateOfBirth = customer.DateOfBirth,
                Email = customer.Email,
                Phone = customer.Phone
            };
            return _customerRepository.CreateCustomer(customerEntity);
        }
    }
}