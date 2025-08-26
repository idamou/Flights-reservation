using AirlineReservation.Domain.ValueObjects;
using AirlineReservation.Domain.Events;
using AirlineReservation.Domain.Enums;

namespace AirlineReservation.Domain.Entities;

public class Reservation : BaseEntity
{
    public string ReservationNumber { get; private set; } = string.Empty;
    public Guid FlightId { get; private set; }
    public Flight? Flight { get; private set; }
    public PassengerInfo PassengerInfo { get; private set; } = null!;
    public int NumberOfSeats { get; private set; }
    public decimal TotalPrice { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTime ReservationDate { get; private set; }

    private Reservation() { } 

    public Reservation(
        Guid flightId,
        PassengerInfo passengerInfo,
        int numberOfSeats,
        decimal totalPrice)
    {
        if (passengerInfo == null)
            throw new ArgumentNullException(nameof(passengerInfo));
        
        if (numberOfSeats <= 0)
            throw new ArgumentException("Number of seats must be positive", nameof(numberOfSeats));
        
        if (totalPrice <= 0)
            throw new ArgumentException("Total price must be positive", nameof(totalPrice));

        ReservationNumber = GenerateReservationNumber();
        FlightId = flightId;
        PassengerInfo = passengerInfo;
        NumberOfSeats = numberOfSeats;
        TotalPrice = totalPrice;
        Status = ReservationStatus.Pending;
        ReservationDate = DateTime.UtcNow;

        AddDomainEvent(new ReservationCreatedEvent(Id, ReservationNumber, FlightId, numberOfSeats));
    }

    public void Confirm()
    {
        if (Status != ReservationStatus.Pending)
            throw new InvalidOperationException("Only pending reservations can be confirmed");

        Status = ReservationStatus.Confirmed;
        MarkAsUpdated();
        AddDomainEvent(new ReservationConfirmedEvent(Id, ReservationNumber));
    }

    public void Cancel()
    {
        if (Status == ReservationStatus.Cancelled)
            throw new InvalidOperationException("Reservation is already cancelled");

        Status = ReservationStatus.Cancelled;
        MarkAsUpdated();
        AddDomainEvent(new ReservationCancelledEvent(FlightId, NumberOfSeats, 0)); 
    }

    private static string GenerateReservationNumber()
    {
        return $"RES{DateTime.UtcNow:yyyyMMdd}{Random.Shared.Next(1000, 9999)}";
    }
}

