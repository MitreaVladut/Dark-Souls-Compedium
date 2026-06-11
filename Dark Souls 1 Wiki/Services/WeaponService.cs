using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Services
{
    public class WeaponService : IWeaponService
    {
        private readonly IWeaponRepository _weaponRepository;

        public WeaponService(IWeaponRepository weaponRepository)
        {
            _weaponRepository = weaponRepository;
        }

        public async Task<IEnumerable<Weapon>> GetAllWeaponsAsync() => await _weaponRepository.GetAllAsync();
        public async Task<Weapon?> GetWeaponByIdAsync(int id) => await _weaponRepository.GetByIdAsync(id);
        public async Task<Weapon?> GetWeaponDetailsWithReviewsAsync(int id) => await _weaponRepository.GetWeaponWithReviewsAsync(id);
        public async Task<IEnumerable<Weapon>> SearchWeaponsAsync(string searchTerm) => await _weaponRepository.SearchWeaponsByNameAsync(searchTerm);
        public async Task CreateWeaponAsync(Weapon weapon) => await _weaponRepository.AddAsync(weapon);
        public async Task UpdateWeaponAsync(Weapon weapon) => await _weaponRepository.UpdateAsync(weapon);
        public async Task DeleteWeaponAsync(int id) => await _weaponRepository.DeleteAsync(id);
    }
}