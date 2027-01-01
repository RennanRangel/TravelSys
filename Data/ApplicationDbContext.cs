using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ProjetoHotelAviao.Models;

namespace ProjetoHotelAviao.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flight> Flights { get; set; }
    public DbSet<FlightDateCapacity> FlightDateCapacities { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<HotelBooking> HotelBookings { get; set; }
    public DbSet<UserCard> UserCards { get; set; }
    public DbSet<AdminTask> AdminTasks { get; set; }
    public DbSet<Administrator> Administrators { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.Entity<Administrator>().ToTable("Administrators");

        builder.Entity<FlightDateCapacity>(entity =>
        {
            entity.ToTable("FlightDateCapacities");
            entity.HasKey(e => new { e.FlightId, e.TravelDate });
            entity.Property(e => e.TravelDate).HasColumnType("date");
            entity.Property(e => e.ReservedPassengers).HasDefaultValue(0);
            entity.Property(e => e.ReservedPets).HasDefaultValue(0);
            entity.HasOne(e => e.Flight)
                .WithMany()
                .HasForeignKey(e => e.FlightId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
