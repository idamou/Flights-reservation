using AirlineReservation.Domain.Entities;
using AirlineReservation.Domain.ValueObjects;
using AirlineReservation.Domain.Events;
using AirlineReservation.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace AirlineReservation.Tests.Domain;

public class ReservationTests
{
    private readonly PassengerInfo _validPassengerInfo;
    private readonly Guid _flightId;

    public ReservationTests()
    {
        _validPassengerInfo = new PassengerInfo(
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            new DateTime(1990, 1, 1));
        _flightId = Guid.NewGuid();
    }

    [Fact]
    public void CreateReservation_WithValidData_ShouldCreateReservationSuccessfully()
    {
        // Arrange
        var numberOfSeats = 2;
        var totalPrice = 1000.00m;

        // Act
        var reservation = new Reservation(_flightId, _validPassengerInfo, numberOfSeats, totalPrice);

        // Assert
        reservation.FlightId.Should().Be(_flightId);
        reservation.PassengerInfo.Should().Be(_validPassengerInfo);
        reservation.NumberOfSeats.Should().Be(numberOfSeats);
        reservation.TotalPrice.Should().Be(totalPrice);
        reservation.Status.Should().Be(ReservationStatus.Pending);
        reservation.ReservationNumber.Should().NotBeNullOrEmpty();
        reservation.ReservationDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        reservation.DomainEvents.Should().ContainSingle(e => e is ReservationCreatedEvent);
    }

    [Fact]
    public void CreateReservation_WithNullPassengerInfo_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var act = () => new Reservation(_flightId, null!, 2, 1000.00m);
        act.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateReservation_WithInvalidNumberOfSeats_ShouldThrowArgumentException(int numberOfSeats)
    {
        // Act & Assert
        var act = () => new Reservation(_flightId, _validPassengerInfo, numberOfSeats, 1000.00m);
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CreateReservation_WithInvalidTotalPrice_ShouldThrowArgumentException(decimal totalPrice)
    {
        // Act & Assert
        var act = () => new Reservation(_flightId, _validPassengerInfo, 2, totalPrice);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Confirm_WithPendingReservation_ShouldUpdateStatusAndRaiseDomainEvent()
    {
        // Arrange
        var reservation = new Reservation(_flightId, _validPassengerInfo, 2, 1000.00m);
        reservation.ClearDomainEvents(); // Clear creation event

        // Act
        reservation.Confirm();

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Confirmed);
        reservation.UpdatedAt.Should().NotBeNull();
        reservation.DomainEvents.Should().ContainSingle(e => e is ReservationConfirmedEvent);
    }

    [Fact]
    public void Confirm_WithNonPendingReservation_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var reservation = new Reservation(_flightId, _validPassengerInfo, 2, 1000.00m);
        reservation.Confirm(); // Already confirmed

        // Act & Assert
        var act = () => reservation.Confirm();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Cancel_WithValidReservation_ShouldUpdateStatusAndRaiseDomainEvent()
    {
        // Arrange
        var reservation = new Reservation(_flightId, _validPassengerInfo, 2, 1000.00m);
        reservation.ClearDomainEvents(); // Clear creation event

        // Act
        reservation.Cancel();

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Cancelled);
        reservation.UpdatedAt.Should().NotBeNull();
        reservation.DomainEvents.Should().ContainSingle(e => e is ReservationCancelledEvent);
    }

    [Fact]
    public void Cancel_WithAlreadyCancelledReservation_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var reservation = new Reservation(_flightId, _validPassengerInfo, 2, 1000.00m);
        reservation.Cancel(); // Already cancelled

        // Act & Assert
        var act = () => reservation.Cancel();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ReservationNumber_ShouldFollowExpectedFormat()
    {
        // Arrange
        var reservation = new Reservation(_flightId, _validPassengerInfo, 2, 1000.00m);

        // Act & Assert
        reservation.ReservationNumber.Should().StartWith("RES");
        reservation.ReservationNumber.Should().HaveLength(15); // RES + 8 digits date + 4 digits random
    }
}

