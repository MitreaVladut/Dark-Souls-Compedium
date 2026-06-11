using Dark_Souls_1_Wiki.Data;
using Dark_Souls_1_Wiki.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public class BossRepository : GenericRepository<Boss>, IBossRepository
    {
        public BossRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Boss?> GetBossWithReviewsAsync(int id)
        {
            return await _context.Bosses
                .Include(b => b.Reviews)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Boss>> SearchBossesByNameAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.Bosses
                .Where(b => b.Name.Contains(searchTerm))
                .ToListAsync();
        }
    }
}