using AirlineReservation.Application.DTOs;
using MediatR;

namespace AirlineReservation.Application.Commands.CreateReservation;

public record CreateReservationCommand(
    Guid FlightId,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTime DateOfBirth,
    int NumberOfSeats
) : IRequest<ReservationDto>;

