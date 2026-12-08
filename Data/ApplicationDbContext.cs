using GBC_Travel_Group_48.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_48.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Flight> Flights { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Start new ids after the seeded ones (PostgreSQL)
            modelBuilder.Entity<Hotel>().Property(h => h.HotelId).HasIdentityOptions(startValue: 100);
            modelBuilder.Entity<Flight>().Property(x => x.FlightId).HasIdentityOptions(startValue: 100);

            // Seed Hotels
            modelBuilder.Entity<Hotel>().HasData(
                new Hotel { HotelId = 1, Name = "Grand Toronto Hotel", Location = "Toronto, ON", StarRating = 4, RoomsAvailable = 12, Amenities = "Wi-Fi, Pool, Gym", PricePerNight = 250.00m },
                new Hotel { HotelId = 2, Name = "Markham Suites", Location = "Markham, ON", StarRating = 3, RoomsAvailable = 8, Amenities = "Wi-Fi, Parking", PricePerNight = 180.00m },
                new Hotel { HotelId = 3, Name = "Niagara Fallsview Lodge", Location = "Niagara Falls, ON", StarRating = 5, RoomsAvailable = 5, Amenities = "Wi-Fi, Spa, Breakfast", PricePerNight = 320.00m },
                new Hotel { HotelId = 4, Name = "Rideau Grand", Location = "Ottawa, ON", StarRating = 5, PricePerNight = 249m, RoomsAvailable = 10, Amenities = "Wi-Fi" },
                new Hotel { HotelId = 5, Name = "Old Port Suites", Location = "Montreal, QC", StarRating = 4, PricePerNight = 159m, RoomsAvailable = 10, Amenities = "Wi-Fi" }
            );

            // Seed Flights (using UTC for PostgreSQL compatibility)
            modelBuilder.Entity<Flight>().HasData(
                new Flight 
                { 
                    FlightId = 1, 
                    Airline = "Air Canada", 
                    FlightNumber = "AC123", 
                    Origin = "Toronto (YYZ)", 
                    Destination = "Vancouver (YVR)", 
                    DepartureTime = new DateTime(2026, 11, 15, 8, 0, 0, DateTimeKind.Utc), 
                    ArrivalTime = new DateTime(2026, 11, 15, 11, 0, 0, DateTimeKind.Utc), 
                    Price = 350.00m, 
                    SeatsAvailable = 45 
                },
                new Flight 
                { 
                    FlightId = 2, 
                    Airline = "WestJet", 
                    FlightNumber = "WS456", 
                    Origin = "Toronto (YYZ)", 
                    Destination = "Calgary (YYC)", 
                    DepartureTime = new DateTime(2026, 11, 16, 10, 30, 0, DateTimeKind.Utc), 
                    ArrivalTime = new DateTime(2026, 11, 16, 13, 0, 0, DateTimeKind.Utc), 
                    Price = 290.00m, 
                    SeatsAvailable = 30 
                },
                new Flight { FlightId = 3, Airline = "Porter", FlightNumber = "PD789", Origin = "Toronto (YYZ)", Destination = "Halifax (YHZ)", DepartureTime = new DateTime(2027, 1, 10, 9, 0, 0, DateTimeKind.Utc), ArrivalTime = new DateTime(2027, 1, 10, 12, 0, 0, DateTimeKind.Utc), Price = 210m, SeatsAvailable = 40 },
                new Flight { FlightId = 4, Airline = "Air Canada", FlightNumber = "AC870", Origin = "Toronto (YYZ)", Destination = "Montreal (YUL)", DepartureTime = new DateTime(2027, 1, 11, 9, 0, 0, DateTimeKind.Utc), ArrivalTime = new DateTime(2027, 1, 11, 12, 0, 0, DateTimeKind.Utc), Price = 160m, SeatsAvailable = 40 },
                new Flight { FlightId = 5, Airline = "WestJet", FlightNumber = "WS222", Origin = "Toronto (YYZ)", Destination = "Winnipeg (YWG)", DepartureTime = new DateTime(2027, 1, 12, 9, 0, 0, DateTimeKind.Utc), ArrivalTime = new DateTime(2027, 1, 12, 12, 0, 0, DateTimeKind.Utc), Price = 275m, SeatsAvailable = 40 }
            );
        }
    }
}