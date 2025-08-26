using AirlineReservation.Application.DTOs;
using AirlineReservation.Application.Interfaces;
using AirlineReservation.Domain.Entities;
using AirlineReservation.Domain.ValueObjects;
using MediatR;

namespace AirlineReservation.Application.Commands.CreateReservation;

public class CreateReservationHandler : IRequestHandler<CreateReservationCommand, ReservationDto>
{
    private readonly IFlightRepository _flightRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReservationHandler(
        IFlightRepository flightRepository,
        IReservationRepository reservationRepository,
        IUnitOfWork unitOfWork)
    {
        _flightRepository = flightRepository;
        _reservationRepository = reservationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReservationDto> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        var flight = await _flightRepository.GetByIdAsync(request.FlightId, cancellationToken);
        if (flight == null)
            throw new InvalidOperationException($"Flight with ID {request.FlightId} not found");

        if (!flight.CanReserve(request.NumberOfSeats))
            throw new InvalidOperationException("Cannot reserve seats - insufficient availability or flight has departed");

        var passengerInfo = new PassengerInfo(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.DateOfBirth);

        var totalPrice = flight.Price * request.NumberOfSeats;

        var reservation = new Reservation(
            request.FlightId,
            passengerInfo,
            request.NumberOfSeats,
            totalPrice);

        flight.ReserveSeats(request.NumberOfSeats);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await _reservationRepository.AddAsync(reservation, cancellationToken);
            await _flightRepository.UpdateAsync(flight, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        return new ReservationDto(
            reservation.Id,
            reservation.ReservationNumber,
            reservation.FlightId,
            null, 
            new PassengerDto(
                passengerInfo.FirstName,
                passengerInfo.LastName,
                passengerInfo.Email,
                passengerInfo.PhoneNumber,
                passengerInfo.DateOfBirth),
            reservation.NumberOfSeats,
            reservation.TotalPrice,
            reservation.Status,
            reservation.ReservationDate);
    }
}

