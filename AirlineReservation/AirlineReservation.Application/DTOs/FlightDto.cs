namespace AirlineReservation.Application.DTOs;

public record FlightDto(
    Guid Id,
    string FlightNumber,
    string Origin,
    string Destination,
    DateTime DepartureTime,
    DateTime ArrivalTime,
    decimal Price,
    int TotalSeats,
    int AvailableSeats,
    string AircraftType
);

