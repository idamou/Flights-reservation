using AirlineReservation.Domain.Entities;

namespace AirlineReservation.Application.Interfaces;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Reservation?> GetByReservationNumberAsync(string reservationNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<Reservation>> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Reservation> AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default);
}

