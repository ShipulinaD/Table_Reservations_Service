using AutoMapper;
using BookingService.Application.Services.Abstractions;
using BookingService.WebHost.Responses.Reservations;
using BookingService.WebHost.Responses.Users;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class UsersController(
    IUsersApplicationService usersApplicationService,
    IReservationsApplicationService reservationsApplicationService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<UserShortResponse>))]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var users = await usersApplicationService.GetUsersAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<UserShortResponse>>(users));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken)
    {
        var user = await usersApplicationService.GetUserByIdAsync(id, cancellationToken);
        if (user is null)
            return NotFound($"User with id:{id} not found");
        return Ok(mapper.Map<UserDetailedResponse>(user));
    }

    [HttpGet("{id:guid}/reservations")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReservationShortResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetUserReservations(Guid id, CancellationToken cancellationToken)
    {
        var reservations = await reservationsApplicationService.GetUserReservationsAsync(id, cancellationToken);
        return Ok(mapper.Map<IEnumerable<ReservationShortResponse>>(reservations));
    }
}
