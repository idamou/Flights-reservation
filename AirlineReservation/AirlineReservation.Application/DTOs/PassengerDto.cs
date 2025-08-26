namespace AirlineReservation.Application.DTOs;

public record PassengerDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTime DateOfBirth
)
{
    public string FullName => $"{FirstName} {LastName}";
}

