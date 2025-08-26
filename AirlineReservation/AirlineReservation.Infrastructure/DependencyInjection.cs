using AirlineReservation.Application.Interfaces;
using AirlineReservation.Infrastructure.Data;
using AirlineReservation.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AirlineReservation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
       
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString) || connectionString.Contains("localdb"))
        {
            services.AddDbContext<AirlineReservationDbContext>(options =>
                options.UseInMemoryDatabase("AirlineReservationDb"));
        }
        else
        {
            services.AddDbContext<AirlineReservationDbContext>(options =>
                options.UseSqlServer(connectionString,
                    b => b.MigrationsAssembly(typeof(AirlineReservationDbContext).Assembly.FullName)));
        }

        services.AddScoped<IFlightRepository, FlightRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}

