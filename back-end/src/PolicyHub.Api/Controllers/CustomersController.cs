using Microsoft.AspNetCore.Mvc;
using back_end.src.PolicyHub.Application.Dtos;
namespace back_end.PolicyHub.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(ILogger<CustomersController> logger)
    {
        _logger = logger;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public CustomerReqDto CreateCustomer()
    {
        return new CustomerReqDto { };
    }
}
