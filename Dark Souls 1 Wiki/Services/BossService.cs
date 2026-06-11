using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Services
{
    public class BossService : IBossService
    {
        private readonly IBossRepository _bossRepository;

        public BossService(IBossRepository bossRepository)
        {
            _bossRepository = bossRepository;
        }

        public async Task<IEnumerable<Boss>> GetAllBossesAsync() => await _bossRepository.GetAllAsync();

        public async Task<Boss?> GetBossByIdAsync(int id) => await _bossRepository.GetByIdAsync(id);

        public async Task<Boss?> GetBossDetailsWithReviewsAsync(int id) => await _bossRepository.GetBossWithReviewsAsync(id);

        public async Task<IEnumerable<Boss>> SearchBossesAsync(string searchTerm) => await _bossRepository.SearchBossesByNameAsync(searchTerm);

        public async Task CreateBossAsync(Boss boss) => await _bossRepository.AddAsync(boss);

        public async Task UpdateBossAsync(Boss boss) => await _bossRepository.UpdateAsync(boss);

        public async Task DeleteBossAsync(int id) => await _bossRepository.DeleteAsync(id);
    }
}