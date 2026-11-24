using System.Diagnostics;

namespace back_end.src.Helper;

public class ProblemDetails
{
    public string? Type { get; set; }
    public string? Title { get; set; }
    public int Status { get; set; }
    public string? Detail { get; set; }
    public string? Instance { get; set; }
    public string? TraceId { get; set; }
    public IDictionary<string, string[]>? Errors { get; set; }
};
public static class ProblemDetailsFactoryHelper
{
    public static ProblemDetails Create(HttpContext ctx, int status, string title, string type,
            string? detail = null, IDictionary<string, string[]>? errors = null)
    {
        var pd = new ProblemDetails
        {
            Status = status,
            Title = title,
            Type = type,
            Detail = detail,
            Instance = ctx.Request.Path,
            TraceId = Activity.Current?.Id ?? ctx.TraceIdentifier,
            Errors = errors,
        };
        return pd;
    }
}