using MediatR;
using Microsoft.AspNetCore.Mvc;
using VendorRisk.Api.Common;
using VendorRisk.Application.Vendors.Commands.EvaluateVendorRisk;
using VendorRisk.Application.Vendors.Queries.GetVendorRisk;
using VendorRisk.Application.Risk.Queries.GetVendorRiskHistory;

namespace VendorRisk.Api.Controllers;

[ApiController]
[Route("api/vendors")]
public sealed class VendorRiskController : ControllerBase
{
    private readonly IMediator _mediator;

    public VendorRiskController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{vendorId:int}/risk")]
    public async Task<IActionResult> GetVendorRisk(
    int vendorId,
    CancellationToken cancellationToken)
    {
        var query = new GetVendorRiskQuery(vendorId);

        var result = await _mediator.Send(query, cancellationToken);

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return Ok(result);
    }

    [HttpGet("{vendorId:int}/risk-history")]
    public async Task<IActionResult> GetVendorRiskHistory(
        int vendorId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetVendorRiskHistoryQuery(vendorId),
            cancellationToken);

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return Ok(result);
    }


    [HttpPost("{vendorId:int}/risk/assess")]
    public async Task<IActionResult> EvaluateVendorRisk(
        [FromRoute] EvaluateVendorRiskCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command,
            cancellationToken
        );

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return Ok(result);
    }
}
