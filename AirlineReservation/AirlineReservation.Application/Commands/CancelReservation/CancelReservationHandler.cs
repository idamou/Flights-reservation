using AirlineReservation.Application.Interfaces;
using MediatR;

namespace AirlineReservation.Application.Commands.CancelReservation;

public class CancelReservationHandler : IRequestHandler<CancelReservationCommand, bool>
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IFlightRepository _flightRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelReservationHandler(
        IReservationRepository reservationRepository,
        IFlightRepository flightRepository,
        IUnitOfWork unitOfWork)
    {
        _reservationRepository = reservationRepository;
        _flightRepository = flightRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await _reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);
        if (reservation == null)
            return false;

        var flight = await _flightRepository.GetByIdAsync(reservation.FlightId, cancellationToken);
        if (flight == null)
            throw new InvalidOperationException($"Flight with ID {reservation.FlightId} not found");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            reservation.Cancel();
            flight.CancelReservation(reservation.NumberOfSeats);

            await _reservationRepository.UpdateAsync(reservation, cancellationToken);
            await _flightRepository.UpdateAsync(flight, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return true;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

