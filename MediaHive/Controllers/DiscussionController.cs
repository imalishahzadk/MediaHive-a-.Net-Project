using MediaHive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediaHive.Controllers
{
    public class DiscussionController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DiscussionController(ApplicationDbContext context) => _context = context;

        // GET: Discussion
        public async Task<IActionResult> Index()
        {
            var discussions = await _context.Discussions
                .AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.Media)
                .ToListAsync();
            return View(discussions);
        }

        // GET: Discussion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var discussion = await _context.Discussions
                .AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.Media)
                .FirstOrDefaultAsync(m => m.DiscussionId == id);

            if (discussion == null) return NotFound();
            return View(discussion);
        }

        // GET: Discussion/Create
        public IActionResult Create()
        {
            ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name");
            ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title");
            return View();
        }

        // POST: Discussion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,MediaId,Rating,Comment")] Discussion discussion)
        {
            if (!ModelState.IsValid)
            {
                foreach (var kv in ModelState.Where(m => m.Value.Errors.Count > 0))
                    System.Console.WriteLine($"{kv.Key}: {string.Join(" | ", kv.Value.Errors.Select(e => e.ErrorMessage))}");

                ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", discussion.UserId);
                ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", discussion.MediaId);
                return View(discussion);
            }

            _context.Discussions.Add(discussion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Discussion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var discussion = await _context.Discussions.FindAsync(id);
            if (discussion == null) return NotFound();

            ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", discussion.UserId);
            ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", discussion.MediaId);
            return View(discussion);
        }

        // POST: Discussion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DiscussionId,UserId,MediaId,Rating,Comment")] Discussion discussion)
        {
            if (id != discussion.DiscussionId) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Users = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", discussion.UserId);
                ViewBag.Media = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", discussion.MediaId);
                return View(discussion);
            }

            // safer update: only scalar props
            _context.Attach(discussion);
            _context.Entry(discussion).Property(d => d.UserId).IsModified = true;
            _context.Entry(discussion).Property(d => d.MediaId).IsModified = true;
            _context.Entry(discussion).Property(d => d.Rating).IsModified = true;
            _context.Entry(discussion).Property(d => d.Comment).IsModified = true;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Discussion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var discussion = await _context.Discussions
                .AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.Media)
                .FirstOrDefaultAsync(m => m.DiscussionId == id);
            if (discussion == null) return NotFound();
            return View(discussion);
        }

        // POST: Discussion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var discussion = await _context.Discussions.FindAsync(id);
            if (discussion != null)
            {
                _context.Discussions.Remove(discussion);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DiscussionExists(int id) =>
            _context.Discussions.Any(e => e.DiscussionId == id);
    }
}
