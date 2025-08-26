using AirlineReservation.Domain.Entities;
using AirlineReservation.Domain.Enums;
using AirlineReservation.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirlineReservation.Infrastructure.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.ReservationNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(r => r.FlightId)
            .IsRequired();

        builder.Property(r => r.NumberOfSeats)
            .IsRequired();

        builder.Property(r => r.TotalPrice)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(r => r.ReservationDate)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        builder.OwnsOne(r => r.PassengerInfo, p =>
        {
            p.Property(pi => pi.FirstName)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("PassengerFirstName");

            p.Property(pi => pi.LastName)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("PassengerLastName");

            p.Property(pi => pi.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("PassengerEmail");

            p.Property(pi => pi.PhoneNumber)
                .HasMaxLength(20)
                .HasColumnName("PassengerPhoneNumber");

            p.Property(pi => pi.DateOfBirth)
                .IsRequired()
                .HasColumnName("PassengerDateOfBirth");
        });

        builder.HasOne(r => r.Flight)
            .WithMany()
            .HasForeignKey(r => r.FlightId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(r => r.DomainEvents);

        builder.HasIndex(r => r.ReservationNumber)
            .IsUnique()
            .HasDatabaseName("IX_Reservation_ReservationNumber");

        builder.HasIndex(r => r.FlightId)
            .HasDatabaseName("IX_Reservation_FlightId");

    }
}

