using BookingService.Application.Services.Exceptions;
using BookingService.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingService.WebHost.Middlewares;

public class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Not found"),

            AnotherCafeAdminException
                or AnotherUserCancelReservationException => (StatusCodes.Status403Forbidden, "Operation is not allowed for this user"),

            TableAlreadyBookedException
                or InvalidReservationStatusException
                or CancelPastReservationException
                or TableNumberAlreadyExistsException
                or TableHasReservationsException
                or TableSeatsConflictException
                or TableNotBelongCafeException => (StatusCodes.Status409Conflict, "Business rule violation"),

            DbUpdateException => (StatusCodes.Status409Conflict, "Data was changed by another request, try again"),

            GuestsExceedSeatsException
                or ArgumentException
                or FormatException => (StatusCodes.Status400BadRequest, "Invalid data"),

            _ => (0, string.Empty)
        };

        if (statusCode == 0)
            return false;

        logger.LogInformation("Request failed with {StatusCode}: {Message}", statusCode, exception.Message);

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}
