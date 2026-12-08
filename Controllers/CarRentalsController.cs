using GBC_Travel_Group_48.Data;
using GBC_Travel_Group_48.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_48.Controllers;

public class CarRentalsController(ApplicationDbContext context, ILogger<CarRentalsController> logger) : Controller
{
    public async Task<IActionResult> Index(string? location, string? carType)
    {
        var cars = context.CarRentals.AsQueryable();
        if (!string.IsNullOrWhiteSpace(location))
            cars = cars.Where(c => c.PickupLocation.ToLower().Contains(location.ToLower()));
        if (!string.IsNullOrWhiteSpace(carType))
            cars = cars.Where(c => c.CarType.ToLower().Contains(carType.ToLower()));
        return View(await cars.OrderBy(c => c.PricePerDay).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var car = await context.CarRentals.FindAsync(id);
        return car == null ? NotFound() : View(car);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("CarRentalId,Company,Model,CarType,PickupLocation,PricePerDay,CarsAvailable,ImageUrl")] CarRental car)
    {
        if (!ModelState.IsValid) return View(car);
        context.Add(car);
        await context.SaveChangesAsync();
        return Done(car, "created");
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id) => await Details(id);

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("CarRentalId,Company,Model,CarType,PickupLocation,PricePerDay,CarsAvailable,ImageUrl")] CarRental car)
    {
        if (id != car.CarRentalId) return NotFound();
        if (!ModelState.IsValid) return View(car);
        context.Update(car);
        await context.SaveChangesAsync();
        return Done(car, "updated");
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id) => await Details(id);

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
            if (await context.Bookings.AnyAsync(b => b.CarRentalId == id))
            {
                TempData["Error"] = "This listing has bookings, so it cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

        var car = await context.CarRentals.FindAsync(id);
        if (car == null) return NotFound();
        context.Remove(car);
        await context.SaveChangesAsync();
        return Done(car, "deleted");
    }

    private IActionResult Done(CarRental car, string action)
    {
        logger.LogInformation("Car rental {Id} {Action}", car.CarRentalId, action);
        TempData["Success"] = $"Car rental \"{car.Model}\" was {action}.";
        return RedirectToAction(nameof(Index));
    }
}
