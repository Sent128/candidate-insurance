using System.ComponentModel.DataAnnotations;

namespace back_end.src.PolicyHub.Application.Dtos.Customer;

public class CustomerResDto
{
    public Guid Id { get; set; }
    public string NationalId { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
