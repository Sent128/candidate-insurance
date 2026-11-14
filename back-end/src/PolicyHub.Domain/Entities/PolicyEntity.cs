namespace back_end.src.PolicyHub.Domain.Entities;

public class PolicyEntity
{
    public enum ProductTypeEnum { Life, Health, Motor, Travel }
    public enum StatusType { Draft, Active, Cancelled, Expired }
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = null!;//ระบบ generate อัตโนมัติ รูปแบบ POL-YYYYMMDD-XXXX (running number ต่อวัน), unique
    public string CustomerId { get; set; } = null!; // Required, ต้องเป็นลูกค้าที่มีอยู่และไม่ถูกลบ
    public ProductTypeEnum ProductType { get; set; }
    public decimal SumInsured { get; set; } // > 0
    public decimal Premium { get; set; } // > 0 และ ≤ sumInsured
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; } // ต้อง > startDate และระยะคุ้มครองไม่เกิน 1 ปี (ยกเว้น Life ไม่เกิน 30 ปี)
    public StatusType Status { get; set; }
    public string CancelReason { get; set; } = null!;// Required เมื่อ status = Cancelled
    public string RowVersion { get; set; } = null!;// concurrency token + Optimistic concurrency (Level 2)

}
