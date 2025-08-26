using AirlineReservation.Application.Interfaces;
using AirlineReservation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirlineReservation.Infrastructure.Data.Repositories;

public class FlightRepository : IFlightRepository
{
    private readonly AirlineReservationDbContext _context;

    public FlightRepository(AirlineReservationDbContext context)
    {
        _context = context;
    }

    public async Task<Flight?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Flights
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Flight>> GetFlightsAsync(
        string? origin = null,
        string? destination = null,
        DateTime? departureDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Flights.AsQueryable();

        if (!string.IsNullOrEmpty(origin))
        {
            query = query.Where(f => f.Origin.ToLower().Contains(origin.ToLower()));
        }

        if (!string.IsNullOrEmpty(destination))
        {
            query = query.Where(f => f.Destination.ToLower().Contains(destination.ToLower()));
        }

        if (departureDate.HasValue)
        {
            var startOfDay = departureDate.Value.Date;
            var endOfDay = startOfDay.AddDays(1);
            query = query.Where(f => f.DepartureTime >= startOfDay && f.DepartureTime < endOfDay);
        }

        query = query.Where(f => f.DepartureTime > DateTime.UtcNow && f.AvailableSeats > 0);

        return await query
            .OrderBy(f => f.DepartureTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<Flight> AddAsync(Flight flight, CancellationToken cancellationToken = default)
    {
        var entry = await _context.Flights.AddAsync(flight, cancellationToken);
        return entry.Entity;
    }

    public async Task UpdateAsync(Flight flight, CancellationToken cancellationToken = default)
    {
        _context.Flights.Update(flight);
        await Task.CompletedTask;
    }
}

