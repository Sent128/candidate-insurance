using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Validators;
using FluentAssertions;

namespace PolicyHub.UnitTests.Validators;

public class CustomerReqDtoValidatorTests
{
    private readonly CustomerReqDtoValidator _validator = new();

    [Theory]
    [InlineData("1234567890121", true)]  // checksum ถูก
    [InlineData("1234567890124", false)] // checksum ผิด
    [InlineData("123456789012", false)]  // ความยาวไม่ครบ
    [InlineData("123456789012A", false)] // มีตัวอักษร
    [InlineData("", false)]
    [InlineData(null, false)]
    public void BeValidThaiNationalId_ShouldReturnExpected(string? id, bool expected)
    {
        CustomerReqDtoValidator.BeValidThaiNationalId(id).Should().Be(expected);
    }

    [Fact]
    public void Validate_ValidRequest_ShouldPass()
    {
        var req = ValidRequest();

        var result = _validator.Validate(req);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_FutureDateOfBirth_ShouldFail()
    {
        var req = ValidRequest();
        req.DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "DateOfBirth");
    }

    [Fact]
    public void Validate_InvalidEmail_ShouldFail()
    {
        var req = ValidRequest();
        req.Email = "not-an-email";

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public void Validate_InvalidPhone_ShouldFail()
    {
        var req = ValidRequest();
        req.Phone = "123";

        var result = _validator.Validate(req);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Phone");
    }

    private static CustomerReqDto ValidRequest() => new()
    {
        NationalId = "1234567890121",
        FirstName = "John",
        LastName = "Doe",
        DateOfBirth = new DateOnly(1990, 1, 1),
        Email = "john@example.com",
        Phone = "0812345678"
    };
}
