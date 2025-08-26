using AirlineReservation.Application.Interfaces;
using AirlineReservation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirlineReservation.Infrastructure.Data.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly AirlineReservationDbContext _context;

    public ReservationRepository(AirlineReservationDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.Flight)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<Reservation?> GetByReservationNumberAsync(string reservationNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.Flight)
            .FirstOrDefaultAsync(r => r.ReservationNumber == reservationNumber, cancellationToken);
    }

    public async Task<IEnumerable<Reservation>> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.Flight)
            .Where(r => r.PassengerInfo.Email.ToLower() == email.ToLower())
            .OrderByDescending(r => r.ReservationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Reservation> AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        var entry = await _context.Reservations.AddAsync(reservation, cancellationToken);
        return entry.Entity;
    }

    public async Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        _context.Reservations.Update(reservation);
        await Task.CompletedTask;
    }
}

