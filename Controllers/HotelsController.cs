using Microsoft.AspNetCore.Authorization;
using GBC_Travel_Group_48.Data;
using GBC_Travel_Group_48.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GBC_Travel_Group_48.Controllers
{
    public class HotelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Hotels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(m => m.HotelId == id);
            
            if (hotel == null) return NotFound();

            return View(hotel);
        }

        // GET: Hotels/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Hotels/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HotelId,Name,Location,StarRating,PricePerNight,RoomsAvailable,Amenities,ImageUrl")] Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hotel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(hotel);
        }
        // GET: Hotels/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null) return NotFound();

            return View(hotel);
        }

        // POST: Hotels/Edit/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HotelId,Name,Location,StarRating,PricePerNight,RoomsAvailable,Amenities,ImageUrl")] Hotel hotel)
        {
            if (id != hotel.HotelId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hotel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Hotels.Any(e => e.HotelId == hotel.HotelId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(hotel);
        }

        // GET: Hotels/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(m => m.HotelId == id);
            if (hotel == null) return NotFound();

            return View(hotel);
        }

        // POST: Hotels/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await _context.Bookings.AnyAsync(b => b.HotelId == id))
            {
                TempData["Error"] = "This listing has bookings, so it cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        // GET: Hotels
        public async Task<IActionResult> Index(string searchString, decimal? maxPrice, string? sort)
        {
            var hotels = from h in _context.Hotels
                select h;

            if (!String.IsNullOrEmpty(searchString))
            {
                hotels = hotels.Where(s => s.Location.ToLower().Contains(searchString.ToLower()) || s.Name.ToLower().Contains(searchString.ToLower()));
            }

            if (maxPrice.HasValue) hotels = hotels.Where(x => x.PricePerNight <= maxPrice);
            hotels = sort == "price_desc" ? hotels.OrderByDescending(x => x.PricePerNight) : hotels.OrderBy(x => x.PricePerNight);

            return View(await hotels.ToListAsync());
        }
    }
}