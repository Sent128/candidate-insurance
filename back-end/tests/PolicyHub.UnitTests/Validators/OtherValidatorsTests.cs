using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Application.Validators;
using FluentAssertions;

namespace PolicyHub.UnitTests.Validators;

public class OtherValidatorsTests
{
    [Fact]
    public void PoliciesCancelReqDtoValidator_EmptyReason_ShouldFail()
    {
        var validator = new PoliciesCancelReqDtoValidator();
        var result = validator.Validate(new PoliciesCancleReqDto { Reason = "" });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Reason");
    }

    [Fact]
    public void PoliciesCancelReqDtoValidator_ValidReason_ShouldPass()
    {
        var validator = new PoliciesCancelReqDtoValidator();
        var result = validator.Validate(new PoliciesCancleReqDto { Reason = "customer request" });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void PoliciesListReqDtoValidator_InvalidPage_ShouldFail()
    {
        var validator = new PoliciesListReqDtoValidator();
        var result = validator.Validate(new PoliciesListReqDto { Page = -1, PageSize = 20 });

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void PoliciesListReqDtoValidator_InvalidPageSize_ShouldFail()
    {
        var validator = new PoliciesListReqDtoValidator();
        var result = validator.Validate(new PoliciesListReqDto { Page = 1, PageSize = 101 });

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void PoliciesListReqDtoValidator_Valid_ShouldPass()
    {
        var validator = new PoliciesListReqDtoValidator();
        var result = validator.Validate(new PoliciesListReqDto { Page = 1, PageSize = 20 });

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ListFilterReqDtoValidator_InvalidPage_ShouldFail()
    {
        var validator = new ListFilterReqDtoValidator();
        var result = validator.Validate(new ListFilterReqDto { Page = -1, PageSize = 20 });

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ListFilterReqDtoValidator_InvalidPageSize_ShouldFail()
    {
        var validator = new ListFilterReqDtoValidator();
        var result = validator.Validate(new ListFilterReqDto { Page = 1, PageSize = 101 });

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ListFilterReqDtoValidator_Valid_ShouldPass()
    {
        var validator = new ListFilterReqDtoValidator();
        var result = validator.Validate(new ListFilterReqDto { Page = 1, PageSize = 20 });

        result.IsValid.Should().BeTrue();
    }
}
