using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Services
{
    public class ArmorService : IArmorService
    {
        private readonly IArmorRepository _armorRepository;

        public ArmorService(IArmorRepository armorRepository)
        {
            _armorRepository = armorRepository;
        }

        public async Task<IEnumerable<Armor>> GetAllArmorsAsync() => await _armorRepository.GetAllAsync();
        public async Task<Armor?> GetArmorByIdAsync(int id) => await _armorRepository.GetByIdAsync(id);
        public async Task<Armor?> GetArmorDetailsWithReviewsAsync(int id) => await _armorRepository.GetArmorWithReviewsAsync(id);
        public async Task<IEnumerable<Armor>> SearchArmorsAsync(string searchTerm) => await _armorRepository.SearchArmorsByNameAsync(searchTerm);
        public async Task CreateArmorAsync(Armor armor) => await _armorRepository.AddAsync(armor);
        public async Task UpdateArmorAsync(Armor armor) => await _armorRepository.UpdateAsync(armor);
        public async Task DeleteArmorAsync(int id) => await _armorRepository.DeleteAsync(id);
    }
}