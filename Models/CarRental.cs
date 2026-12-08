using System.ComponentModel.DataAnnotations;

namespace GBC_Travel_Group_48.Models;

public class CarRental
{
    public int CarRentalId { get; set; }

    [Required, StringLength(100)]
    public string Company { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Car Model")]
    public string Model { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Car Type")]
    public string CarType { get; set; } = string.Empty;

    [Required, StringLength(150), Display(Name = "Pickup Location")]
    public string PickupLocation { get; set; } = string.Empty;

    [Range(0.01, 10000, ErrorMessage = "Price per day must be between $0.01 and $10,000."), Display(Name = "Price Per Day")]
    public decimal PricePerDay { get; set; }

    [Range(0, 1000, ErrorMessage = "Cars available must be between 0 and 1000."), Display(Name = "Cars Available")]
    public int CarsAvailable { get; set; }

    [StringLength(500), Display(Name = "Image URL (optional)")]
    public string? ImageUrl { get; set; }
}
