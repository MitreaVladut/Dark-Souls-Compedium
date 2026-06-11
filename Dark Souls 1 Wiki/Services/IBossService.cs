using Dark_Souls_1_Wiki.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Services
{
    public interface IBossService
    {
        Task<IEnumerable<Boss>> GetAllBossesAsync();
        Task<Boss?> GetBossByIdAsync(int id);
        Task<Boss?> GetBossDetailsWithReviewsAsync(int id);
        Task<IEnumerable<Boss>> SearchBossesAsync(string searchTerm);
        Task CreateBossAsync(Boss boss);
        Task UpdateBossAsync(Boss boss);
        Task DeleteBossAsync(int id);
    }
}