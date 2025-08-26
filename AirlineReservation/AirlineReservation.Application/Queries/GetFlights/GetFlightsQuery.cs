using AirlineReservation.Application.DTOs;
using MediatR;

namespace AirlineReservation.Application.Queries.GetFlights;

public record GetFlightsQuery(
    string? Origin = null,
    string? Destination = null,
    DateTime? DepartureDate = null
) : IRequest<IEnumerable<FlightDto>>;

