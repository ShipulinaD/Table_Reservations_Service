using AutoMapper;
using BookingService.Application.Services.Abstractions;
using BookingService.WebHost.Responses.Admins;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AdminsController(IAdminsApplicationService adminsApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AdminShortResponse>))]
    public async Task<IActionResult> GetAdmins(CancellationToken cancellationToken)
    {
        var admins = await adminsApplicationService.GetAdminsAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<AdminShortResponse>>(admins));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AdminDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetAdminById(Guid id, CancellationToken cancellationToken)
    {
        var admin = await adminsApplicationService.GetAdminByIdAsync(id, cancellationToken);
        if (admin is null)
            return NotFound($"Admin with id:{id} not found");
        return Ok(mapper.Map<AdminDetailedResponse>(admin));
    }
}
