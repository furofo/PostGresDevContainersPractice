using Microsoft.EntityFrameworkCore;
using System;

namespace PostgresAirApp;

public class PostgresAirContext : DbContext
{
    public PostgresAirContext(DbContextOptions<PostgresAirContext> options) : base(options)
    {
    }

    public DbSet<Airport> Airports { get; set; }
    public DbSet<Aircraft> Aircraft { get; set; }
    public DbSet<Flight> Flights { get; set; }
    public DbSet<Passenger> Passengers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // When in dev container, use container name; otherwise use localhost
            var host = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true" 
                ? "postgres_air"  // Container name on Docker network
                : "localhost";    // Local development
            
            var username = Environment.GetEnvironmentVariable("POSTGRES_USER") ?? "furofo";
            var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD") ?? "";
                
            optionsBuilder
                .UseNpgsql(
                    $"Host={host};Port=5432;Database=postgres_air;Username={username};Password={password};Application Name=PostgresAirApp",
                    options => options.SetPostgresVersion(new Version(9, 6))
                )
                .AddInterceptors(new QueryTaggingInterceptor())  // Add query tagging
                .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
                .EnableSensitiveDataLogging() // Shows parameter values in logs
                .EnableDetailedErrors();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("postgres_air");

        modelBuilder.Entity<Airport>(entity =>
        {
            entity.ToTable("airport");
            entity.HasKey(e => e.AirportCode);
            entity.Property(e => e.AirportCode).HasColumnName("airport_code");
            entity.Property(e => e.AirportName).HasColumnName("airport_name");
            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.AirportTz).HasColumnName("airport_tz");
            entity.Property(e => e.Continent).HasColumnName("continent");
            entity.Property(e => e.IsoCountry).HasColumnName("iso_country");
            entity.Property(e => e.IsoRegion).HasColumnName("iso_region");
            entity.Property(e => e.Intnl).HasColumnName("intnl");
        });

        modelBuilder.Entity<Aircraft>(entity =>
        {
            entity.ToTable("aircraft");
            entity.HasKey(e => e.Code);
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Model).HasColumnName("model");
        });

        modelBuilder.Entity<Flight>(entity =>
        {
            entity.ToTable("flight");
            entity.HasKey(e => e.FlightId);
            entity.Property(e => e.FlightId).HasColumnName("flight_id");
            entity.Property(e => e.FlightNo).HasColumnName("flight_no");
            entity.Property(e => e.ScheduledDeparture).HasColumnName("scheduled_departure");
            entity.Property(e => e.ScheduledArrival).HasColumnName("scheduled_arrival");
        });

        modelBuilder.Entity<Passenger>(entity =>
        {
            entity.ToTable("passenger");
            entity.HasKey(e => e.PassengerId);
            entity.Property(e => e.PassengerId).HasColumnName("passenger_id");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.LastName).HasColumnName("last_name");
        });
    }
}

// Entity classes
public class Airport
{
    public string AirportCode { get; set; } = string.Empty;
    public string AirportName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string AirportTz { get; set; } = string.Empty;
    public string? Continent { get; set; }
    public string? IsoCountry { get; set; }
    public string? IsoRegion { get; set; }
    public bool Intnl { get; set; }
}

public class Aircraft
{
    public string Code { get; set; } = string.Empty;
    public string? Model { get; set; }
}

public class Flight
{
    public int FlightId { get; set; }
    public string? FlightNo { get; set; }
    public DateTime? ScheduledDeparture { get; set; }
    public DateTime? ScheduledArrival { get; set; }
}

public class Passenger
{
    public int PassengerId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
