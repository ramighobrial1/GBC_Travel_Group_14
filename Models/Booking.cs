using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GBC_Travel_Group_48.Models;

public class Booking
{
    public int BookingId { get; set; }
    [Required] public string UserId { get; set; } = string.Empty;
    public IdentityUser? User { get; set; }
    [Required, StringLength(20)] public string ServiceType { get; set; } = string.Empty;

    // Exactly one of these three is set
    public int? FlightId { get; set; }
    public Flight? Flight { get; set; }
    public int? HotelId { get; set; }
    public Hotel? Hotel { get; set; }
    public int? CarRentalId { get; set; }
    public CarRental? CarRental { get; set; }

    [Range(1, 1000)] public int Quantity { get; set; }
    public DateTime? StartDate { get; set; }
    [Range(1, 30)] public int? Duration { get; set; }
    [Range(0.01, 100000000)] public decimal TotalPrice { get; set; }
    public DateTime BookedOn { get; set; }
}

// What the booking form posts
public class BookingForm
{
    public int? FlightId { get; set; }
    public int? HotelId { get; set; }
    public int? CarRentalId { get; set; }
    [Range(1, 1000, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; } = 1;
    [DataType(DataType.Date)] public DateTime? StartDate { get; set; }
    [Range(1, 30, ErrorMessage = "Enter between 1 and 30.")]
    public int? Duration { get; set; }
}

public record Listing(string Service, string Name, string Details, decimal Price, int Available, string Unit, string? Per);
