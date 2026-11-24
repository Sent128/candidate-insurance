using System.ComponentModel.DataAnnotations;
using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Application.Dtos.Policies;

public class PoliciesListReqDto : ListFilterReqDto
{
    public Guid? CustomerId { get; set; } // ต้องเป็นลูกค้าที่มีอยู่และไม่ถูกลบ
    public ProductTypeEnum? ProductType { get; set; }
    public StatusTypeEnum? Status { get; set; }
}

