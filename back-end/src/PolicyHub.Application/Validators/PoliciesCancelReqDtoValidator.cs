using FluentValidation;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Domain.Enums;

public class PoliciesCancelReqDtoValidator : AbstractValidator<PoliciesCancleReqDto>
{
    public PoliciesCancelReqDtoValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Cancel reason is required.")
            .MaximumLength(500);
    }
}