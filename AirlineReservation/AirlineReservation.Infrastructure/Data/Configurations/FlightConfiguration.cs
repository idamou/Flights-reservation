using AirlineReservation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineReservation.Infrastructure.Data.Configurations;

public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.FlightNumber)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(f => f.Origin)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.Destination)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.AircraftType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(f => f.Price)
            .HasPrecision(10, 2);

        builder.Property(f => f.DepartureTime)
            .IsRequired();

        builder.Property(f => f.ArrivalTime)
            .IsRequired();

        builder.Property(f => f.TotalSeats)
            .IsRequired();

        builder.Property(f => f.AvailableSeats)
            .IsRequired();

        builder.Property(f => f.CreatedAt)
            .IsRequired();

        builder.Property(f => f.UpdatedAt);

        builder.Ignore(f => f.DomainEvents);

        builder.HasIndex(f => new { f.Origin, f.Destination, f.DepartureTime })
            .HasDatabaseName("IX_Flight_Search");

        builder.HasIndex(f => f.FlightNumber)
            .IsUnique()
            .HasDatabaseName("IX_Flight_FlightNumber");
    }
}

