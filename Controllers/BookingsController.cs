using System.Security.Claims;
using GBC_Travel_Group_48.Data;
using GBC_Travel_Group_48.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_48.Controllers;

[Authorize]
public class BookingsController(ApplicationDbContext context, ILogger<BookingsController> logger) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Create(int? flightId, int? hotelId, int? carRentalId)
    {
        var form = new BookingForm { FlightId = flightId, HotelId = hotelId, CarRentalId = carRentalId };
        var listing = await FindListingAsync(form);
        if (listing == null) return NotFound();
        ViewBag.Listing = listing;
        return View(form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingForm form)
    {
        var listing = await FindListingAsync(form);
        if (listing == null) return NotFound();
        ViewBag.Listing = listing;

        if (form.Quantity > listing.Available)
            ModelState.AddModelError(nameof(form.Quantity), $"Only {listing.Available} {listing.Unit} available.");
        if (listing.Per != null)
        {
            if (form.StartDate == null || form.StartDate.Value.Date < DateTime.Today)
                ModelState.AddModelError(nameof(form.StartDate), "Choose today or a later date.");
            if (form.Duration == null)
                ModelState.AddModelError(nameof(form.Duration), $"Enter the number of {listing.Per}s.");
        }
        if (!ModelState.IsValid) return View(form);

        var booking = new Booking
        {
            UserId = UserId,
            ServiceType = listing.Service,
            Quantity = form.Quantity,
            BookedOn = DateTime.UtcNow,
            // Total is calculated on the server, never taken from the form
            TotalPrice = listing.Price * form.Quantity * (listing.Per == null ? 1 : form.Duration!.Value)
        };
        if (listing.Per != null)
        {
            booking.StartDate = DateTime.SpecifyKind(form.StartDate!.Value.Date, DateTimeKind.Utc);
            booking.Duration = form.Duration;
        }

        try
        {
            if (listing.Service == "Flight")
            {
                booking.FlightId = form.FlightId;
                (await context.Flights.FindAsync(form.FlightId))!.SeatsAvailable -= form.Quantity;
            }
            else if (listing.Service == "Hotel")
            {
                booking.HotelId = form.HotelId;
                (await context.Hotels.FindAsync(form.HotelId))!.RoomsAvailable -= form.Quantity;
            }
            else
            {
                booking.CarRentalId = form.CarRentalId;
                (await context.CarRentals.FindAsync(form.CarRentalId))!.CarsAvailable -= form.Quantity;
            }
            context.Bookings.Add(booking);
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not save booking for user {UserId}", UserId);
            ModelState.AddModelError(string.Empty, "Sorry, your booking could not be saved. Please try again.");
            return View(form);
        }

        logger.LogInformation("Booking {BookingId} created", booking.BookingId);
        TempData["Success"] = $"Booking #{booking.BookingId} confirmed: {listing.Name}. Total ${booking.TotalPrice:N2}.";
        return RedirectToAction(nameof(MyBookings));
    }

    public async Task<IActionResult> MyBookings() => View(await context.Bookings
        .Where(b => b.UserId == UserId)
        .Include(b => b.Flight).Include(b => b.Hotel).Include(b => b.CarRental)
        .OrderByDescending(b => b.BookedOn)
        .ToListAsync());

    private async Task<Listing?> FindListingAsync(BookingForm form)
    {
        if (form.FlightId != null)
        {
            var f = await context.Flights.FindAsync(form.FlightId);
            return f == null ? null : new("Flight", $"{f.Airline} {f.FlightNumber}", $"{f.Origin} to {f.Destination}, {f.DepartureTime:yyyy-MM-dd HH:mm}", f.Price, f.SeatsAvailable, "seats", null);
        }
        if (form.HotelId != null)
        {
            var h = await context.Hotels.FindAsync(form.HotelId);
            return h == null ? null : new("Hotel", h.Name, h.Location, h.PricePerNight, h.RoomsAvailable, "rooms", "night");
        }
        var c = await context.CarRentals.FindAsync(form.CarRentalId);
        return c == null ? null : new("Car Rental", $"{c.Model} ({c.Company})", c.PickupLocation, c.PricePerDay, c.CarsAvailable, "cars", "day");
    }
}
