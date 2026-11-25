using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Domain.Entities;

public class PoliciesEntity
{
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = null!;//ระบบ generate อัตโนมัติ รูปแบบ POL-YYYYMMDD-XXXX (running number ต่อวัน), unique
    public Guid CustomerId { get; set; } // Required, ต้องเป็นลูกค้าที่มีอยู่และไม่ถูกลบ
    public ProductTypeEnum ProductType { get; set; }
    public decimal SumInsured { get; set; } // > 0
    public decimal Premium { get; set; } // > 0 และ ≤ sumInsured
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; } // ต้อง > startDate และระยะคุ้มครองไม่เกิน 1 ปี (ยกเว้น Life ไม่เกิน 30 ปี)
    public StatusTypeEnum Status { get; set; }
    public string? CancelReason { get; set; } // Required เมื่อ status = Cancelled
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();// concurrency token + Optimistic concurrency (Level 2)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;

}
