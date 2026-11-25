using FluentValidation;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Domain.Enums;

namespace back_end.src.PolicyHub.Application.Validators;

public class PoliciesReqDtoValidator : AbstractValidator<PoliciesReqDto>
{
    public PoliciesReqDtoValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();

        RuleFor(x => x.ProductType).IsInEnum();

        RuleFor(x => x.SumInsured)
            .GreaterThan(0).WithMessage("SumInsured must be greater than 0.");

        RuleFor(x => x.Premium)
            .GreaterThan(0).WithMessage("Premium must be greater than 0.")
            .LessThanOrEqualTo(x => x.SumInsured)
            .WithMessage("Premium must not exceed sumInsured.");

        RuleFor(x => x.StartDate).NotEmpty();

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be greater than StartDate.")
            .Must((req, endDate) => IsCoveragePeriodValid(req.ProductType, req.StartDate, endDate))
            .WithMessage("Coverage period exceeds allowed duration for product type.");
    }
    private static bool IsCoveragePeriodValid(ProductTypeEnum type, DateTime start, DateTime end)
    {
        if (end <= start) return false;
        var maxEnd = type == ProductTypeEnum.Life ? start.AddYears(30) : start.AddYears(1);
        return end <= maxEnd; // "ไม่เกิน 1 ปี / Life ไม่เกิน 30 ปี" (ตีความให้ชัดและคงเส้นคงวา)
    }
}