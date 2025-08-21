using CHPostal.Data;
using CHPostal.Models;
using Microsoft.EntityFrameworkCore;

namespace CHPostal.Services
{
    public class LetterService : ILetterService
    {
        private readonly AppDbContext _db;
        private readonly IDollAssignmentService _assigner;
        public LetterService(AppDbContext db, IDollAssignmentService assigner)
        { _db = db; _assigner = assigner; }

        public async Task<Letter> CreateAsync(Letter letter, bool autoAssignDoll = true)
        {
            if (letter.DollId.HasValue)
            {
                var can = await _assigner.CanTakeMoreInProcessAsync(letter.DollId.Value);
                if (!can)
                    throw new InvalidOperationException("La doll seleccionada ya tiene 5 cartas en proceso.");
            }

            if (autoAssignDoll && !letter.DollId.HasValue)
            {
                var doll = await _assigner.SuggestAsync();
                if (doll != null) letter.DollId = doll.Id;
            }

            _db.Letters.Add(letter);
            await _db.SaveChangesAsync();
            return letter;
        }

        public async Task<bool> TryAdvanceStateAsync(int id)
        {
            var l = await _db.Letters.FindAsync(id);
            if (l == null) return false;

            if (l.State == LetterState.Borrador)
            {
                l.State = LetterState.Revisado;
            }
            else if (l.State == LetterState.Revisado)
            {
                l.State = LetterState.Enviado;

                if (l.DollId.HasValue)
                {
                    var doll = await _db.Dolls.FindAsync(l.DollId.Value);
                    if (doll != null) doll.LettersWritten += 1;
                }
            }
            else
            {
                return false; 
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TryDeleteAsync(int id)
        {
            var l = await _db.Letters.FindAsync(id);
            if (l == null || l.State != LetterState.Borrador) return false;
            _db.Letters.Remove(l);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
