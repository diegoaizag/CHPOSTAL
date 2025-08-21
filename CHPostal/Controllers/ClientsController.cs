using CHPostal.Data;
using CHPostal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CHPostal.Controllers
{
    public class ClientsController : Controller
    {
        private readonly AppDbContext _db;
        public ClientsController(AppDbContext db) { _db = db; }

        // GET: Clients
        public async Task<IActionResult> Index(string? q, string? city)
        {
            var query = _db.Clients.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(c => c.Name.Contains(q));
            if (!string.IsNullOrWhiteSpace(city)) query = query.Where(c => c.City.Contains(city));
            return View(await query.OrderBy(c => c.Name).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var c = await _db.Clients.Include(x => x.Letters).FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            return View(c);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Clients.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var c = await _db.Clients.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Client model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var c = await _db.Clients.FindAsync(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _db.Clients.FindAsync(id);
            if (c != null) { _db.Clients.Remove(c); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}