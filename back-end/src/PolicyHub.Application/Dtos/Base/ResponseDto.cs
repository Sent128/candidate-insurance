using System.ComponentModel.DataAnnotations;
using System.Net;
using Newtonsoft.Json;

namespace back_end.src.PolicyHub.Application.Dtos.Base;

public class ResponseDto<T>
{
    [JsonProperty(PropertyName = "data")]
    public T? Data { get; set; }
    [JsonProperty(PropertyName = "type")]
    public string Type { get; set; } = default!;
    [JsonProperty(PropertyName = "title")]
    public string Title { get; set; } = default!;
    [JsonProperty(PropertyName = "status")]// 200, 201 (+ Location header), 204, 400, 401, 403, 404, 409, 500
    public HttpStatusCode StatusCode { get; set; } = default!;
    [JsonProperty(PropertyName = "errors")]
    public string? Errors { get; set; }
    [JsonProperty(PropertyName = "traceId")]
    public string? TraceId { get; set; }
}