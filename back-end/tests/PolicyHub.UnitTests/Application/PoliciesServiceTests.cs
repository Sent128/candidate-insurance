using back_end.src.PolicyHub.Application.Dtos.Base;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Application.Services;
using back_end.src.PolicyHub.Domain.Entities;
using back_end.src.PolicyHub.Domain.Enums;
using back_end.src.PolicyHub.Domain.Exceptions;
using back_end.src.PolicyHub.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace PolicyHub.UnitTests.Application;

public class PoliciesServiceTests
{
    private readonly Mock<IPoliciesRepository> _policiesRepo = new();
    private readonly Mock<ICustomerRepository> _customerRepo = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    private readonly PoliciesService _service;

    public PoliciesServiceTests()
    {
        _service = new PoliciesService(_policiesRepo.Object, _customerRepo.Object, _time);
    }

    [Fact]
    public async Task GetListPolicies_ShouldReturnPagedResponse()
    {
        var filter = new PoliciesListReqDto { Page = 1, PageSize = 10 };
        var items = new List<PoliciesEntity> { ValidPolicyEntity() };
        _policiesRepo.Setup(r => r.GetListPolicies(filter, It.IsAny<CancellationToken>()))
            .ReturnsAsync((items, 1));

        var result = await _service.GetListPolicies(filter, CancellationToken.None);

        result.TotalItems.Should().Be(1);
        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetPoliciesById_WhenFound_ShouldReturnDto()
    {
        var entity = ValidPolicyEntity();
        _policiesRepo.Setup(r => r.GetPoliciesById(entity.Id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);

        var result = await _service.GetPoliciesById(entity.Id, CancellationToken.None);

        result.Id.Should().Be(entity.Id);
    }

    [Fact]
    public async Task CreatePolicies_WhenCustomerNotFound_ShouldThrowNotFound()
    {
        var req = ValidRequest();
        _customerRepo.Setup(r => r.GetCustomerById(req.CustomerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerEntity?)null);

        var act = () => _service.CreatePolicies(req, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreatePolicies_WhenAgeOutOfRange_ShouldThrowValidation()
    {
        var req = ValidRequest();
        req.ProductType = ProductTypeEnum.Health;
        req.StartDate = new DateTime(2026, 1, 1);
        req.EndDate = new DateTime(2026, 12, 31);

        var customer = ValidCustomer();
        customer.DateOfBirth = new DateOnly(2015, 1, 1);
        _customerRepo.Setup(r => r.GetCustomerById(req.CustomerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var act = () => _service.CreatePolicies(req, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ValidationAppException>();
        ex.Which.Errors.Should().ContainKey("dateOfBirth");
    }

    [Fact]
    public async Task CreatePolicies_WhenPremiumExceedsSumInsured_ShouldThrowValidation()
    {
        var req = ValidRequest();
        req.Premium = 2000;
        req.SumInsured = 1000;
        _customerRepo.Setup(r => r.GetCustomerById(req.CustomerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ValidCustomer());

        var act = () => _service.CreatePolicies(req, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ValidationAppException>();
        ex.Which.Errors.Should().ContainKey("premium");
    }

    [Fact]
    public async Task CreatePolicies_WhenValid_ShouldCreateDraftPolicy()
    {
        var req = ValidRequest();
        var customer = ValidCustomer();
        customer.Id = req.CustomerId;
        _customerRepo.Setup(r => r.GetCustomerById(req.CustomerId, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _policiesRepo.Setup(r => r.GeneratePolicyNumberAsync(It.IsAny<CancellationToken>())).ReturnsAsync("POL-20260101-0001");
        _policiesRepo.Setup(r => r.CreatePolicies(It.IsAny<PoliciesEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PoliciesEntity p, CancellationToken _) => { p.Id = Guid.NewGuid(); return p; });
        _policiesRepo.Setup(r => r.GetPoliciesById(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new PoliciesEntity
            {
                Id = id,
                CustomerId = req.CustomerId,
                PolicyNumber = "POL-20260101-0001",
                ProductType = req.ProductType,
                Premium = req.Premium,
                SumInsured = req.SumInsured,
                StartDate = req.StartDate,
                EndDate = req.EndDate,
                Status = StatusTypeEnum.Draft
            });

        var result = await _service.CreatePolicies(req, CancellationToken.None);

        result.Should().NotBeNull();
        result!.PolicyNumber.Should().Be("POL-20260101-0001");
        result.Status.Should().Be(StatusTypeEnum.Draft);
    }

    [Fact]
    public async Task UpdatePolicies_WhenNotDraft_ShouldThrowConflict()
    {
        var id = Guid.NewGuid();
        var req = ValidRequest();
        _policiesRepo.Setup(r => r.GetPoliciesById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PoliciesEntity { Id = id, Status = StatusTypeEnum.Active, CustomerId = req.CustomerId });

        var act = () => _service.UpdatePolicies(id, req, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*Only Draft policy can be updated*");
    }

    [Fact]
    public async Task UpdatePolicies_WhenDraftAndValid_ShouldUpdate()
    {
        var id = Guid.NewGuid();
        var req = ValidRequest();
        var entity = ValidPolicyEntity();
        entity.Id = id;
        entity.Status = StatusTypeEnum.Draft;
        entity.CustomerId = req.CustomerId;
        var customer = ValidCustomer();
        customer.Id = req.CustomerId;

        _policiesRepo.Setup(r => r.GetPoliciesById(id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        _customerRepo.Setup(r => r.GetCustomerById(req.CustomerId, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _policiesRepo.Setup(r => r.UpdatePolicies(entity, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _service.UpdatePolicies(id, req, CancellationToken.None);

        result.Id.Should().Be(id);
        entity.Premium.Should().Be(req.Premium);
        _policiesRepo.Verify(r => r.UpdatePolicies(entity, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeletePoliciesById_WhenNotDraft_ShouldThrowConflict()
    {
        var id = Guid.NewGuid();
        _policiesRepo.Setup(r => r.GetPoliciesById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PoliciesEntity { Id = id, Status = StatusTypeEnum.Active });

        var act = () => _service.DeletePoliciesById(id, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*Only Draft policy can be deleted*");
    }

    [Fact]
    public async Task ActivatePoliciesById_WhenNotDraft_ShouldThrowConflict()
    {
        var id = Guid.NewGuid();
        _policiesRepo.Setup(r => r.GetPoliciesById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PoliciesEntity { Id = id, Status = StatusTypeEnum.Cancelled });

        var act = () => _service.ActivatePoliciesById(id, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task ActivatePoliciesById_WhenDraftAndValid_ShouldActivate()
    {
        var entity = ValidPolicyEntity();
        entity.Status = StatusTypeEnum.Draft;
        var customer = ValidCustomer();
        customer.Id = entity.CustomerId;

        _policiesRepo.Setup(r => r.GetPoliciesById(entity.Id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        _customerRepo.Setup(r => r.GetCustomerById(entity.CustomerId, It.IsAny<CancellationToken>())).ReturnsAsync(customer);
        _policiesRepo.Setup(r => r.UpdatePolicies(entity, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _service.ActivatePoliciesById(entity.Id, CancellationToken.None);

        result.Status.Should().Be(StatusTypeEnum.Active);
        entity.Status.Should().Be(StatusTypeEnum.Active);
    }

    [Fact]
    public async Task CancelPoliciesById_WhenReasonMissing_ShouldThrowValidation()
    {
        var id = Guid.NewGuid();
        _policiesRepo.Setup(r => r.GetPoliciesById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PoliciesEntity { Id = id, Status = StatusTypeEnum.Draft });

        var act = () => _service.CancelPoliciesById(id, new PoliciesCancleReqDto { Reason = " " }, CancellationToken.None);

        var ex = await act.Should().ThrowAsync<ValidationAppException>();
        ex.Which.Errors.Should().ContainKey("reason");
    }

    [Fact]
    public async Task CancelPoliciesById_WhenExpired_ShouldThrowConflict()
    {
        var id = Guid.NewGuid();
        _policiesRepo.Setup(r => r.GetPoliciesById(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PoliciesEntity { Id = id, Status = StatusTypeEnum.Expired });

        var act = () => _service.CancelPoliciesById(id, new PoliciesCancleReqDto { Reason = "test" }, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task CancelPoliciesById_WhenDraft_ShouldCancel()
    {
        var id = Guid.NewGuid();
        var entity = new PoliciesEntity { Id = id, Status = StatusTypeEnum.Draft, CustomerId = Guid.NewGuid() };
        _policiesRepo.Setup(r => r.GetPoliciesById(id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        _policiesRepo.Setup(r => r.UpdatePolicies(entity, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _service.CancelPoliciesById(id, new PoliciesCancleReqDto { Reason = "customer request" }, CancellationToken.None);

        result.Status.Should().Be(StatusTypeEnum.Cancelled);
        entity.CancelReason.Should().Be("customer request");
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

    private static CustomerEntity ValidCustomer() => new()
    {
        Id = Guid.NewGuid(),
        NationalId = "1234567890121",
        FirstName = "John",
        LastName = "Doe",
        DateOfBirth = new DateOnly(1990, 1, 1),
        Email = "john@example.com"
    };

    private static PoliciesEntity ValidPolicyEntity() => new()
    {
        Id = Guid.NewGuid(),
        CustomerId = Guid.NewGuid(),
        PolicyNumber = "POL-20260101-0001",
        ProductType = ProductTypeEnum.Health,
        SumInsured = 100000m,
        Premium = 1000m,
        StartDate = new DateTime(2026, 1, 1),
        EndDate = new DateTime(2026, 12, 31),
        Status = StatusTypeEnum.Draft
    };
}
