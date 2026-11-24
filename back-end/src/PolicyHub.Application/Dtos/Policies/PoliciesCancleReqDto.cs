using System.ComponentModel.DataAnnotations;
using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Application.Dtos.Policies;

public class PoliciesCancleReqDto
{
    [Required]
    public string Reason { get; set; } = string.Empty;
}

