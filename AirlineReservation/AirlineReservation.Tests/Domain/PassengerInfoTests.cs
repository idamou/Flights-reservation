using AirlineReservation.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace AirlineReservation.Tests.Domain;

public class PassengerInfoTests
{
    [Fact]
    public void CreatePassengerInfo_WithValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john.doe@example.com";
        var phoneNumber = "+1234567890";
        var dateOfBirth = new DateTime(1990, 1, 1);

        // Act
        var passengerInfo = new PassengerInfo(firstName, lastName, email, phoneNumber, dateOfBirth);

        // Assert
        passengerInfo.FirstName.Should().Be(firstName);
        passengerInfo.LastName.Should().Be(lastName);
        passengerInfo.Email.Should().Be(email.ToLowerInvariant());
        passengerInfo.PhoneNumber.Should().Be(phoneNumber);
        passengerInfo.DateOfBirth.Should().Be(dateOfBirth.Date);
        passengerInfo.FullName.Should().Be("John Doe");
    }

    [Theory]
    [InlineData("", "Doe", "john.doe@example.com")]
    [InlineData("   ", "Doe", "john.doe@example.com")]
    [InlineData("John", "", "john.doe@example.com")]
    [InlineData("John", "   ", "john.doe@example.com")]
    public void CreatePassengerInfo_WithInvalidNames_ShouldThrowArgumentException(string firstName, string lastName, string email)
    {
        // Arrange
        var phoneNumber = "+1234567890";
        var dateOfBirth = new DateTime(1990, 1, 1);

        // Act & Assert
        var act = () => new PassengerInfo(firstName, lastName, email, phoneNumber, dateOfBirth);
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("john.doe@")]
    public void CreatePassengerInfo_WithInvalidEmail_ShouldThrowArgumentException(string email)
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var phoneNumber = "+1234567890";
        var dateOfBirth = new DateTime(1990, 1, 1);

        // Act & Assert
        var act = () => new PassengerInfo(firstName, lastName, email, phoneNumber, dateOfBirth);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreatePassengerInfo_WithFutureDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john.doe@example.com";
        var phoneNumber = "+1234567890";
        var dateOfBirth = DateTime.Today.AddDays(1); // Future date

        // Act & Assert
        var act = () => new PassengerInfo(firstName, lastName, email, phoneNumber, dateOfBirth);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreatePassengerInfo_WithTodayDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john.doe@example.com";
        var phoneNumber = "+1234567890";
        var dateOfBirth = DateTime.Today; // Today

        // Act & Assert
        var act = () => new PassengerInfo(firstName, lastName, email, phoneNumber, dateOfBirth);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreatePassengerInfo_WithNullPhoneNumber_ShouldSetEmptyString()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john.doe@example.com";
        string? phoneNumber = null;
        var dateOfBirth = new DateTime(1990, 1, 1);

        // Act
        var passengerInfo = new PassengerInfo(firstName, lastName, email, phoneNumber, dateOfBirth);

        // Assert
        passengerInfo.PhoneNumber.Should().Be(string.Empty);
    }

    [Fact]
    public void CreatePassengerInfo_ShouldTrimWhitespace()
    {
        // Arrange
        var firstName = "  John  ";
        var lastName = "  Doe  ";
        var email = "  john.doe@example.com  "; // Email valide avec espaces
        var phoneNumber = "  +1234567890  ";
        var dateOfBirth = new DateTime(1990, 1, 1);

        // Act
        var passengerInfo = new PassengerInfo(firstName, lastName, email, phoneNumber, dateOfBirth);

        // Assert
        passengerInfo.FirstName.Should().Be("John");
        passengerInfo.LastName.Should().Be("Doe");
        passengerInfo.Email.Should().Be("john.doe@example.com");
        passengerInfo.PhoneNumber.Should().Be("+1234567890");
    }

    [Fact]
    public void PassengerInfo_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var passengerInfo1 = new PassengerInfo("John", "Doe", "john.doe@example.com", "+1234567890", new DateTime(1990, 1, 1));
        var passengerInfo2 = new PassengerInfo("John", "Doe", "john.doe@example.com", "+1234567890", new DateTime(1990, 1, 1));

        // Act & Assert
        passengerInfo1.Should().Be(passengerInfo2);
        passengerInfo1.GetHashCode().Should().Be(passengerInfo2.GetHashCode());
    }

    [Fact]
    public void PassengerInfo_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var passengerInfo1 = new PassengerInfo("John", "Doe", "john.doe@example.com", "+1234567890", new DateTime(1990, 1, 1));
        var passengerInfo2 = new PassengerInfo("Jane", "Doe", "jane.doe@example.com", "+1234567890", new DateTime(1990, 1, 1));

        // Act & Assert
        passengerInfo1.Should().NotBe(passengerInfo2);
    }
}

