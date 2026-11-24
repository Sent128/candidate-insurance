
using back_end.src.PolicyHub.Application.Interfaces;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Dtos.Base;
using System.Net;
using back_end.src.PolicyHub.Domain.Exceptions;

namespace back_end.src.PolicyHub.Application.Services

{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPoliciesRepository _policiesRepository;
        public CustomerService(ICustomerRepository customerRepository, IPoliciesRepository policiesRepository)
        {
            _customerRepository = customerRepository;
            _policiesRepository = policiesRepository;
        }

        private static CustomerResDto MapToDetailDto(CustomerEntity m) => new()
        {
            Id = m.Id,
            NationalId = m.NationalId,
            FirstName = m.FirstName,
            LastName = m.LastName,
            DateOfBirth = m.DateOfBirth,
            Email = m.Email,
            Phone = m.Phone,
            CreatedAt = m.CreatedAt,
            UpdatedAt = m.UpdatedAt,
            IsDeleted = m.IsDeleted
        };
        private static CustomerEntity MapToEntity(CustomerReqDto m) => new()
        {
            NationalId = m.NationalId,
            FirstName = m.FirstName,
            LastName = m.LastName,
            DateOfBirth = m.DateOfBirth,
            Email = m.Email,
            Phone = m.Phone,
        };

        public async Task<ListResponseDto<CustomerResDto>> GetListCustomer(ListFilterReqDto filter, CancellationToken cancellationToken)
        {
            int page = filter.Page <= 0 ? 1 : filter.Page;
            int pageSize = filter.PageSize <= 0 ? 20 : filter.PageSize;

            var (items, totalCount) = await _customerRepository.GetListCustomer(filter, cancellationToken);
            var pagedResponse = new ListResponseDto<CustomerResDto>
            {
                PageSize = pageSize,
                Page = page,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = items.Select(MapToDetailDto).ToList()
            };

            return pagedResponse;
        }
        public async Task<CustomerResDto?> CreateCustomer(CustomerReqDto customer, CancellationToken cancellationToken)
        {
            var res = await _customerRepository.CreateCustomer(MapToEntity(customer), cancellationToken);
            return res == null ? new CustomerResDto() : MapToDetailDto(res);
        }

        public async Task<CustomerResDto> GetCustomerById(Guid id, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetCustomerById(id, cancellationToken) ?? throw new Exception("Customer not found");
            return MapToDetailDto(customer);
        }
        public async Task<CustomerResDto> UpdateCustomer(Guid id, CustomerReqDto customer, CancellationToken cancellationToken)
        {
            var cus = await _customerRepository.GetCustomerById(id, cancellationToken) ?? throw new NotFoundException("Customer not found");
            cus.NationalId = customer.NationalId;
            cus.FirstName = customer.FirstName;
            cus.LastName = customer.LastName;
            cus.DateOfBirth = customer.DateOfBirth;
            cus.Email = customer.Email;
            cus.Phone = customer.Phone;
            var result = await _customerRepository.UpdateCustomer(cus, cancellationToken);
            return result ? MapToDetailDto(cus) : throw new Exception("Update failed");
        }
        public async Task DeleteCustomerById(Guid id, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetCustomerById(id, cancellationToken) ?? throw new NotFoundException("Customer not found");
            var policies = await _policiesRepository.GetPoliciesByCustomerId(id, cancellationToken);
            if (policies.Count > 0)
            {
                throw new Exception("Customer has policies");
            }
            customer.IsDeleted = true;
            await _customerRepository.UpdateCustomer(customer, cancellationToken);
        }
    }
}