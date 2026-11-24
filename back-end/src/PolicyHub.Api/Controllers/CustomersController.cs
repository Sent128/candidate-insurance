using Microsoft.AspNetCore.Mvc;
using back_end.src.PolicyHub.Application.Interfaces;
using System.Net;
using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Dtos.Base;
namespace back_end.src.PolicyHub.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CustomersController : BaseController
{
    private readonly ILogger<CustomersController> _logger;
    private readonly ICustomerService _customerService;
    public CustomersController(ILogger<CustomersController> logger, ICustomerService customerService)
    {
        _logger = logger;
        _customerService = customerService;

    }

    [HttpGet]
    [ProducesResponseType(typeof(ListResponseDto<CustomerResDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetListCustomer([FromQuery] ListFilterReqDto filter, CancellationToken cancellationToken = default)
    {
        var res = await _customerService.GetListCustomer(filter, cancellationToken);
        return Ok(res);
    }
    [HttpGet("{id:Guid}")]
    public async Task<IActionResult> GetCustomerById(Guid id, CancellationToken cancellationToken = default)
    {
        var res = await _customerService.GetCustomerById(id, cancellationToken);
        return Ok(res);
    }
    [HttpPost]
    public async Task<IActionResult> CreateCustomer(CustomerReqDto customer, CancellationToken cancellationToken)
    {
        var customerService = await _customerService.CreateCustomer(customer, cancellationToken);
        return CreatedAtAction(nameof(GetCustomerById), new { id = customerService?.Id }, customerService);
    }
    [HttpPut("{id:Guid}")]
    public async Task<IActionResult> UpdateCustomerById(Guid id, CustomerReqDto customer, CancellationToken cancellationToken)
    {
        var res = await _customerService.UpdateCustomer(id, customer, cancellationToken);
        return res == HttpStatusCode.OK ? Ok(res) : res == HttpStatusCode.InternalServerError ? Problem() : NotFound(res);

    }
    [HttpDelete("{id:Guid}")]
    public async Task<IActionResult> DeleteCustomerById(Guid id, CancellationToken cancellationToken)
    {
        var res = await _customerService.DeleteCustomerById(id, cancellationToken);
        return res == HttpStatusCode.NoContent ? NoContent() : res == HttpStatusCode.BadRequest ? BadRequest() : NotFound();
    }

}
