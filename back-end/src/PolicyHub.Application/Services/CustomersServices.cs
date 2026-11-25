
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
            var exists = await _customerRepository.ExistsByNationalIdOrEmail(customer.NationalId, customer.Email, cancellationToken);
            if (exists)
            {
                throw new ConflictException("Customer already exists.", new Dictionary<string, string[]>
                {
                    ["nationalId"] = ["National ID or email already exists."]
                });
            }
            var res = await _customerRepository.CreateCustomer(MapToEntity((customer)), cancellationToken) ??
                throw new Exception("Failed to create customer.");
            return MapToDetailDto(res);
        }

        public async Task<CustomerResDto> GetCustomerById(Guid id, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetCustomerById(id, cancellationToken) ?? throw new NotFoundException("Customer not found");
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
            return await _customerRepository.UpdateCustomer(cus, cancellationToken) ? MapToDetailDto(cus) : throw new Exception("Update failed");
        }
        public async Task DeleteCustomerById(Guid id, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetCustomerById(id, cancellationToken) ?? throw new NotFoundException("Customer not found");
            var hasPolicies = await _policiesRepository.HasActivePoliciesByCustomerId(id, cancellationToken);
            if (hasPolicies)
            {
                throw new ConflictException("Cannot delete customer with active policies.",
                new Dictionary<string, string[]> { ["customerId"] = ["Customer has active policies."] });
            }
            customer.IsDeleted = true;
            var ok = await _customerRepository.UpdateCustomer(customer, cancellationToken);
            if (!ok) throw new Exception("Failed to delete customer.");

        }
    }
}