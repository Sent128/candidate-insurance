using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace back_end.src.PolicyHub.Application.Dtos.Base;

public class ListFilterReqDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
}
