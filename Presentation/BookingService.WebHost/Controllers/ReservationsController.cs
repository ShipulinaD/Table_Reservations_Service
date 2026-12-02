using AutoMapper;
using BookingService.Application.Models.Reservations;
using BookingService.Application.Services.Abstractions;
using BookingService.WebHost.Requests.Reservations;
using BookingService.WebHost.Responses.Reservations;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ReservationsController(IReservationsApplicationService reservationsApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ReservationDetailedResponse>))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetCafeReservations(
        [FromQuery] Guid adminId,
        [FromQuery] string? status,
        [FromQuery] DateTime? date,
        CancellationToken cancellationToken)
    {
        var reservations = await reservationsApplicationService.GetCafeReservationsAsync(
            new ReservationsFilterModel(adminId, status, date), cancellationToken);
        return Ok(mapper.Map<IEnumerable<ReservationDetailedResponse>>(reservations));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReservationDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetReservationById(Guid id, CancellationToken cancellationToken)
    {
        var reservation = await reservationsApplicationService.GetReservationByIdAsync(id, cancellationToken);
        if (reservation is null)
            return NotFound($"Reservation with id:{id} not found");
        return Ok(mapper.Map<ReservationDetailedResponse>(reservation));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ReservationDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateReservation(CreateReservationRequest request, CancellationToken cancellationToken)
    {
        var createdReservation = await reservationsApplicationService.CreateReservationAsync(
            mapper.Map<CreateReservationModel>(request), cancellationToken);
        if (createdReservation is null)
            return BadRequest("Reservation can not be created");

        var response = mapper.Map<ReservationDetailedResponse>(createdReservation);
        return CreatedAtAction(nameof(GetReservationById), new { response.Id }, response);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReservationDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CancelReservation(Guid id, UserActionRequest request, CancellationToken cancellationToken)
    {
        var reservation = await reservationsApplicationService.CancelReservationAsync(id, request.UserId, cancellationToken);
        return Ok(mapper.Map<ReservationDetailedResponse>(reservation));
    }

    [HttpPost("{id:guid}/confirm")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReservationDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> ConfirmReservation(Guid id, AdminActionRequest request, CancellationToken cancellationToken)
    {
        var reservation = await reservationsApplicationService.ConfirmReservationAsync(id, request.AdminId, cancellationToken);
        return Ok(mapper.Map<ReservationDetailedResponse>(reservation));
    }

    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ReservationDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> RejectReservation(Guid id, AdminActionRequest request, CancellationToken cancellationToken)
    {
        var reservation = await reservationsApplicationService.RejectReservationAsync(id, request.AdminId, cancellationToken);
        return Ok(mapper.Map<ReservationDetailedResponse>(reservation));
    }
}
