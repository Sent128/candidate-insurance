using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Application.Validators;
using back_end.src.PolicyHub.Domain.Enums;
using FluentAssertions;

namespace PolicyHub.UnitTests.Validators;

public class PoliciesReqDtoValidatorTests
{
    private readonly PoliciesReqDtoValidator _validator = new();

    [Fact]
    public void Validate_ValidRequest_ShouldPass()
    {
        var result = _validator.Validate(ValidRequest());

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_PremiumZero_ShouldFail()
    {
        var req = ValidRequest();
        req.Premium = 0;

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Premium");
    }

    [Fact]
    public void Validate_PremiumGreaterThanSumInsured_ShouldFail()
    {
        var req = ValidRequest();
        req.Premium = 2000;
        req.SumInsured = 1000;

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Premium");
    }

    [Fact]
    public void Validate_EndDateNotAfterStartDate_ShouldFail()
    {
        var req = ValidRequest();
        req.StartDate = new DateTime(2026, 1, 10);
        req.EndDate = new DateTime(2026, 1, 10);

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EndDate");
    }

    [Fact]
    public void Validate_NonLifeCoverageMoreThanOneYear_ShouldFail()
    {
        var req = ValidRequest();
        req.ProductType = ProductTypeEnum.Health;
        req.StartDate = new DateTime(2026, 1, 1);
        req.EndDate = new DateTime(2027, 1, 2); // > 1 year

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EndDate");
    }

    [Fact]
    public void Validate_LifeCoverageMoreThan30Years_ShouldFail()
    {
        var req = ValidRequest();
        req.ProductType = ProductTypeEnum.Life;
        req.StartDate = new DateTime(2026, 1, 1);
        req.EndDate = new DateTime(2056, 1, 2); // > 30 years

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EndDate");
    }

    [Fact]
    public void Validate_LifeCoverageExactly30Years_ShouldPass()
    {
        var req = ValidRequest();
        req.ProductType = ProductTypeEnum.Life;
        req.StartDate = new DateTime(2026, 1, 1);
        req.EndDate = new DateTime(2056, 1, 1);

        var result = _validator.Validate(req);

        result.IsValid.Should().BeTrue();
    }

    private static PoliciesReqDto ValidRequest() => new()
    {
        CustomerId = Guid.NewGuid(),
        ProductType = ProductTypeEnum.Health,
        StartDate = new DateTime(2026, 1, 1),
        EndDate = new DateTime(2026, 12, 31),
        SumInsured = 100000m,
        Premium = 1000m
    };
}
