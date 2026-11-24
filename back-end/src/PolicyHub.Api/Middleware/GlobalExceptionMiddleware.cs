using back_end.src.Helper;
using back_end.src.PolicyHub.Domain.Exceptions;

namespace back_end.src.PolicyHub.Api.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BadRequestReqException ex)
        {
            await WriteProblem(context, 400, "Bad Request", "https://example.com/errors/bad-request", ex.Message, ex.Errors);
        }
        catch (ValidationAppException ex)
        {
            await WriteProblem(context, 400, "Validation failed", "https://example.com/errors/validation",
                "One or more validation errors occurred.", ex.Errors);
        }
        catch (NotFoundException ex)
        {
            await WriteProblem(context, 404, "Not Found", "https://example.com/errors/not-found", ex.Message);
        }
        catch (ConflictException ex) // รวม duplicate / invalid state / active policy block
        {
            await WriteProblem(context, 409, "Conflict", "https://example.com/errors/conflict", ex.Message, ex.Errors);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled error");
            await WriteProblem(context, 500, "Internal Server Error",
                "https://example.com/errors/internal-server-error",
                "An unexpected error occurred."); // ห้ามคืน stack trace ใน production
        }
    }

    private static async Task WriteProblem(HttpContext ctx, int status, string title, string type,
        string? detail, IDictionary<string, string[]>? errors = null)
    {
        if (ctx.Response.HasStarted) return;
        ctx.Response.ContentType = "application/problem+json";
        ctx.Response.StatusCode = status;
        var pd = ProblemDetailsFactoryHelper.Create(ctx, status, title, type, detail, errors);
        await ctx.Response.WriteAsJsonAsync(pd);
    }
}