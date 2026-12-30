using ImmoSpace.Application.Abstractions.Tenancy;
using ImmoSpace.Application.DTOs.Tenancy;
using Microsoft.AspNetCore.Mvc;

namespace ImmoSpace.Api.Controllers;

[ApiController]
[Route("api/agencies")]
[Produces("application/json")]
public sealed class AgenciesController(IAgencyService agencyService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AgencyResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AgencyResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var agencies = await agencyService.GetAllAsync(cancellationToken);
        return Ok(agencies);
    }

    [HttpGet("{id:guid}", Name = "GetAgencyById")]
    [ProducesResponseType(typeof(AgencyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AgencyResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var agency = await agencyService.GetByIdAsync(id, cancellationToken);
        return agency is null ? NotFound() : Ok(agency);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AgencyResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AgencyResponse>> Create(
        [FromBody] CreateAgencyRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var agency = await agencyService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = agency.Id }, agency);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Agency conflict",
                Detail = exception.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AgencyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AgencyResponse>> Update(
        Guid id,
        [FromBody] UpdateAgencyRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var agency = await agencyService.UpdateAsync(id, request, cancellationToken);
            return agency is null ? NotFound() : Ok(agency);
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Agency conflict",
                Detail = exception.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await agencyService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
