using AirlineReservation.Domain.Entities;
using AirlineReservation.Domain.Events;
using FluentAssertions;
using Xunit;

namespace AirlineReservation.Tests.Domain;

public class FlightTests
{
    [Fact]
    public void CreateFlight_WithValidData_ShouldCreateFlightSuccessfully()
    {
        // Arrange
        var flightNumber = "AF123";
        var origin = "Paris";
        var destination = "New York";
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);
        var price = 500.00m;
        var totalSeats = 180;
        var aircraftType = "Boeing 777";

        // Act
        var flight = new Flight(flightNumber, origin, destination, departureTime, arrivalTime, price, totalSeats, aircraftType);

        // Assert
        flight.FlightNumber.Should().Be(flightNumber);
        flight.Origin.Should().Be(origin);
        flight.Destination.Should().Be(destination);
        flight.DepartureTime.Should().Be(departureTime);
        flight.ArrivalTime.Should().Be(arrivalTime);
        flight.Price.Should().Be(price);
        flight.TotalSeats.Should().Be(totalSeats);
        flight.AvailableSeats.Should().Be(totalSeats);
        flight.AircraftType.Should().Be(aircraftType);
        flight.DomainEvents.Should().ContainSingle(e => e is FlightCreatedEvent);
    }

    [Theory]
    [InlineData("", "Paris", "New York")]
    [InlineData("AF123", "", "New York")]
    [InlineData("AF123", "Paris", "")]
    public void CreateFlight_WithInvalidStringData_ShouldThrowArgumentException(string flightNumber, string origin, string destination)
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);
        var price = 500.00m;
        var totalSeats = 180;
        var aircraftType = "Boeing 777";

        // Act & Assert
        var act = () => new Flight(flightNumber, origin, destination, departureTime, arrivalTime, price, totalSeats, aircraftType);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreateFlight_WithDepartureAfterArrival_ShouldThrowArgumentException()
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(-1); // Arrivée avant départ

        // Act & Assert
        var act = () => new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, 180, "Boeing 777");
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CreateFlight_WithInvalidPrice_ShouldThrowArgumentException(decimal price)
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);

        // Act & Assert
        var act = () => new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, price, 180, "Boeing 777");
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CreateFlight_WithInvalidTotalSeats_ShouldThrowArgumentException(int totalSeats)
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);

        // Act & Assert
        var act = () => new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, totalSeats, "Boeing 777");
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CanReserve_WithAvailableSeatsAndFutureFlight_ShouldReturnTrue()
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);
        var flight = new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, 180, "Boeing 777");

        // Act
        var canReserve = flight.CanReserve(2);

        // Assert
        canReserve.Should().BeTrue();
    }

    [Fact]
    public void CanReserve_WithInsufficientSeats_ShouldReturnFalse()
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);
        var flight = new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, 2, "Boeing 777");

        // Act
        var canReserve = flight.CanReserve(3);

        // Assert
        canReserve.Should().BeFalse();
    }

    [Fact]
    public void CanReserve_WithPastFlight_ShouldReturnFalse()
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(-1); // Vol dans le passé
        var arrivalTime = departureTime.AddHours(8);
        var flight = new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, 180, "Boeing 777");

        // Act
        var canReserve = flight.CanReserve(2);

        // Assert
        canReserve.Should().BeFalse();
    }

    [Fact]
    public void ReserveSeats_WithValidRequest_ShouldUpdateAvailableSeatsAndRaiseDomainEvent()
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);
        var flight = new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, 180, "Boeing 777");
        var seatsToReserve = 2;

        // Act
        flight.ReserveSeats(seatsToReserve);

        // Assert
        flight.AvailableSeats.Should().Be(178);
        flight.DomainEvents.Should().Contain(e => e is SeatsReservedEvent);
    }

    [Fact]
    public void ReserveSeats_WithInvalidRequest_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);
        var flight = new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, 2, "Boeing 777");

        // Act & Assert
        var act = () => flight.ReserveSeats(3);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void CancelReservation_ShouldIncreaseAvailableSeatsAndRaiseDomainEvent()
    {
        // Arrange
        var departureTime = DateTime.UtcNow.AddDays(1);
        var arrivalTime = departureTime.AddHours(8);
        var flight = new Flight("AF123", "Paris", "New York", departureTime, arrivalTime, 500.00m, 180, "Boeing 777");
        flight.ReserveSeats(2);
        flight.ClearDomainEvents(); // Clear previous events

        // Act
        flight.CancelReservation(2);

        // Assert
        flight.AvailableSeats.Should().Be(180);
        flight.DomainEvents.Should().Contain(e => e is ReservationCancelledEvent);
    }
}

