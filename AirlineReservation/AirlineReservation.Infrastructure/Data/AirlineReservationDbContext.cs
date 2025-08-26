using AirlineReservation.Domain.Entities;
using AirlineReservation.Domain.Events;
using AirlineReservation.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace AirlineReservation.Infrastructure.Data;

public class AirlineReservationDbContext : DbContext
{
    public AirlineReservationDbContext(DbContextOptions<AirlineReservationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flight> Flights { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new FlightConfiguration());
        modelBuilder.ApplyConfiguration(new ReservationConfiguration());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await PublishDomainEventsAsync();
        
        return await base.SaveChangesAsync(cancellationToken);
    }

    private Task PublishDomainEventsAsync()
    {
        var entities = ChangeTracker
            .Entries<BaseEntity>()
            .Where(x => x.Entity.DomainEvents.Any())
            .Select(x => x.Entity)
            .ToList();

        var domainEvents = entities
            .SelectMany(x => x.DomainEvents)
            .ToList();

        entities.ForEach(entity => entity.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            Console.WriteLine($"Domain event published: {domainEvent.GetType().Name}");
        }

        return Task.CompletedTask;
    }
}

