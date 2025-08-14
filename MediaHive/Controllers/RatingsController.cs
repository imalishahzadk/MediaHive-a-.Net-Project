using MediaHive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediaHive.Controllers
{
    public class RatingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RatingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ratings
        public async Task<IActionResult> Index()
        {
            var ratings = _context.Ratings
                .Include(r => r.User)
                .Include(r => r.Media);
            return View(await ratings.ToListAsync());
        }

        // GET: Ratings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var rating = await _context.Ratings
                .Include(r => r.User)
                .Include(r => r.Media)
                .FirstOrDefaultAsync(m => m.RatingId == id);

            if (rating == null)
                return NotFound();

            return View(rating);
        }

        // GET: Ratings/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name");
            ViewData["MediaId"] = new SelectList(_context.Media, "Id", "Title");
            return View();
        }

        // POST: Ratings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RatingId,UserId,MediaId,RatingValue")] Rating rating)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rating);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", rating.UserId);
            ViewData["MediaId"] = new SelectList(_context.Media, "Id", "Title", rating.MediaId);
            return View(rating);
        }

        // GET: Ratings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var rating = await _context.Ratings.FindAsync(id);
            if (rating == null)
                return NotFound();

            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", rating.UserId);
            ViewData["MediaId"] = new SelectList(_context.Media, "Id", "Title", rating.MediaId);
            return View(rating);
        }

        // POST: Ratings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RatingId,UserId,MediaId,RatingValue")] Rating rating)
        {
            if (id != rating.RatingId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rating);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RatingExists(rating.RatingId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", rating.UserId);
            ViewData["MediaId"] = new SelectList(_context.Media, "Id", "Title", rating.MediaId);
            return View(rating);
        }

        // GET: Ratings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var rating = await _context.Ratings
                .Include(r => r.User)
                .Include(r => r.Media)
                .FirstOrDefaultAsync(m => m.RatingId == id);

            if (rating == null)
                return NotFound();

            return View(rating);
        }

        // POST: Ratings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rating = await _context.Ratings.FindAsync(id);
            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RatingExists(int id)
        {
            return _context.Ratings.Any(e => e.RatingId == id);
        }
    }
}
