using AirlineReservation.Application.DTOs;
using AirlineReservation.Application.Interfaces;
using MediatR;

namespace AirlineReservation.Application.Queries.GetFlights;

public class GetFlightsHandler : IRequestHandler<GetFlightsQuery, IEnumerable<FlightDto>>
{
    private readonly IFlightRepository _flightRepository;

    public GetFlightsHandler(IFlightRepository flightRepository)
    {
        _flightRepository = flightRepository;
    }

    public async Task<IEnumerable<FlightDto>> Handle(GetFlightsQuery request, CancellationToken cancellationToken)
    {
        var flights = await _flightRepository.GetFlightsAsync(
            request.Origin,
            request.Destination,
            request.DepartureDate,
            cancellationToken);

        return flights.Select(flight => new FlightDto(
            flight.Id,
            flight.FlightNumber,
            flight.Origin,
            flight.Destination,
            flight.DepartureTime,
            flight.ArrivalTime,
            flight.Price,
            flight.TotalSeats,
            flight.AvailableSeats,
            flight.AircraftType));
    }
}

