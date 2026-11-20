using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace back_end.src.PolicyHub.Application.Dtos.Base;

public class ListResponseDto<T>
{
  [JsonProperty(PropertyName = "items")]
  public List<T> Items { get; set; } = default!;
  [JsonProperty(PropertyName = "page")]
  public int Page { get; set; } = default!;
  [JsonProperty(PropertyName = "pageSize")]
  public int PageSize { get; set; } = default!;
  [JsonProperty(PropertyName = "totalItems")]
  public int TotalItems { get; set; } = default!;
  [JsonProperty(PropertyName = "totalPages")]
  public int TotalPages { get; set; } = default!;
}