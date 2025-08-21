using CHPostal.Data;
using CHPostal.Models;
using CHPostal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CHPostal.Controllers
{
    public class LettersController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILetterService _svc;
        private readonly IDollAssignmentService _assigner;

        public LettersController(AppDbContext db, ILetterService svc, IDollAssignmentService assigner)
        {
            _db = db;
            _svc = svc;
            _assigner = assigner;  
        }

        public async Task<IActionResult> Index()
        {
            var data = await _db.Letters.Include(l => l.Client).Include(l => l.Doll).ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var l = await _db.Letters.Include(x => x.Client).Include(x => x.Doll).FirstOrDefaultAsync(x => x.Id == id);
            if (l == null) return NotFound();
            return View(l);
        }

        public async Task<IActionResult> Create()
        {
            await PrepareSelects();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Letter model)
        {
            if (!ModelState.IsValid)
            {
                await PrepareSelects();
                return View(model);
            }

            try
            {
                await _svc.CreateAsync(model, autoAssignDoll: model.DollId == null);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await PrepareSelects();
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var l = await _db.Letters.FindAsync(id);
            if (l == null) return NotFound();

            if (l.State != LetterState.Borrador)
            {
                TempData["Error"] = "Solo se pueden editar cartas en Borrador.";
                return RedirectToAction(nameof(Details), new { id });
            }

            await PrepareSelects();
            return View(l);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Letter model)
        {

            var entity = await _db.Letters.FindAsync(id);
            if (entity == null) return NotFound();


            if (entity.State != LetterState.Borrador)
            {
                TempData["Error"] = "Solo se pueden editar cartas en Borrador.";
                return RedirectToAction(nameof(Details), new { id });
            }


            if (!ModelState.IsValid)
            {
                await PrepareSelects();
                return View(model);
            }

            if (model.DollId != entity.DollId && model.DollId.HasValue)
            {
                var can = await _assigner.CanTakeMoreInProcessAsync(model.DollId.Value);
                if (!can)
                {
                    ModelState.AddModelError(string.Empty, "La doll seleccionada ya tiene 5 cartas en proceso.");
                    await PrepareSelects();
                    return View(model);
                }
            }


            entity.ClientId = model.ClientId;
            entity.DollId = model.DollId;     
            entity.Summary = model.Summary;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var l = await _db.Letters.Include(x => x.Client).Include(x => x.Doll).FirstOrDefaultAsync(x => x.Id == id);
            if (l == null) return NotFound();
            return View(l);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ok = await _svc.TryDeleteAsync(id);
            if (!ok) TempData["Error"] = "Solo se pueden eliminar cartas en Borrador.";
            return RedirectToAction(nameof(Index));
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdvanceState(int id)
        {
            var ok = await _svc.TryAdvanceStateAsync(id);
            if (!ok) TempData["Error"] = "Ya esta en el estado final, nose puede avanzar mas.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PrepareSelects()
        {
            ViewBag.ClientId = new SelectList(await _db.Clients.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
            ViewBag.DollId = new SelectList(await _db.Dolls.Where(d => d.IsActive).OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        }
    }
}