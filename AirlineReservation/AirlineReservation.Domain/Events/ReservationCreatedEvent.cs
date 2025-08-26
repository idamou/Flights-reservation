namespace AirlineReservation.Domain.Events;

public record ReservationCreatedEvent(
    Guid ReservationId,
    string ReservationNumber,
    Guid FlightId,
    int NumberOfSeats) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

