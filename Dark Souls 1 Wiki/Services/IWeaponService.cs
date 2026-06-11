using Dark_Souls_1_Wiki.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Services
{
    public interface IWeaponService
    {
        Task<IEnumerable<Weapon>> GetAllWeaponsAsync();
        Task<Weapon?> GetWeaponByIdAsync(int id);
        Task<Weapon?> GetWeaponDetailsWithReviewsAsync(int id);
        Task<IEnumerable<Weapon>> SearchWeaponsAsync(string searchTerm);
        Task CreateWeaponAsync(Weapon weapon);
        Task UpdateWeaponAsync(Weapon weapon);
        Task DeleteWeaponAsync(int id);
    }
}