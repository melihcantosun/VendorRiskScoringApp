using MediatR;
using Microsoft.AspNetCore.Mvc;
using VendorRisk.Api.Common;
using VendorRisk.Application.Vendors.Commands.CreateVendor;
using VendorRisk.Application.Vendors.Commands.DeleteVendor;
using VendorRisk.Application.Vendors.Commands.UpdateVendor;
using VendorRisk.Application.Vendors.Queries.GetVendorById;
using VendorRisk.Application.Vendors.Queries.GetVendors;

namespace VendorRisk.Api.Controllers;

[ApiController]
[Route("api/vendors")]
public sealed class VendorController : ControllerBase
{
    private readonly IMediator _mediator;

    public VendorController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetVendors(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetVendorsQuery(), cancellationToken);

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateVendor(
        [FromBody] CreateVendorCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return CreatedAtAction(
            nameof(GetVendorById),
            new { vendorId = result.Value },
            result
        );
    }

    [HttpGet("{vendorId:int}")]
    public async Task<IActionResult> GetVendorById(
        int vendorId,
        CancellationToken cancellationToken)
    {
        var query = new GetVendorByIdQuery(vendorId);

        var result = await _mediator.Send(query, cancellationToken);

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return Ok(result);
    }

    [HttpPut("{vendorId:int}")]
    public async Task<IActionResult> UpdateVendor(
        int vendorId,
        [FromBody] UpdateVendorCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            command with { VendorId = vendorId },
            cancellationToken);

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return Ok(result);
    }

    [HttpDelete("{vendorId:int}")]
    public async Task<IActionResult> DeleteVendor(
        int vendorId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteVendorCommand(vendorId),
            cancellationToken);

        if (!result.Success)
        {
            return result.ToActionResult(this);
        }

        return Ok(result);
    }
}
