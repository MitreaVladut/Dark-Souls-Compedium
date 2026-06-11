using Dark_Souls_1_Wiki.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public interface IArmorRepository : IGenericRepository<Armor>
    {
        Task<Armor?> GetArmorWithReviewsAsync(int id);
        Task<IEnumerable<Armor>> SearchArmorsByNameAsync(string searchTerm);
    }
}