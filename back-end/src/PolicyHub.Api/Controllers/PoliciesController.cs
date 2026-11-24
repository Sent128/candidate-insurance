using System.Net;
using back_end.src.PolicyHub.Api.Controllers;
using back_end.src.PolicyHub.Application.Dtos.Policies;
using back_end.src.PolicyHub.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace back_end.src.PolicyHub.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PoliciesController : BaseController
{
    private readonly IPoliciesService _policyService;
    private readonly ILogger<PoliciesController> _logger;

    public PoliciesController(IPoliciesService policyService, ILogger<PoliciesController> logger)
    {
        _policyService = policyService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPolicies([FromQuery] PoliciesListReqDto filter, CancellationToken cancellationToken)
    {
        var policies = await _policyService.GetListPolicies(filter, cancellationToken);
        return Ok(policies);
    }

    [HttpGet("{id:Guid}")]
    public async Task<IActionResult> GetPolicyById(Guid id, CancellationToken cancellationToken)
    {
        var policy = await _policyService.GetPoliciesById(id, cancellationToken);
        return Ok(policy);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePolicies(PoliciesReqDto policiesReqDto, CancellationToken cancellationToken)
    {
        var policy = await _policyService.CreatePolicies(policiesReqDto, cancellationToken);
        return CreatedAtAction(nameof(GetPolicyById), new { id = policy?.Id }, policy);
    }

    [HttpPut("{id:Guid}")]
    public async Task<IActionResult> UpdatePolicies(Guid id, PoliciesReqDto policiesReqDto, CancellationToken cancellationToken)
    {
        var result = await _policyService.UpdatePolicies(id, policiesReqDto, cancellationToken);
        return result == HttpStatusCode.OK ? Ok(result) :
        result == HttpStatusCode.Conflict ? Conflict(result) :
        result == HttpStatusCode.InternalServerError ? Problem() : NotFound(result);
    }

    [HttpDelete("{id:Guid}")]
    public async Task<IActionResult> DeletePoliciesById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _policyService.DeletePoliciesById(id, cancellationToken);
        return result == HttpStatusCode.NoContent ? NoContent() : result == HttpStatusCode.NotFound ? NotFound() : Conflict();
    }
    [HttpPost("{id:Guid}/activate")]
    public async Task<IActionResult> ActivatePoliciesById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _policyService.ActivatePoliciesById(id, cancellationToken);
        return Ok(result);
    }
    [HttpPost("{id:Guid}/cancel")]
    public async Task<IActionResult> CancelPoliciesById(Guid id, PoliciesCancleReqDto policiesCancleReqDto, CancellationToken cancellationToken)
    {
        var result = await _policyService.CancelPoliciesById(id, policiesCancleReqDto, cancellationToken);
        return Ok(result);
    }

}
