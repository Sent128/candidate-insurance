using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Application.Dtos.Policies;

namespace back_end.src.PolicyHub.Domain.Interfaces;

public interface IPoliciesRepository
{
    Task<PoliciesEntity?> CreatePolicies(PoliciesEntity Policies, CancellationToken cancellationToken);
    Task<(IReadOnlyList<PoliciesEntity> items, int totalCount)> GetListPolicies(PoliciesListReqDto filter, CancellationToken cancellationToken);
    Task<PoliciesEntity?> GetPoliciesById(Guid id, CancellationToken cancellationToken);
    Task<bool> UpdatePolicies(PoliciesEntity Policies, CancellationToken cancellationToken);
    Task<bool> DeletePolicies(PoliciesEntity Policies, CancellationToken cancellationToken);
    Task<int> GetCountPolicies(DateTime date, CancellationToken cancellationToken);
    Task<bool> HasActivePoliciesByCustomerId(Guid customerId, CancellationToken cancellationToken);
    Task<string> GeneratePolicyNumberAsync(CancellationToken cancellationToken);
}