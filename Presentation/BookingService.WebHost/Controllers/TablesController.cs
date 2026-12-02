using AutoMapper;
using BookingService.Application.Models.Tables;
using BookingService.Application.Services.Abstractions;
using BookingService.WebHost.Requests.Tables;
using BookingService.WebHost.Responses.Tables;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class TablesController(ITablesApplicationService tablesApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TableResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetTableById(Guid id, CancellationToken cancellationToken)
    {
        var table = await tablesApplicationService.GetTableByIdAsync(id, cancellationToken);
        if (table is null)
            return NotFound($"Table with id:{id} not found");
        return Ok(mapper.Map<TableResponse>(table));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(TableResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateTable(CreateTableRequest request, CancellationToken cancellationToken)
    {
        var createdTable = await tablesApplicationService.CreateTableAsync(mapper.Map<CreateTableModel>(request), cancellationToken);
        if (createdTable is null)
            return BadRequest("Table can not be created");

        var response = mapper.Map<TableResponse>(createdTable);
        return CreatedAtAction(nameof(GetTableById), new { response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TableResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> UpdateTable(Guid id, UpdateTableRequest request, CancellationToken cancellationToken)
    {
        var table = await tablesApplicationService.UpdateTableAsync(
            new UpdateTableModel(id, request.AdminId, request.Seats), cancellationToken);
        return Ok(mapper.Map<TableResponse>(table));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> DeleteTable(Guid id, [FromQuery] Guid adminId, CancellationToken cancellationToken)
    {
        await tablesApplicationService.DeleteTableAsync(id, adminId, cancellationToken);
        return NoContent();
    }
}
