using AutoMapper;
using BookingService.Application.Models.Tables;
using BookingService.Application.Services.Abstractions;
using BookingService.WebHost.Responses.Cafes;
using BookingService.WebHost.Responses.Tables;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CafesController(
    ICafesApplicationService cafesApplicationService,
    ITablesApplicationService tablesApplicationService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CafeResponse>))]
    public async Task<IActionResult> GetCafes(CancellationToken cancellationToken)
    {
        var cafes = await cafesApplicationService.GetCafesAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<CafeResponse>>(cafes));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CafeResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetCafeById(Guid id, CancellationToken cancellationToken)
    {
        var cafe = await cafesApplicationService.GetCafeByIdAsync(id, cancellationToken);
        if (cafe is null)
            return NotFound($"Cafe with id:{id} not found");
        return Ok(mapper.Map<CafeResponse>(cafe));
    }

    [HttpGet("{id:guid}/tables")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TableResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetCafeTables(Guid id, CancellationToken cancellationToken)
    {
        var tables = await tablesApplicationService.GetCafeTablesAsync(id, cancellationToken);
        return Ok(mapper.Map<IEnumerable<TableResponse>>(tables));
    }

    [HttpGet("{id:guid}/tables/available")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TableResponse>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetAvailableTables(
        Guid id,
        [FromQuery] Guid userId,
        [FromQuery] DateTime startTime,
        [FromQuery] DateTime endTime,
        [FromQuery] int guestsCount,
        CancellationToken cancellationToken)
    {
        var tables = await tablesApplicationService.GetAvailableTablesAsync(
            new FindTablesModel(userId, id, startTime, endTime, guestsCount), cancellationToken);
        return Ok(mapper.Map<IEnumerable<TableResponse>>(tables));
    }
}
