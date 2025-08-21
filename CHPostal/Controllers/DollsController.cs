using CHPostal.Data;
using CHPostal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CHPostal.Controllers
{
    public class DollsController : Controller
    {
        private readonly AppDbContext _db;
        public DollsController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index() => View(await _db.Dolls.ToListAsync());

        public async Task<IActionResult> Details(int id)
        {
            var d = await _db.Dolls.Include(x => x.Letters).FirstOrDefaultAsync(x => x.Id == id);
            if (d == null) return NotFound();
            return View(d);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doll model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Dolls.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var d = await _db.Dolls.FindAsync(id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Doll model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var d = await _db.Dolls.FindAsync(id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var d = await _db.Dolls.FindAsync(id);
            if (d != null) { _db.Dolls.Remove(d); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}