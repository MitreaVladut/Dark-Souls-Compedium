using Dark_Souls_1_Wiki.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public interface IBossRepository : IGenericRepository<Boss>
    {

        Task<Boss?> GetBossWithReviewsAsync(int id);

        Task<IEnumerable<Boss>> SearchBossesByNameAsync(string searchTerm);
    }
}