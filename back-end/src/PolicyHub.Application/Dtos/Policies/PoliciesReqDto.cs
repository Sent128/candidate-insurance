using System.ComponentModel.DataAnnotations;
using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Application.Dtos.Policies;

public class PoliciesReqDto
{
    [Required]
    public Guid CustomerId { get; set; } // ต้องเป็นลูกค้าที่มีอยู่และไม่ถูกลบ
    [Required]
    public ProductTypeEnum ProductType { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
    [Required]
    public decimal SumInsured { get; set; } //> 0
    [Required]
    public decimal Premium { get; set; } //> 0 และ <= sumInsured
}

