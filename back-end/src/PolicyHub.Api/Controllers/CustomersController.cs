using Microsoft.AspNetCore.Mvc;
using back_end.src.PolicyHub.Application.Interfaces;
using System.Net;
using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Dtos.Base;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using RedXPrint.Middlewares;
namespace back_end.PolicyHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : BaseController
{
    private readonly ILogger<CustomersController> _logger;
    private readonly ICustomerService _customerService;
    public CustomersController(ILogger<CustomersController> logger, ICustomerService customerService)
    {
        _logger = logger;
        _customerService = customerService;

    }
    // private const string ViewPolicy = PermissionPolicy.Prefix + "VIEW_CUSTOMER";

    [HttpGet]
    // [Authorize(Policy = ViewPolicy)]
    [ProducesResponseType(typeof(ListResponseDto<CustomerResDto>), StatusCodes.Status200OK)]
    public Task<ListResponseDto<CustomerResDto>> GetListCustomer([FromQuery] ListFilterReqDto filter, CancellationToken cancellationToken = default)
    {
        return _customerService.GetListCustomer(filter, cancellationToken);
    }
    [HttpGet("{id:int}")]
    public async Task<ResponseDto<CustomerResDto>> GetCustomerById(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _customerService.GetCustomerById(id, cancellationToken);

        return new ResponseDto<CustomerResDto>
        {
            Data = res,
            StatusCode = HttpStatusCode.OK,
            Title = "Get Customer By Id",
            Type = "https://httpstatuses.com/200",

        };
    }
    [HttpPost]
    public async Task<ResponseDto<CustomerResDto>> CreateCustomer(CustomerReqDto customer, CancellationToken cancellationToken)
    {
        var customerService = await _customerService.CreateCustomer(customer, cancellationToken);
        if (customerService is null)
        {
            return new ResponseDto<CustomerResDto>
            {
                StatusCode = HttpStatusCode.Conflict,
                Title = "Create Customer",
                Type = "https://httpstatuses.com/409",
                Errors = "Customer already exists",
            };
        }
        return new ResponseDto<CustomerResDto>
        {
            Data = customerService,
            StatusCode = HttpStatusCode.OK,
            Title = "Create Customer",
            Type = "https://httpstatuses.com/200",
        };
    }
    [HttpPut("customers/{id:int}")]
    public async Task<ResponseDto<CustomerResDto>> UpdateCustomerById(Guid id, CustomerReqDto customer, CancellationToken cancellationToken)
    {
        var res = await _customerService.UpdateCustomer(id, customer, cancellationToken);
        return new ResponseDto<CustomerResDto>
        {
            StatusCode = res ? HttpStatusCode.OK : HttpStatusCode.NotFound,
            Title = "Update Customer",
            Type = "https://httpstatuses.com/200",
            Errors = res ? null : "Customer not found",
        };

    }
    [HttpDelete("customers/{id:int}")]
    public async Task<ResponseDto<CustomerResDto>> DeleteCustomerById(Guid id, CancellationToken cancellationToken)
    {
        var res = await _customerService.DeleteCustomerById(id, cancellationToken);
        return new ResponseDto<CustomerResDto>
        {
            StatusCode = res ? HttpStatusCode.OK : HttpStatusCode.NotFound,
            Title = "Delete Customer",
            Type = "https://httpstatuses.com/200",
            Errors = res ? null : "Customer not found",
        };
    }

}
