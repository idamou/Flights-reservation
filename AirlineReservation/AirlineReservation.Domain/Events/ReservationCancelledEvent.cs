namespace AirlineReservation.Domain.Events;

public record ReservationCancelledEvent(
    Guid FlightId,
    int NumberOfSeats,
    int RemainingSeats) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

