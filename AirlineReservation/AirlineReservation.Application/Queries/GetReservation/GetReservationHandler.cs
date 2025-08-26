using AirlineReservation.Application.DTOs;
using AirlineReservation.Application.Interfaces;
using MediatR;

namespace AirlineReservation.Application.Queries.GetReservation;

public class GetReservationHandler : IRequestHandler<GetReservationQuery, ReservationDto?>
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IFlightRepository _flightRepository;

    public GetReservationHandler(
        IReservationRepository reservationRepository,
        IFlightRepository flightRepository)
    {
        _reservationRepository = reservationRepository;
        _flightRepository = flightRepository;
    }

    public async Task<ReservationDto?> Handle(GetReservationQuery request, CancellationToken cancellationToken)
    {
        var reservation = await _reservationRepository.GetByReservationNumberAsync(
            request.ReservationNumber, 
            cancellationToken);

        if (reservation == null)
            return null;

        // Récupérer les détails du vol
        var flight = await _flightRepository.GetByIdAsync(reservation.FlightId, cancellationToken);
        FlightDto? flightDto = null;
        
        if (flight != null)
        {
            flightDto = new FlightDto(
                flight.Id,
                flight.FlightNumber,
                flight.Origin,
                flight.Destination,
                flight.DepartureTime,
                flight.ArrivalTime,
                flight.Price,
                flight.TotalSeats,
                flight.AvailableSeats,
                flight.AircraftType);
        }

        return new ReservationDto(
            reservation.Id,
            reservation.ReservationNumber,
            reservation.FlightId,
            flightDto,
            new PassengerDto(
                reservation.PassengerInfo.FirstName,
                reservation.PassengerInfo.LastName,
                reservation.PassengerInfo.Email,
                reservation.PassengerInfo.PhoneNumber,
                reservation.PassengerInfo.DateOfBirth),
            reservation.NumberOfSeats,
            reservation.TotalPrice,
            reservation.Status,
            reservation.ReservationDate);
    }
}

