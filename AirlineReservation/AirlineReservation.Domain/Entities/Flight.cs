using AirlineReservation.Domain.ValueObjects;
using AirlineReservation.Domain.Events;

namespace AirlineReservation.Domain.Entities;

public class Flight : BaseEntity
{
    public string FlightNumber { get; private set; } = string.Empty;
    public string Origin { get; private set; } = string.Empty;
    public string Destination { get; private set; } = string.Empty;
    public DateTime DepartureTime { get; private set; }
    public DateTime ArrivalTime { get; private set; }
    public decimal Price { get; private set; }
    public int TotalSeats { get; private set; }
    public int AvailableSeats { get; private set; }
    public string AircraftType { get; private set; } = string.Empty;

    private readonly List<Reservation> _reservations = new();
    public IReadOnlyCollection<Reservation> Reservations => _reservations.AsReadOnly();

    private Flight() { } 

    public Flight(
        string flightNumber,
        string origin,
        string destination,
        DateTime departureTime,
        DateTime arrivalTime,
        decimal price,
        int totalSeats,
        string aircraftType)
    {
        if (string.IsNullOrWhiteSpace(flightNumber))
            throw new ArgumentException("Flight number cannot be empty", nameof(flightNumber));
        
        if (string.IsNullOrWhiteSpace(origin))
            throw new ArgumentException("Origin cannot be empty", nameof(origin));
        
        if (string.IsNullOrWhiteSpace(destination))
            throw new ArgumentException("Destination cannot be empty", nameof(destination));
        
        if (departureTime >= arrivalTime)
            throw new ArgumentException("Departure time must be before arrival time");
        
        if (price <= 0)
            throw new ArgumentException("Price must be positive", nameof(price));
        
        if (totalSeats <= 0)
            throw new ArgumentException("Total seats must be positive", nameof(totalSeats));

        FlightNumber = flightNumber;
        Origin = origin;
        Destination = destination;
        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
        Price = price;
        TotalSeats = totalSeats;
        AvailableSeats = totalSeats;
        AircraftType = aircraftType;

        AddDomainEvent(new FlightCreatedEvent(Id, flightNumber, origin, destination));
    }

    public bool CanReserve(int numberOfSeats)
    {
        return AvailableSeats >= numberOfSeats && DepartureTime > DateTime.UtcNow;
    }

    public void ReserveSeats(int numberOfSeats)
    {
        if (!CanReserve(numberOfSeats))
            throw new InvalidOperationException("Cannot reserve seats - insufficient availability or flight has departed");

        AvailableSeats -= numberOfSeats;
        AddDomainEvent(new SeatsReservedEvent(Id, numberOfSeats, AvailableSeats));
    }

    public void CancelReservation(int numberOfSeats)
    {
        AvailableSeats += numberOfSeats;
        AddDomainEvent(new ReservationCancelledEvent(Id, numberOfSeats, AvailableSeats));
    }
}

