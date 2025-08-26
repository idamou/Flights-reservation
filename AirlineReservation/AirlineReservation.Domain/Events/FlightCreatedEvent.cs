namespace AirlineReservation.Domain.Events;

public record FlightCreatedEvent(
    Guid FlightId,
    string FlightNumber,
    string Origin,
    string Destination) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

