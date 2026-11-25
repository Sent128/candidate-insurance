
using back_end.src.PolicyHub.Application.Interfaces;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Domain.Enums;
using System.Net;
using back_end.src.PolicyHub.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace back_end.src.PolicyHub.Application.Services

{
    public class PoliciesService : IPoliciesService
    {
        private readonly TimeProvider _time;
        private DateTime Today() => _time.GetUtcNow().UtcDateTime;
        private readonly IPoliciesRepository _PoliciesRepository;
        private readonly ICustomerRepository _customerRepository;
        public PoliciesService(
            IPoliciesRepository PoliciesRepository,
            ICustomerRepository customerRepository,
            TimeProvider time
            )
        {
            _PoliciesRepository = PoliciesRepository;
            _customerRepository = customerRepository;
            _time = time;
        }

        private static PoliciesResDto MapToDetailDto(PoliciesEntity m) => new()
        {
            Id = m.Id,
            CustomerId = m.CustomerId,
            PolicyNumber = m.PolicyNumber,
            ProductType = m.ProductType,
            StartDate = m.StartDate,
            EndDate = m.EndDate,
            Status = m.Status,
            Premium = m.Premium,
        };
        private static PoliciesEntity MapToEntity(PoliciesReqDto m) => new()
        {
            CustomerId = m.CustomerId,
            ProductType = m.ProductType,
            StartDate = m.StartDate,
            EndDate = m.EndDate,
            SumInsured = m.SumInsured,
            Premium = m.Premium,
        };
        private static int CalculateAge(DateOnly dob, DateOnly atDate)
        {
            var age = atDate.Year - dob.Year;
            if (atDate < dob.AddYears(age)) age--;
            return age;
        }
        private static void ValidateCoveragePeriod(ProductTypeEnum productType, DateTime startDate, DateTime endDate)
        {
            if (endDate <= startDate) throw new ValidationAppException("Validation failed", new Dictionary<string, string[]> { ["endDate"] = ["EndDate must be greater than StartDate"] });
            var maxEndDate = productType == ProductTypeEnum.Life
                ? startDate.AddYears(30)
                : startDate.AddYears(1);
            if (endDate > maxEndDate)
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["endDate"] = [
                productType == ProductTypeEnum.Life
                    ? "Life policy coverage must not exceed 30 years."
                    : "Policy coverage must not exceed 1 year."
                    ]
                });
            }
        }
        private static void ValidatePolicyBusinessRules(PoliciesReqDto req, CustomerEntity customer)
        {
            var errors = new Dictionary<string, string[]>();

            if (req.SumInsured <= 0)
                errors["sumInsured"] = new[] { "SumInsured must be greater than 0." };

            if (req.Premium <= 0 || req.Premium > req.SumInsured)
                errors["premium"] = new[] { "Premium must be > 0 and <= sumInsured." };

            if (req.EndDate <= req.StartDate)
                errors["endDate"] = new[] { "EndDate must be greater than StartDate." };

            var maxEnd = req.ProductType == ProductTypeEnum.Life ? req.StartDate.AddYears(30) : req.StartDate.AddYears(1);
            if (req.EndDate > maxEnd)
                errors["endDate"] = new[] {
            req.ProductType == ProductTypeEnum.Life
                ? "Life policy coverage must not exceed 30 years."
                : "Policy coverage must not exceed 1 year."
        };

            var age = CalculateAge(customer.DateOfBirth, DateOnly.FromDateTime(req.StartDate.Date));
            var (minAge, maxAge) = req.ProductType == ProductTypeEnum.Travel ? (1, 80) : (18, 70);
            if (age < minAge || age > maxAge)
                errors["dateOfBirth"] = new[] { $"Age at startDate must be between {minAge} and {maxAge}." };

            if (errors.Count > 0)
                throw new ValidationAppException("Validation failed", errors);
        }
        private static bool IsUniquePolicyNumberViolation(DbUpdateException ex)
        {
            if (ex.InnerException is not SqlException sqlEx)
                return false;

            // 2601 = duplicate key (unique index), 2627 = unique constraint violation
            if (sqlEx.Number is not (2601 or 2627))
                return false;

            // กันจับผิดกรณี unique อื่น (เช่น Email/NationalId)
            return sqlEx.Message.Contains("PolicyNumber", StringComparison.OrdinalIgnoreCase)
                || sqlEx.Message.Contains("IX_Policies_PolicyNumber", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<ListResponseDto<PoliciesResDto>> GetListPolicies(PoliciesListReqDto filter, CancellationToken cancellationToken)
        {
            int page = filter.Page <= 0 ? 1 : filter.Page;
            int pageSize = filter.PageSize <= 0 ? 20 : filter.PageSize;

            var (items, totalCount) = await _PoliciesRepository.GetListPolicies(filter, cancellationToken);
            var pagedResponse = new ListResponseDto<PoliciesResDto>
            {
                PageSize = pageSize,
                Page = page,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = items.Select(MapToDetailDto).ToList()
            };

            return pagedResponse;
        }
        public async Task<PoliciesResDto?> CreatePolicies(PoliciesReqDto Policies, CancellationToken cancellationToken)
        {
            var cus = await _customerRepository.GetCustomerById(Policies.CustomerId, cancellationToken) ?? throw new NotFoundException("Customer not found");
            ValidatePolicyBusinessRules(Policies, cus);
            ValidateCoveragePeriod(Policies.ProductType, Policies.StartDate, Policies.EndDate);
            var poli = MapToEntity(Policies);
            for (var attempt = 0; attempt < 3; attempt++)
            {
                poli.PolicyNumber = await _PoliciesRepository.GeneratePolicyNumberAsync(cancellationToken);
                try
                {
                    poli.Status = StatusTypeEnum.Draft;
                    var res = await _PoliciesRepository.CreatePolicies(poli, cancellationToken) ?? throw new Exception("Internal server error");
                    var policies = await _PoliciesRepository.GetPoliciesById(res.Id, cancellationToken);
                    return policies == null ? throw new Exception("Internal server error") : MapToDetailDto(policies);
                }
                catch (DbUpdateException ex) when (IsUniquePolicyNumberViolation(ex) && attempt < 2)
                {
                    // retry
                }
            }
            throw new ConflictException("Unable to generate unique policy number.");

        }

        public async Task<PoliciesResDto> GetPoliciesById(Guid id, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken) ?? throw new NotFoundException("Policies not found");
            return MapToDetailDto(Policies);
        }
        public async Task<PoliciesResDto> UpdatePolicies(Guid id, PoliciesReqDto Policies, CancellationToken cancellationToken)
        {
            var poli = await _PoliciesRepository.GetPoliciesById(id, cancellationToken)
            ?? throw new NotFoundException("Policies not found");
            if (poli.Status != StatusTypeEnum.Draft)
            {
                throw new ConflictException("Only Draft policy can be updated.");
            }
            var cus = await _customerRepository.GetCustomerById(Policies.CustomerId, cancellationToken) ?? throw new NotFoundException("Customer not found");
            ValidatePolicyBusinessRules(Policies, cus);
            ValidateCoveragePeriod(Policies.ProductType, Policies.StartDate, Policies.EndDate);
            poli.CustomerId = Policies.CustomerId;
            poli.ProductType = Policies.ProductType;
            poli.Premium = Policies.Premium;
            poli.SumInsured = Policies.SumInsured;
            poli.StartDate = Policies.StartDate;
            poli.EndDate = Policies.EndDate;
            var result = await _PoliciesRepository.UpdatePolicies(poli, cancellationToken);
            if (!result) throw new Exception("Failed to update policy.");
            return MapToDetailDto(poli);
        }
        public async Task<bool> DeletePoliciesById(Guid id, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken);
            if (Policies == null)
            {
                throw new NotFoundException("Policies not found");
            }
            if (Policies.Status != StatusTypeEnum.Draft)
            {
                throw new ConflictException("Only Draft policy can be deleted.");
            }
            Policies.IsDeleted = true;
            await _PoliciesRepository.DeletePolicies(Policies, cancellationToken);
            return true;
        }
        public async Task<PoliciesResDto> ActivatePoliciesById(Guid id, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken)
            ?? throw new NotFoundException("Policy not found.");
            if (Policies.Status != StatusTypeEnum.Draft)
            {
                throw new ConflictException("Only Draft policy can be activated.");
            }
            var cus = await _customerRepository.GetCustomerById(Policies.CustomerId, cancellationToken) ?? throw new NotFoundException("Customer not found.");
            if (Policies.SumInsured < 0)
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["sumInsured"] = ["SumInsured cannot be negative."]
                });
            }
            if (Policies.Premium <= 0 || Policies.Premium > Policies.SumInsured)
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["premium"] = ["Premium must be > 0 and <= sumInsured."]
                });
            }
            var startDate = Policies.StartDate;
            var age = CalculateAge(cus.DateOfBirth, DateOnly.FromDateTime(startDate.Date));
            var (minAge, maxAge) = Policies.ProductType == ProductTypeEnum.Travel ? (1, 80) : (18, 70);
            if (age < minAge || age > maxAge)
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["dateOfBirth"] = [$"Age at startDate must be between {minAge} and {maxAge}."]
                });
            }

            ValidateCoveragePeriod(Policies.ProductType, Policies.StartDate, Policies.EndDate);

            Policies.Status = StatusTypeEnum.Active;
            var res = await _PoliciesRepository.UpdatePolicies(Policies, cancellationToken);
            if (!res) throw new Exception("Failed to activate policy.");
            return MapToDetailDto(Policies);
        }
        public async Task<PoliciesResDto> CancelPoliciesById(Guid id, PoliciesCancleReqDto policiesCancleReqDto, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken) ?? throw new NotFoundException("Policy not found.");
            if (string.IsNullOrWhiteSpace(policiesCancleReqDto.Reason))
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["reason"] = ["Cancel reason is required."]
                });
            }
            var canCancel = Policies.Status == StatusTypeEnum.Draft || Policies.Status == StatusTypeEnum.Active;
            if (!canCancel)
            {
                throw new ConflictException("Invalid policy state transition.", new Dictionary<string, string[]>
                {
                    ["status"] = ["Only Draft or Active policy can be cancelled."]
                });
            }
            Policies.Status = StatusTypeEnum.Cancelled;
            Policies.CancelReason = policiesCancleReqDto.Reason;
            var res = await _PoliciesRepository.UpdatePolicies(Policies, cancellationToken);
            if (!res) throw new Exception("Failed to cancel policy.");
            return MapToDetailDto(Policies);
        }
    }
}