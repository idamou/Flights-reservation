using AirlineReservation.Application.Commands.CreateReservation;
using AirlineReservation.Application.Interfaces;
using AirlineReservation.Domain.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace AirlineReservation.Tests.Application;

public class CreateReservationHandlerTests
{
    private readonly Mock<IFlightRepository> _flightRepositoryMock;
    private readonly Mock<IReservationRepository> _reservationRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly CreateReservationHandler _handler;

    public CreateReservationHandlerTests()
    {
        _flightRepositoryMock = new Mock<IFlightRepository>();
        _reservationRepositoryMock = new Mock<IReservationRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new CreateReservationHandler(
            _flightRepositoryMock.Object,
            _reservationRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateReservationSuccessfully()
    {
        var flightId = Guid.NewGuid();
        var flight = new Flight(
            "AF123",
            "Paris",
            "New York",
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(1).AddHours(8),
            500.00m,
            180,
            "Boeing 777");

        var command = new CreateReservationCommand(
            flightId,
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            new DateTime(1990, 1, 1),
            2);

        _flightRepositoryMock
            .Setup(x => x.GetByIdAsync(flightId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(flight);

        _reservationRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation r, CancellationToken ct) => r);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.FlightId.Should().Be(flightId);
        result.Passenger.FirstName.Should().Be("John");
        result.Passenger.LastName.Should().Be("Doe");
        result.Passenger.Email.Should().Be("john.doe@example.com");
        result.NumberOfSeats.Should().Be(2);
        result.TotalPrice.Should().Be(1000.00m); // 500 * 2

        _unitOfWorkMock.Verify(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _flightRepositoryMock.Verify(x => x.UpdateAsync(flight, It.IsAny<CancellationToken>()), Times.Once);
        _reservationRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentFlight_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var flightId = Guid.NewGuid();
        var command = new CreateReservationCommand(
            flightId,
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            new DateTime(1990, 1, 1),
            2);

        _flightRepositoryMock
            .Setup(x => x.GetByIdAsync(flightId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Flight?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Flight with ID {flightId} not found");
    }

    [Fact]
    public async Task Handle_WithInsufficientSeats_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var flightId = Guid.NewGuid();
        var flight = new Flight(
            "AF123",
            "Paris",
            "New York",
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(1).AddHours(8),
            500.00m,
            2, // Only 2 seats available
            "Boeing 777");

        var command = new CreateReservationCommand(
            flightId,
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            new DateTime(1990, 1, 1),
            3); // Requesting 3 seats

        _flightRepositoryMock
            .Setup(x => x.GetByIdAsync(flightId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(flight);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Cannot reserve seats - insufficient availability or flight has departed");
    }

    [Fact]
    public async Task Handle_WithException_ShouldRollbackTransaction()
    {
        // Arrange
        var flightId = Guid.NewGuid();
        var flight = new Flight(
            "AF123",
            "Paris",
            "New York",
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(1).AddHours(8),
            500.00m,
            180,
            "Boeing 777");

        var command = new CreateReservationCommand(
            flightId,
            "John",
            "Doe",
            "john.doe@example.com",
            "+1234567890",
            new DateTime(1990, 1, 1),
            2);

        _flightRepositoryMock
            .Setup(x => x.GetByIdAsync(flightId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(flight);

        _reservationRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>().WithMessage("Database error");

        _unitOfWorkMock.Verify(x => x.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}

