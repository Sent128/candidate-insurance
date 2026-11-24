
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

namespace back_end.src.PolicyHub.Application.Services

{
    public class PoliciesService : IPoliciesService
    {
        private readonly IPoliciesRepository _PoliciesRepository;
        private readonly ICustomerRepository _customerRepository;
        public PoliciesService(IPoliciesRepository PoliciesRepository, ICustomerRepository customerRepository)
        {
            _PoliciesRepository = PoliciesRepository;
            _customerRepository = customerRepository;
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
            SumInsured = m.SumInsured,
            Premium = m.Premium,
        };
        private async Task<string> GenerateRunningNumber(CancellationToken cancellationToken)// running number ต่อวัน
        {
            var count = await _PoliciesRepository.GetCountPolicies(DateTime.Now.Date, cancellationToken);
            return (count + 1).ToString("D4");
        }
        private async Task<string> GeneratePolicyNumber(CancellationToken cancellationToken)
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            var running = await GenerateRunningNumber(cancellationToken);
            return $"POL-{date}-{running}";
        }
        private static int CalculateAge(DateOnly dob, DateOnly atDate)
        {
            var age = atDate.Year - dob.Year;
            if (atDate < dob.AddYears(age)) age--;
            return age;
        }
        private static void ValidateCoveragePeriod(ProductTypeEnum productType, DateTime startDate, DateTime endDate)
        {
            TimeSpan diff = endDate - startDate;
            TimeSpan expectedSpan = productType == ProductTypeEnum.Life ? TimeSpan.FromDays(30 * 365.25) : TimeSpan.FromDays(365);

            // ใช้ diff.TotalDays แทน diff.Days เพื่อให้รองรับจำนวนวันไม่เต็มปีได้ (เช่น Travel 7 วัน)
            if (Math.Abs(diff.TotalDays - expectedSpan.TotalDays) > 1) // 1 วันเผื่อความคลาดเคลื่อนเล็กน้อย
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["endDate"] = [$"Invalid policy duration for {productType}. Expected: {expectedSpan.TotalDays} days."]
                });
            }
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
            var cus = await _customerRepository.GetCustomerById(Policies.CustomerId, cancellationToken);
            if (cus == null) throw new NotFoundException("Customer not found");
            if (Policies.SumInsured < 0) throw new BadRequestReqException(new Dictionary<string, string[]> { ["sumInsured"] = ["SumInsured cannot be negative"] });
            if (Policies.SumInsured <= 0)
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["sumInsured"] = ["SumInsured must be greater than 0."]
                });
            }
            if (Policies.Premium <= 0 || Policies.Premium > Policies.SumInsured)
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["premium"] = ["Premium must be > 0 and <= sumInsured."]
                });
            }
            var poli = MapToEntity(Policies);
            poli.PolicyNumber = await GeneratePolicyNumber(cancellationToken);
            poli.Status = StatusTypeEnum.Draft;
            var res = await _PoliciesRepository.CreatePolicies(poli, cancellationToken);
            if (res == null) return new PoliciesResDto();
            var policies = await _PoliciesRepository.GetPoliciesById(res.Id, cancellationToken);
            return policies == null ? new PoliciesResDto() : MapToDetailDto(policies);
        }

        public async Task<PoliciesResDto> GetPoliciesById(Guid id, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken) ?? throw new NotFoundException("Policies not found");
            return MapToDetailDto(Policies);
        }
        public async Task<PoliciesResDto> UpdatePolicies(Guid id, PoliciesReqDto Policies, CancellationToken cancellationToken)
        {
            var poli = await _PoliciesRepository.GetPoliciesById(id, cancellationToken);
            if (poli?.IsDeleted != false)
            {
                throw new NotFoundException("Policies not found");
            }
            if (poli.Status != StatusTypeEnum.Draft)
            {
                throw new ConflictException("Invalid policy state transition.");
            }
            poli.CustomerId = Policies.CustomerId;
            poli.ProductType = Policies.ProductType;
            poli.Premium = Policies.Premium;
            var result = await _PoliciesRepository.UpdatePolicies(poli, cancellationToken);
            return result ? MapToDetailDto(poli) : throw new Exception("Internal server error");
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
                throw new ConflictException("Invalid policy state transition.");
            }
            Policies.IsDeleted = true;
            await _PoliciesRepository.DeletePolicies(Policies, cancellationToken);
            return true;
        }
        public async Task<bool> ActivatePoliciesById(Guid id, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken) ?? throw new NotFoundException("Policy not found.");
            if (Policies.Status != StatusTypeEnum.Draft)
            {
                throw new ConflictException("Invalid policy state transition.");
            }
            var cus = await _customerRepository.GetCustomerById(Policies.CustomerId, cancellationToken) ?? throw new NotFoundException("Customer not found.");
            if (Policies.SumInsured < 0)
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["sumInsured"] = ["SumInsured cannot be negative."]
                });
            }
            if (Policies.Premium < 0 && Policies.Premium <= Policies.SumInsured)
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
            return await _PoliciesRepository.UpdatePolicies(Policies, cancellationToken);
        }
        public async Task<bool> CancelPoliciesById(Guid id, PoliciesCancleReqDto policiesCancleReqDto, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken) ?? throw new NotFoundException("Policy not found.");
            if (Policies.IsDeleted)
                throw new NotFoundException("Policy not found.");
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
            await _PoliciesRepository.UpdatePolicies(Policies, cancellationToken);
            return true;
        }
    }
}