using FluentValidation;
using back_end.src.PolicyHub.Application.Dtos.Customer;

namespace back_end.src.PolicyHub.Application.Validators;

public class CustomerReqDtoValidator : AbstractValidator<CustomerReqDto>
{
    public CustomerReqDtoValidator()
    {
        RuleFor(x => x.NationalId)
            .NotEmpty()
            .Length(13).WithMessage("NationalId must be 13 digits.")
            .Matches(@"^\d{13}$").WithMessage("NationalId must contain only digits.")
            .Must(BeValidThaiNationalId).WithMessage("NationalId checksum is invalid.");

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.DateOfBirth).Must(d => d <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("DateOfBirth must not be in the future.");
        RuleFor(x => x.Phone).Matches(@"^\d{9,10}$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }

    public static bool BeValidThaiNationalId(string? id)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length != 13 || !id.All(char.IsDigit)) return false;
        var sum = 0;
        for (var i = 0; i < 12; i++) sum += (id[i] - '0') * (13 - i);
        var check = (11 - (sum % 11)) % 10;
        return check == (id[12] - '0');
    }
}