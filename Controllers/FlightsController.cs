using Microsoft.AspNetCore.Authorization;
using GBC_Travel_Group_48.Data;
using GBC_Travel_Group_48.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_48.Controllers
{
    public class FlightsController : Controller
    {
        private readonly ApplicationDbContext _context;

        private readonly ILogger<FlightsController> _logger;

        public FlightsController(ApplicationDbContext context, ILogger<FlightsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Flights
        // GET: Flights
        public async Task<IActionResult> Index(string searchString, decimal? maxPrice, string? sort)
        {
            var flights = from f in _context.Flights
                select f;

            if (!String.IsNullOrEmpty(searchString))
            {
                flights = flights.Where(s => s.Destination.ToLower().Contains(searchString.ToLower()) || s.Origin.ToLower().Contains(searchString.ToLower()) || s.Airline.ToLower().Contains(searchString.ToLower()));
            }

            if (maxPrice.HasValue) flights = flights.Where(x => x.Price <= maxPrice);
            flights = sort == "price_desc" ? flights.OrderByDescending(x => x.Price) : flights.OrderBy(x => x.Price);

            return View(await flights.ToListAsync());
        }
        // GET: Flights/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights
                .FirstOrDefaultAsync(m => m.FlightId == id);
            
            if (flight == null) return NotFound();

            return View(flight);
        }

        // GET: Flights/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Flights/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FlightId,Airline,FlightNumber,Origin,Destination,DepartureTime,ArrivalTime,Price,SeatsAvailable")] Flight flight)
        {
            if (ModelState.IsValid)
            {
                // Ensure DateTime is UTC for PostgreSQL compatibility
                flight.DepartureTime = DateTime.SpecifyKind(flight.DepartureTime, DateTimeKind.Utc);
                flight.ArrivalTime = DateTime.SpecifyKind(flight.ArrivalTime, DateTimeKind.Utc);

                _context.Add(flight);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Flight {Id} created", flight.FlightId);
                TempData["Success"] = $"Flight \"{flight.FlightNumber}\" was created.";
                return RedirectToAction(nameof(Index));
            }
            return View(flight);
        }
        // GET: Flights/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights.FindAsync(id);
            if (flight == null) return NotFound();

            return View(flight);
        }

        // POST: Flights/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FlightId,Airline,FlightNumber,Origin,Destination,DepartureTime,ArrivalTime,Price,SeatsAvailable")] Flight flight)
        {
            if (id != flight.FlightId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Ensure DateTime is UTC for PostgreSQL compatibility
                    flight.DepartureTime = DateTime.SpecifyKind(flight.DepartureTime, DateTimeKind.Utc);
                    flight.ArrivalTime = DateTime.SpecifyKind(flight.ArrivalTime, DateTimeKind.Utc);

                    _context.Update(flight);
                    await _context.SaveChangesAsync();
                _logger.LogInformation("Flight {Id} updated", flight.FlightId);
                TempData["Success"] = $"Flight \"{flight.FlightNumber}\" was updated.";
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.LogError(ex, "Could not update listing {Id}", id);
                    if (!_context.Flights.Any(e => e.FlightId == flight.FlightId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(flight);
        }

        // GET: Flights/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights
                .FirstOrDefaultAsync(m => m.FlightId == id);
            if (flight == null) return NotFound();

            return View(flight);
        }

        // POST: Flights/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await _context.Bookings.AnyAsync(b => b.FlightId == id))
            {
                TempData["Error"] = "This listing has bookings, so it cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

            var flight = await _context.Flights.FindAsync(id);
            if (flight != null)
            {
                _context.Flights.Remove(flight);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Flight {Id} deleted", flight.FlightId);
                TempData["Success"] = $"Flight \"{flight.FlightNumber}\" was deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}