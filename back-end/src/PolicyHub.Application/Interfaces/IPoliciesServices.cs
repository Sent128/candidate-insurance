using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Application.Dtos.Base;
using System.Net;

namespace back_end.src.PolicyHub.Application.Interfaces;

public interface IPoliciesService
{
    Task<ListResponseDto<PoliciesResDto>> GetListPolicies(PoliciesListReqDto filter, CancellationToken cancellationToken);
    Task<PoliciesResDto?> CreatePolicies(PoliciesReqDto Policies, CancellationToken cancellationToken);
    Task<PoliciesResDto> GetPoliciesById(Guid id, CancellationToken cancellationToken);
    Task<HttpStatusCode> UpdatePolicies(Guid id, PoliciesReqDto Policies, CancellationToken cancellationToken);
    Task<HttpStatusCode> DeletePoliciesById(Guid id, CancellationToken cancellationToken);
    Task<bool> ActivatePoliciesById(Guid id, CancellationToken cancellationToken);
    Task<bool> CancelPoliciesById(Guid id, PoliciesCancleReqDto policiesCancleReqDto, CancellationToken cancellationToken);
}