using Microsoft.AspNetCore.Mvc;
using back_end.src.PolicyHub.Application.Interfaces;
using System.Net;
using back_end.src.PolicyHub.Application.Dtos.Customer;
using back_end.src.PolicyHub.Application.Dtos.Base;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using back_end.src.PolicyHub.Api.Middleware;
namespace back_end.src.PolicyHub.Api.Controllers;

[Produces("application/json")]
public class BaseController : ControllerBase
{
    // private readonly ILogger<CustomersController> _logger;

}
