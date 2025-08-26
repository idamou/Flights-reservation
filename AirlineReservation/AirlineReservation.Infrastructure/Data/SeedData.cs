using AirlineReservation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirlineReservation.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AirlineReservationDbContext context)
    {
        if (await context.Flights.AnyAsync())
        {
            return;
        }

        var flights = new List<Flight>
        {
            new Flight(
                "AF123",
                "Paris",
                "New York",
                DateTime.UtcNow.AddDays(1).Date.AddHours(10),
                DateTime.UtcNow.AddDays(1).Date.AddHours(18),
                599.99m,
                180,
                "Boeing 777"
            ),
            new Flight(
                "BA456",
                "London",
                "Tokyo",
                DateTime.UtcNow.AddDays(2).Date.AddHours(14),
                DateTime.UtcNow.AddDays(3).Date.AddHours(8),
                899.99m,
                200,
                "Airbus A380"
            ),
            new Flight(
                "LH789",
                "Frankfurt",
                "Los Angeles",
                DateTime.UtcNow.AddDays(3).Date.AddHours(16),
                DateTime.UtcNow.AddDays(4).Date.AddHours(2),
                749.99m,
                150,
                "Boeing 747"
            ),
            new Flight(
                "AF124",
                "Paris",
                "Tokyo",
                DateTime.UtcNow.AddDays(1).Date.AddHours(22),
                DateTime.UtcNow.AddDays(2).Date.AddHours(16),
                999.99m,
                180,
                "Airbus A350"
            ),
            new Flight(
                "BA457",
                "London",
                "New York",
                DateTime.UtcNow.AddDays(2).Date.AddHours(8),
                DateTime.UtcNow.AddDays(2).Date.AddHours(16),
                649.99m,
                200,
                "Boeing 787"
            ),
            new Flight(
                "LH790",
                "Munich",
                "Singapore",
                DateTime.UtcNow.AddDays(4).Date.AddHours(12),
                DateTime.UtcNow.AddDays(5).Date.AddHours(6),
                1199.99m,
                160,
                "Airbus A340"
            ),
            new Flight(
                "AF125",
                "Lyon",
                "Montreal",
                DateTime.UtcNow.AddDays(5).Date.AddHours(15),
                DateTime.UtcNow.AddDays(5).Date.AddHours(23),
                549.99m,
                140,
                "Boeing 737"
            ),
            new Flight(
                "BA458",
                "Manchester",
                "Dubai",
                DateTime.UtcNow.AddDays(6).Date.AddHours(20),
                DateTime.UtcNow.AddDays(7).Date.AddHours(8),
                799.99m,
                180,
                "Boeing 777"
            )
        };

        await context.Flights.AddRangeAsync(flights);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ {flights.Count} vols de test ajoutés à la base de données");
    }
}

