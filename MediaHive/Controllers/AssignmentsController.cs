using System.Linq;
using System.Threading.Tasks;
using MediaHive.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediaHive.Controllers
{
    public class AssignmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AssignmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Assignments
        public async Task<IActionResult> Index()
        {
            var assignments = await _context.Assignments
                .AsNoTracking()
                .Include(a => a.Media)
                .Include(a => a.Club)
                .ToListAsync();

            return View(assignments);
        }

        // GET: Assignments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var assignment = await _context.Assignments
                .AsNoTracking()
                .Include(a => a.Media)
                .Include(a => a.Club)
                .FirstOrDefaultAsync(m => m.AssignmentId == id);

            if (assignment == null) return NotFound();
            return View(assignment);
        }

        // GET: Assignments/Create
        public IActionResult Create()
        {
            ViewData["MediaId"] = new SelectList(_context.Media.AsNoTracking(), "Id", "Title");
            ViewData["ClubId"] = new SelectList(_context.Clubs.AsNoTracking(), "Id", "Name");
            return View();
        }

        // POST: Assignments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MediaId,ClubId,DueDate,ReturnedOn")] Assignment assignment)
        {
            if (!ModelState.IsValid)
            {
                // Log validation errors to console (useful while developing)
                foreach (var kv in ModelState.Where(m => m.Value.Errors.Count > 0))
                    System.Console.WriteLine($"{kv.Key}: {string.Join(" | ", kv.Value.Errors.Select(e => e.ErrorMessage))}");

                ViewData["MediaId"] = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", assignment.MediaId);
                ViewData["ClubId"] = new SelectList(_context.Clubs.AsNoTracking(), "Id", "Name", assignment.ClubId);
                return View(assignment);
            }

            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Assignments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null) return NotFound();

            ViewData["MediaId"] = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", assignment.MediaId);
            ViewData["ClubId"] = new SelectList(_context.Clubs.AsNoTracking(), "Id", "Name", assignment.ClubId);
            return View(assignment);
        }

        // POST: Assignments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AssignmentId,MediaId,ClubId,DueDate,ReturnedOn")] Assignment assignment)
        {
            if (id != assignment.AssignmentId) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["MediaId"] = new SelectList(_context.Media.AsNoTracking(), "Id", "Title", assignment.MediaId);
                ViewData["ClubId"] = new SelectList(_context.Clubs.AsNoTracking(), "Id", "Name", assignment.ClubId);
                return View(assignment);
            }

            try
            {
                // Safer update: attach and mark scalar fields only
                _context.Attach(assignment);
                _context.Entry(assignment).Property(a => a.MediaId).IsModified = true;
                _context.Entry(assignment).Property(a => a.ClubId).IsModified = true;
                _context.Entry(assignment).Property(a => a.DueDate).IsModified = true;
                _context.Entry(assignment).Property(a => a.ReturnedOn).IsModified = true;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AssignmentExists(assignment.AssignmentId)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Assignments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var assignment = await _context.Assignments
                .AsNoTracking()
                .Include(a => a.Media)
                .Include(a => a.Club)
                .FirstOrDefaultAsync(m => m.AssignmentId == id);

            if (assignment == null) return NotFound();
            return View(assignment);
        }

        // POST: Assignments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment != null)
            {
                _context.Assignments.Remove(assignment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AssignmentExists(int id)
            => _context.Assignments.Any(e => e.AssignmentId == id);
    }
}
