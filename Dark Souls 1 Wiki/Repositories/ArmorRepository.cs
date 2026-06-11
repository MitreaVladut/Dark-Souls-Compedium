using Dark_Souls_1_Wiki.Data;
using Dark_Souls_1_Wiki.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public class ArmorRepository : GenericRepository<Armor>, IArmorRepository
    {
        public ArmorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Armor?> GetArmorWithReviewsAsync(int id)
        {
            return await _context.Armors
                .Include(a => a.Reviews)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Armor>> SearchArmorsByNameAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.Armors
                .Where(a => a.Name.Contains(searchTerm) || a.Type.Contains(searchTerm))
                .ToListAsync();
        }
    }
}