using CHPostal.Data;
using CHPostal.Models;
using CHPostal.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CHPostal.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _db;
        public ReportsController(AppDbContext db) { _db = db; }


        public async Task<IActionResult> Dolls(DateTime? from, DateTime? to)
        {
            DateTime? toExclusive = to?.Date.AddDays(1);

            var data = await _db.Dolls
                .OrderBy(d => d.Name)
                .Select(d => new DollReportRow
                {
                    DollId = d.Id,
                    Doll = d.Name,
                    TotalSent = _db.Letters.Count(l =>
                        l.DollId == d.Id &&
                        l.State == LetterState.Enviado &&
                        (!from.HasValue || l.Date >= from.Value) &&
                        (!toExclusive.HasValue || l.Date < toExclusive.Value)),
                    DistinctClients = _db.Letters
                        .Where(l =>
                            l.DollId == d.Id &&
                            l.State == LetterState.Enviado &&
                            (!from.HasValue || l.Date >= from.Value) &&
                            (!toExclusive.HasValue || l.Date < toExclusive.Value))
                        .Select(l => l.ClientId)
                        .Distinct()
                        .Count()
                })
                .OrderByDescending(r => r.TotalSent)
                .ThenBy(r => r.Doll)
                .ToListAsync();

            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            return View(data);
        }


        public async Task<IActionResult> DollsCsv(DateTime? from, DateTime? to)
        {
            DateTime? toExclusive = to?.Date.AddDays(1);

            var rows = await _db.Dolls
                .Select(d => new
                {
                    d.Name,
                    TotalSent = _db.Letters.Count(l =>
                        l.DollId == d.Id &&
                        l.State == LetterState.Enviado &&
                        (!from.HasValue || l.Date >= from.Value) &&
                        (!toExclusive.HasValue || l.Date < toExclusive.Value)),
                    DistinctClients = _db.Letters
                        .Where(l =>
                            l.DollId == d.Id &&
                            l.State == LetterState.Enviado &&
                            (!from.HasValue || l.Date >= from.Value) &&
                            (!toExclusive.HasValue || l.Date < toExclusive.Value))
                        .Select(l => l.ClientId)
                        .Distinct()
                        .Count()
                })
                .OrderByDescending(x => x.TotalSent)
                .ThenBy(x => x.Name)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("Doll,CartasEnviadas,ClientesDistintos");
            foreach (var r in rows)
                sb.AppendLine($"{r.Name},{r.TotalSent},{r.DistinctClients}");

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "reporte_dolls.csv");
        }
    }
}