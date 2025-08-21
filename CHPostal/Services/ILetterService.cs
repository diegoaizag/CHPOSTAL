using CHPostal.Models;

namespace CHPostal.Services
{
    public interface ILetterService
    {
        Task<Letter> CreateAsync(Letter letter, bool autoAssignDoll = true);
        Task<bool> TryAdvanceStateAsync(int letterId);
        Task<bool> TryDeleteAsync(int letterId);
    }
}