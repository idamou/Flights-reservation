using AirlineReservation.Domain.Enums;

namespace AirlineReservation.Application.DTOs;

public record ReservationDto(
    Guid Id,
    string ReservationNumber,
    Guid FlightId,
    FlightDto? Flight,
    PassengerDto Passenger,
    int NumberOfSeats,
    decimal TotalPrice,
    ReservationStatus Status,
    DateTime ReservationDate
);

