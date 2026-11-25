using System.Net;
using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Domain.Enums;
using back_end.src.PolicyHub.Domain.Exceptions;
using FluentAssertions;

namespace PolicyHub.UnitTests.Domain;

public class ExceptionAndDtoSmokeTests
{
    [Fact]
    public void ValidationAppException_Constructors_ShouldSetErrors()
    {
        var errors = new Dictionary<string, string[]> { ["field"] = ["msg"] };

        var ex1 = new ValidationAppException("Validation failed", errors);
        var ex2 = new ValidationAppException(errors, "Validation failed");
        var ex3 = new ValidationAppException("Validation failed");

        ex1.Errors.Should().ContainKey("field");
        ex2.Errors.Should().ContainKey("field");
        ex3.Errors.Should().NotBeNull();
    }

    [Fact]
    public void BadRequestReqException_Constructor_ShouldSetErrors()
    {
        var errors = new Dictionary<string, string[]> { ["field"] = ["msg"] };
        var ex = new BadRequestReqException(errors, "bad");

        ex.Errors.Should().ContainKey("field");
        ex.Message.Should().Be("bad");
    }

    [Fact]
    public void DtoSmoke_ShouldSetProperties()
    {
        var customer = new CustomerResDto
        {
            Id = Guid.NewGuid(),
            NationalId = "1234567890121",
            FirstName = "A",
            LastName = "B",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Email = "a@b.com",
            Phone = "0812345678",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        var list = new ListResponseDto<CustomerResDto>
        {
            Items = [customer],
            Page = 1,
            PageSize = 20,
            TotalItems = 1,
            TotalPages = 1
        };

        var response = new ResponseDto<CustomerResDto>
        {
            Data = customer,
            Type = "type",
            Title = "title",
            StatusCode = HttpStatusCode.OK,
            Errors = null,
            TraceId = "trace"
        };

        var filter = new PoliciesListReqDto
        {
            Page = 1,
            PageSize = 20,
            Search = "POL",
            CustomerId = Guid.NewGuid(),
            ProductType = ProductTypeEnum.Health,
            Status = StatusTypeEnum.Draft
        };

        var counter = new PolicyDailyCounter
        {
            DateKey = "20260101",
            LastNumber = 1,
            RowVersion = [1]
        };

        customer.Email.Should().Be("a@b.com");
        list.TotalItems.Should().Be(1);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        filter.Search.Should().Be("POL");
        counter.LastNumber.Should().Be(1);
    }
}
