using CHPostal.Models;

namespace CHPostal.Services
{
    public interface IDollAssignmentService
    {
        Task<Doll?> SuggestAsync();
        Task<bool> CanTakeMoreInProcessAsync(int dollId);
    }
}