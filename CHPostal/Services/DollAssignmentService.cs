using CHPostal.Data;
using CHPostal.Models;
using Microsoft.EntityFrameworkCore;

namespace CHPostal.Services
{
    public class DollAssignmentService : IDollAssignmentService
    {
        private readonly AppDbContext _db;
        public DollAssignmentService(AppDbContext db) => _db = db;

        public async Task<Doll?> SuggestAsync()
        {
            // ordena por cantidad en proceso ascendente
            var dolls = await _db.Dolls.Where(d => d.IsActive).ToListAsync();
            foreach (var d in dolls.OrderBy(d => InProcessCount(d.Id)))
            {
                if (await CanTakeMoreInProcessAsync(d.Id)) return d;
            }
            return null;
        }

        private int InProcessCount(int dollId) =>
            _db.Letters.Count(l => l.DollId == dollId &&
                                   (l.State == LetterState.Borrador || l.State == LetterState.Revisado));

        public async Task<bool> CanTakeMoreInProcessAsync(int dollId)
        {
            var inProcess = await _db.Letters.CountAsync(l =>
                l.DollId == dollId && (l.State == LetterState.Borrador || l.State == LetterState.Revisado));
            return inProcess < 5;
        }
    }
}
