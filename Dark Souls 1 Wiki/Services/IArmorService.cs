using Dark_Souls_1_Wiki.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Services
{
    public interface IArmorService
    {
        Task<IEnumerable<Armor>> GetAllArmorsAsync();
        Task<Armor?> GetArmorByIdAsync(int id);
        Task<Armor?> GetArmorDetailsWithReviewsAsync(int id);
        Task<IEnumerable<Armor>> SearchArmorsAsync(string searchTerm);
        Task CreateArmorAsync(Armor armor);
        Task UpdateArmorAsync(Armor armor);
        Task DeleteArmorAsync(int id);
    }
}