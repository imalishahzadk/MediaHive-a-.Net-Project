using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MediaHive.Models;

namespace MediaHive.Controllers
{
    public class RentalsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RentalsController(ApplicationDbContext context) => _context = context;

        // GET: Rentals
        public async Task<IActionResult> Index()
        {
            var rentals = await _context.Rentals
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Media)
                .ToListAsync();
            return View(rentals);
        }

        // GET: Rentals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var rental = await _context.Rentals
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Media)
                .FirstOrDefaultAsync(m => m.RentalId == id);

            if (rental == null) return NotFound();
            return View(rental);
        }

        // GET: Rentals/Create
        public IActionResult Create()
        {
            ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name");
            ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title");
            return View();
        }

        // POST: Rentals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,MediaId,DueDate,ReturnedOn")] Rental rental)
        {
            if (!ModelState.IsValid)
            {
                foreach (var kv in ModelState.Where(m => m.Value.Errors.Count > 0))
                    System.Console.WriteLine($"{kv.Key}: {string.Join(" | ", kv.Value.Errors.Select(e => e.ErrorMessage))}");

                ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", rental.UserId);
                ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", rental.MediaId);
                return View(rental);
            }

            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Rentals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var rental = await _context.Rentals.FindAsync(id);
            if (rental == null) return NotFound();

            ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", rental.UserId);
            ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", rental.MediaId);
            return View(rental);
        }

        // POST: Rentals/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RentalId,UserId,MediaId,DueDate,ReturnedOn")] Rental rental)
        {
            if (id != rental.RentalId) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", rental.UserId);
                ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", rental.MediaId);
                return View(rental);
            }

            // Safer update: only scalar props
            _context.Attach(rental);
            _context.Entry(rental).Property(r => r.UserId).IsModified = true;
            _context.Entry(rental).Property(r => r.MediaId).IsModified = true;
            _context.Entry(rental).Property(r => r.DueDate).IsModified = true;
            _context.Entry(rental).Property(r => r.ReturnedOn).IsModified = true;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Rentals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var rental = await _context.Rentals
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.Media)
                .FirstOrDefaultAsync(m => m.RentalId == id);

            if (rental == null) return NotFound();
            return View(rental);
        }

        // POST: Rentals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rental = await _context.Rentals.FindAsync(id);
            if (rental != null)
            {
                _context.Rentals.Remove(rental);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
