using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediaHive.Models;

namespace MediaHive.Controllers
{
    public class MediaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MediaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Media
        public async Task<IActionResult> Index()
        {
            var mediaList = await _context.Media.AsNoTracking().ToListAsync();
            return View(mediaList);
        }

        // GET: Media/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var media = await _context.Media.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (media == null) return NotFound();

            return View(media);
        }

        // GET: Media/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Media/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MediaId,Title,Type,Genre,Description,CoverImage")] Media media)
        {
            if (!ModelState.IsValid) return View(media);

            _context.Add(media);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Media/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var media = await _context.Media.FindAsync(id);
            if (media == null) return NotFound();

            return View(media);
        }

        // POST: Media/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MediaId,Title,Type,Genre,Description,CoverImage")] Media media)
        {
            if (id != media.Id) return NotFound();
            if (!ModelState.IsValid) return View(media);

            try
            {
                // Safer update: attach and mark only scalar props modified
                _context.Attach(media);
                _context.Entry(media).Property(m => m.MediaId).IsModified = true;
                _context.Entry(media).Property(m => m.Title).IsModified = true;
                _context.Entry(media).Property(m => m.Type).IsModified = true;
                _context.Entry(media).Property(m => m.Genre).IsModified = true;
                _context.Entry(media).Property(m => m.Description).IsModified = true;
                _context.Entry(media).Property(m => m.CoverImage).IsModified = true;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Media.AnyAsync(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Media/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var media = await _context.Media.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (media == null) return NotFound();

            return View(media);
        }

        // POST: Media/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var media = await _context.Media.FindAsync(id);
            if (media != null)
            {
                _context.Media.Remove(media);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
