using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using back_end.src.PolicyHub.Domain.Exceptions;

namespace back_end.src.PolicyHub.Application.Validators;

public class FluentValidationActionFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _sp;
    public FluentValidationActionFilter(IServiceProvider sp) => _sp = sp;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var arg in context.ActionArguments.Values.Where(v => v is not null))
        {
            var argType = arg!.GetType();
            var validatorType = typeof(IValidator<>).MakeGenericType(argType);
            if (_sp.GetService(validatorType) is not IValidator validator) continue;

            var validationContext = new ValidationContext<object>(arg);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                var errors = result.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

                throw new ValidationAppException("Validation failed", errors);
            }
        }

        await next();
    }
}