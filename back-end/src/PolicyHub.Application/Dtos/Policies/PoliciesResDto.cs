using System.ComponentModel.DataAnnotations;
using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Application.Dtos.Policies;

public class PoliciesResDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; } // ต้องเป็นลูกค้าที่มีอยู่และไม่ถูกลบ
    public string PolicyNumber { get; set; } = null!;
    public ProductTypeEnum ProductType { get; set; }
    public decimal SumInsured { get; set; } //> 0
    public decimal Premium { get; set; } //> 0 และ <= sumInsured
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; } //ต้อง > startDate และระยะคุ้มครองไม่เกิน 1 ปี(ยกเว้น Life ไม่เกิน 30 ปี)
    public StatusTypeEnum Status { get; set; }
    public string? CancelReason { get; set; } // Required เมื่อ status = Cancelled
    public byte[] RowVersion { get; set; } = Array.Empty<byte>(); // concurrency token	Optimistic concurrency (Level 2)

}
