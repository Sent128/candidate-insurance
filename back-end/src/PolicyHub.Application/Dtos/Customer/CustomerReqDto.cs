using System.ComponentModel.DataAnnotations;

namespace back_end.src.PolicyHub.Application.Dtos.Customer;

public class CustomerReqDto
{
    [Required]
    [StringLength(13)]
    public string NationalId { get; set; } = null!; // ตัวเลข 13 หลัก + ผ่าน checksum บัตรประชาชนไทย, unique
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = null!;
    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = null!;
    [Required]
    public DateOnly DateOfBirth { get; set; } // ต้องไม่เป็นวันในอนาคต
    [Required]
    [StringLength(200)]
    public string Email { get; set; } = null!; // รูปแบบ email ถูกต้อง, unique
    [StringLength(20)]
    public string? Phone { get; set; } // ตัวเลข 9–10 หลัก

}
