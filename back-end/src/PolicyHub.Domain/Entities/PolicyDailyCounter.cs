namespace back_end.src.PolicyHub.Domain.Entities;

public class PolicyDailyCounter
{
    public string DateKey { get; set; } = null!; // yyyyMMdd
    public int LastNumber { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}