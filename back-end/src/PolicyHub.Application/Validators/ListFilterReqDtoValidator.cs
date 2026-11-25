using FluentValidation;
using back_end.src.PolicyHub.Application.Dtos.Base;

namespace back_end.src.PolicyHub.Application.Validators;

public class ListFilterReqDtoValidator : AbstractValidator<ListFilterReqDto>
{
    public ListFilterReqDtoValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).When(x => x.Page != 0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).When(x => x.PageSize != 0);

    }
}