using MediatR;

namespace AirlineReservation.Application.Commands.CancelReservation;

public record CancelReservationCommand(
    Guid ReservationId
) : IRequest<bool>;

