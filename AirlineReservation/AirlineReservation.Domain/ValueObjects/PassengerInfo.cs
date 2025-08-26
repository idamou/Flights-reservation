namespace AirlineReservation.Domain.ValueObjects;

public record PassengerInfo
{
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Email { get; init; }
    public string PhoneNumber { get; init; }
    public DateTime DateOfBirth { get; init; }

    public PassengerInfo(
        string firstName,
        string lastName,
        string email,
        string? phoneNumber,
        DateTime dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));
        
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));
        
        var trimmedEmail = email?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedEmail) || !IsValidEmail(trimmedEmail))
            throw new ArgumentException("Valid email is required", nameof(email));
        
        if (dateOfBirth >= DateTime.Today)
            throw new ArgumentException("Date of birth must be in the past", nameof(dateOfBirth));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = trimmedEmail.ToLowerInvariant();
        PhoneNumber = phoneNumber?.Trim() ?? string.Empty;
        DateOfBirth = dateOfBirth.Date;
    }

    public string FullName => $"{FirstName} {LastName}";

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}

