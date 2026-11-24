
using back_end.src.PolicyHub.Application.Interfaces;
using back_end.src.PolicyHub.Domain.Interfaces;
using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Domain.Enums;
using System.Net;
using back_end.src.PolicyHub.Domain.Exceptions;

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
            if (Policies.Premium < 0 && Policies.Premium <= Policies.SumInsured) throw new BadRequestReqException(new Dictionary<string, string[]> { ["premium"] = ["Premium cannot be negative or greater than SumInsured"] });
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
        public async Task<HttpStatusCode> UpdatePolicies(Guid id, PoliciesReqDto Policies, CancellationToken cancellationToken)
        {
            var poli = await _PoliciesRepository.GetPoliciesById(id, cancellationToken);
            if (poli?.IsDeleted != false)
            {
                return HttpStatusCode.NotFound;
            }
            if (poli.Status != StatusTypeEnum.Draft)
            {
                return HttpStatusCode.Conflict;
            }
            poli.CustomerId = Policies.CustomerId;
            poli.ProductType = Policies.ProductType;
            poli.Premium = Policies.Premium;
            var result = await _PoliciesRepository.UpdatePolicies(poli, cancellationToken);
            return result ? HttpStatusCode.OK : HttpStatusCode.InternalServerError;
        }
        public async Task<HttpStatusCode> DeletePoliciesById(Guid id, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken);
            if (Policies == null)
            {
                return HttpStatusCode.NotFound;
            }
            if (Policies.Status != StatusTypeEnum.Draft)
            {
                return HttpStatusCode.Conflict;
            }
            Policies.IsDeleted = true;
            await _PoliciesRepository.DeletePolicies(Policies, cancellationToken);
            return HttpStatusCode.NoContent;
        }
        public async Task<bool> ActivatePoliciesById(Guid id, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken);
            if (Policies?.IsDeleted != false || Policies.Status != StatusTypeEnum.Draft)
            {
                return false;
            }
            var cus = await _customerRepository.GetCustomerById(Policies.CustomerId, cancellationToken);
            if (cus == null) throw new NotFoundException("Customer not found");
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
            var now = DateOnly.FromDateTime(DateTime.UtcNow);
            var startDate = Policies.StartDate;
            var age = now.Year - cus.DateOfBirth.Year;
            if (now.Month < cus.DateOfBirth.Month || (now.Month == cus.DateOfBirth.Month && now.Day < cus.DateOfBirth.Day)) age--;
            var minAge = Policies.ProductType == ProductTypeEnum.Travel ? 1 : 18;
            var maxAge = Policies.ProductType == ProductTypeEnum.Travel ? 80 : 70;
            if (!(age >= minAge && age <= maxAge))
            {
                throw new ValidationAppException("Validation failed", new Dictionary<string, string[]>
                {
                    ["age"] = ["Age is out of range."]
                });
            }
            Policies.Status = StatusTypeEnum.Active;
            Policies.EndDate = startDate.AddYears(Policies.ProductType == ProductTypeEnum.Life ? 30 : 1).AddSeconds(-1);
            return await _PoliciesRepository.UpdatePolicies(Policies, cancellationToken);
        }
        public async Task<bool> CancelPoliciesById(Guid id, PoliciesCancleReqDto policiesCancleReqDto, CancellationToken cancellationToken)
        {
            var Policies = await _PoliciesRepository.GetPoliciesById(id, cancellationToken);
            if (Policies?.IsDeleted != false ||
            !(Policies.Status == StatusTypeEnum.Draft &&
            Policies.Status == StatusTypeEnum.Active) ||
            string.IsNullOrEmpty(policiesCancleReqDto.Reason))
            {
                return false;
            }
            Policies.Status = StatusTypeEnum.Cancelled;
            Policies.CancelReason = policiesCancleReqDto.Reason;
            return await _PoliciesRepository.UpdatePolicies(Policies, cancellationToken);
        }
    }
}