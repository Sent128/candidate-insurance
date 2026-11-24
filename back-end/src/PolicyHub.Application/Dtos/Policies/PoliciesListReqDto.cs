using System.ComponentModel.DataAnnotations;
using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Application.Dtos.Policies;

public class PoliciesListReqDto : ListFilterReqDto
{
    public Guid? CustomerId { get; set; } = null!;
    public ProductTypeEnum? ProductType { get; set; } = null!;
    public StatusTypeEnum? Status { get; set; } = null!;
}

