using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MediaHive.Models;

public class ClubsController : Controller
{
    private readonly ApplicationDbContext _context;
    public ClubsController(ApplicationDbContext context) { _context = context; }

    public async Task<IActionResult> Index()
    {
        var clubs = _context.Clubs.AsNoTracking().Include(c => c.Creator);
        return View(await clubs.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var club = await _context.Clubs.AsNoTracking()
            .Include(c => c.Creator)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (club == null) return NotFound();
        return View(club);
    }

    // GET: Clubs/Create
    public IActionResult Create()
    {
        ViewData["CreatedBy"] = new SelectList(_context.Users.AsNoTracking(), "Id", "Name");
        return View();
    }

    // POST: Clubs/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,JoinedOn,CreatedBy")] Club club)
    {
        if (!ModelState.IsValid)
        {
            ViewData["CreatedBy"] = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", club.CreatedBy);
            return View(club);
        }

        club.JoinedOn ??= DateTime.UtcNow;
        _context.Clubs.Add(club);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Clubs/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var club = await _context.Clubs.FindAsync(id);
        if (club == null) return NotFound();

        ViewData["CreatedBy"] = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", club.CreatedBy);
        return View(club);
    }

    // POST: Clubs/Edit/5  (allow changing CreatedBy if you want — or remove it from Bind)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,JoinedOn,CreatedBy")] Club club)
    {
        if (id != club.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["CreatedBy"] = new SelectList(_context.Users.AsNoTracking(), "Id", "Name", club.CreatedBy);
            return View(club);
        }

        _context.Attach(club);
        _context.Entry(club).Property(c => c.Name).IsModified = true;
        _context.Entry(club).Property(c => c.JoinedOn).IsModified = true;
        _context.Entry(club).Property(c => c.CreatedBy).IsModified = true;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var club = await _context.Clubs.AsNoTracking()
            .Include(c => c.Creator)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (club == null) return NotFound();
        return View(club);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var club = await _context.Clubs.FindAsync(id);
        if (club != null) { _context.Clubs.Remove(club); await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
