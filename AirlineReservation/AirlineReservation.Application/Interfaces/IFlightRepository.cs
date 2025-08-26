using AirlineReservation.Domain.Entities;

namespace AirlineReservation.Application.Interfaces;

public interface IFlightRepository
{
    Task<Flight?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Flight>> GetFlightsAsync(
        string? origin = null,
        string? destination = null,
        DateTime? departureDate = null,
        CancellationToken cancellationToken = default);
    Task<Flight> AddAsync(Flight flight, CancellationToken cancellationToken = default);
    Task UpdateAsync(Flight flight, CancellationToken cancellationToken = default);
}

