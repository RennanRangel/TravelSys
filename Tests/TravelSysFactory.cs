using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjetoHotelAviao.Data;
using ProjetoHotelAviao.Models;
using Xunit;

namespace ProjetoHotelAviao.Tests;

/// <summary>
/// Sobe a aplicação real com o DbInitializer desligado e o ApplicationDbContext
/// apontando para uma base SQLite em memória mantida aberta durante toda a fixture.
/// </summary>
public class TravelSysFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? _connection;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultDatabase", "server=localhost;database=travel_tests;user=tests;password=tests");
        builder.UseSetting("Database:RunInitializer", "false");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultDatabase"] = "server=localhost;database=travel_tests;user=tests;password=tests",
                ["Database:RunInitializer"] = "false"
            });
        });

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(_connection));
            services.AddSingleton<DbConnection>(_connection);

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();
        });
    }

    public async Task<(string UserId, string Email)> CreateUserAsync(string email, string password = "Password1", string? role = null)
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (role != null && !await roleManager.RoleExistsAsync(role))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
            Assert.True(roleResult.Succeeded);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "Test",
            LastName = "User",
            CreatedAt = DateTime.UtcNow,
            IsBCryptPassword = false,
            Role = UserRole.USER
        };

        var result = await userManager.CreateAsync(user, password);
        Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(e => e.Description)));

        if (role != null)
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            Assert.True(roleResult.Succeeded);
        }

        return (user.Id, email);
    }

    public async Task<int> AddBookingAsync(string userId, string email, string ticketNumber, string airline = "TestAir")
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var flight = new Flight
        {
            Airline = airline,
            Logo = "logo.png",
            From = "GRU",
            To = "GIG",
            Departure = "08:00",
            Arrival = "09:00",
            Duration = "1h",
            Stops = "Direto",
            Price = 250m,
            Rating = 4.5m,
            Reviews = 10,
            SeatCapacity = 20,
            PetCapacity = 5
        };
        db.Flights.Add(flight);
        await db.SaveChangesAsync();

        var booking = new Booking
        {
            UserId = userId,
            UserEmail = email,
            UserName = "Test User",
            FlightId = flight.Id,
            BookingDate = DateTime.UtcNow,
            PaymentType = "full",
            TotalPrice = 250m,
            Status = "Confirmed",
            TicketNumber = ticketNumber,
            Gate = "A1",
            Seat = "12A",
            PassengerCount = 1,
            TravelDate = new DateTime(2027, 1, 10)
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return booking.Id;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection?.Dispose();
            _connection = null;
        }
    }
}
