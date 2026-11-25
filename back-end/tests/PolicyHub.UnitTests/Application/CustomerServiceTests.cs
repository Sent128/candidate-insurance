using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Services;
using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Domain.Exceptions;
using back_end.src.PolicyHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace PolicyHub.UnitTests.Application;

public class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _customerRepo = new();
    private readonly Mock<IPoliciesRepository> _policiesRepo = new();
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _service = new CustomerService(_customerRepo.Object, _policiesRepo.Object);
    }

    [Fact]
    public async Task GetListCustomer_ShouldReturnPagedResponse()
    {
        var filter = new ListFilterReqDto { Page = 1, PageSize = 10 };
        var customers = new List<CustomerEntity>
        {
            new() { Id = Guid.NewGuid(), NationalId = "1234567890121", FirstName = "A", LastName = "B", DateOfBirth = new DateOnly(1990,1,1), Email = "a@b.com" }
        };
        _customerRepo.Setup(r => r.GetListCustomer(filter, It.IsAny<CancellationToken>()))
            .ReturnsAsync((customers, 1));

        var result = await _service.GetListCustomer(filter, CancellationToken.None);

        result.TotalItems.Should().Be(1);
        result.Items.Should().HaveCount(1);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task GetCustomerById_WhenFound_ShouldReturnDto()
    {
        var id = Guid.NewGuid();
        _customerRepo.Setup(r => r.GetCustomerById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CustomerEntity { Id = id, NationalId = "1234567890121", FirstName = "A", LastName = "B", DateOfBirth = new DateOnly(1990,1,1), Email = "a@b.com" });

        var result = await _service.GetCustomerById(id, CancellationToken.None);

        result.Id.Should().Be(id);
        result.Email.Should().Be("a@b.com");
    }

    [Fact]
    public async Task UpdateCustomer_WhenFound_ShouldUpdateAndReturnDto()
    {
        var id = Guid.NewGuid();
        var entity = new CustomerEntity { Id = id, NationalId = "1234567890121", FirstName = "A", LastName = "B", DateOfBirth = new DateOnly(1990,1,1), Email = "a@b.com" };
        _customerRepo.Setup(r => r.GetCustomerById(id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        _customerRepo.Setup(r => r.UpdateCustomer(entity, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var req = new CustomerReqDto
        {
            NationalId = "1234567890121",
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateOnly(1991, 2, 2),
            Email = "john@doe.com",
            Phone = "0812345678"
        };

        var result = await _service.UpdateCustomer(id, req, CancellationToken.None);

        result.FirstName.Should().Be("John");
        entity.Email.Should().Be("john@doe.com");
    }

    [Fact]
    public async Task DeleteCustomerById_WhenCustomerHasActivePolicies_ShouldThrowConflict()
    {
        var id = Guid.NewGuid();
        _customerRepo.Setup(r => r.GetCustomerById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CustomerEntity { Id = id, FirstName = "A", LastName = "B", NationalId = "1234567890121", Email = "a@b.com" });
        _policiesRepo.Setup(r => r.HasActivePoliciesByCustomerId(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _service.DeleteCustomerById(id, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        _customerRepo.Verify(r => r.UpdateCustomer(It.IsAny<CustomerEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCustomerById_WhenNoActivePolicies_ShouldSoftDelete()
    {
        var id = Guid.NewGuid();
        var entity = new CustomerEntity { Id = id, FirstName = "A", LastName = "B", NationalId = "1234567890121", Email = "a@b.com" };
        _customerRepo.Setup(r => r.GetCustomerById(id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        _policiesRepo.Setup(r => r.HasActivePoliciesByCustomerId(id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _customerRepo.Setup(r => r.UpdateCustomer(entity, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await _service.DeleteCustomerById(id, CancellationToken.None);

        entity.IsDeleted.Should().BeTrue();
        _customerRepo.Verify(r => r.UpdateCustomer(entity, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteCustomerById_WhenCustomerNotFound_ShouldThrowNotFound()
    {
        var id = Guid.NewGuid();
        _customerRepo.Setup(r => r.GetCustomerById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerEntity?)null);

        var act = () => _service.DeleteCustomerById(id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateCustomer_WhenDuplicate_ShouldThrowConflict()
    {
        var req = new CustomerReqDto
        {
            NationalId = "1234567890121",
            FirstName = "A",
            LastName = "B",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Email = "a@b.com"
        };
        _customerRepo.Setup(r => r.ExistsByNationalIdOrEmail(req.NationalId, req.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _service.CreateCustomer(req, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task CreateCustomer_WhenValid_ShouldReturnDto()
    {
        var req = new CustomerReqDto
        {
            NationalId = "1234567890121",
            FirstName = "A",
            LastName = "B",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Email = "a@b.com"
        };
        _customerRepo.Setup(r => r.ExistsByNationalIdOrEmail(req.NationalId, req.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _customerRepo.Setup(r => r.CreateCustomer(It.IsAny<CustomerEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerEntity e, CancellationToken _) => { e.Id = Guid.NewGuid(); return e; });

        var result = await _service.CreateCustomer(req, CancellationToken.None);

        result.Should().NotBeNull();
        result!.Email.Should().Be("a@b.com");
    }
}
