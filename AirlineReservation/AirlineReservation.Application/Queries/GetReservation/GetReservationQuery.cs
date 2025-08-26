using AirlineReservation.Application.DTOs;
using MediatR;

namespace AirlineReservation.Application.Queries.GetReservation;

public record GetReservationQuery(
    string ReservationNumber
) : IRequest<ReservationDto?>;

