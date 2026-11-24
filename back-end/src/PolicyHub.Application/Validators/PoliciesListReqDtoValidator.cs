using FluentValidation;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Domain.Enums;

public class PoliciesListReqDtoValidator : AbstractValidator<PoliciesListReqDto>
{
    public PoliciesListReqDtoValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).When(x => x.Page != 0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).When(x => x.PageSize != 0);

    }
}