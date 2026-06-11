using Dark_Souls_1_Wiki.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public interface IWeaponRepository : IGenericRepository<Weapon>
    {
        Task<Weapon?> GetWeaponWithReviewsAsync(int id);
        Task<IEnumerable<Weapon>> SearchWeaponsByNameAsync(string searchTerm);
    }
}