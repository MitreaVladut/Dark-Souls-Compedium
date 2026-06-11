using Dark_Souls_1_Wiki.Data;
using Dark_Souls_1_Wiki.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public class WeaponRepository : GenericRepository<Weapon>, IWeaponRepository
    {
        public WeaponRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Weapon?> GetWeaponWithReviewsAsync(int id)
        {
            return await _context.Weapons
                .Include(w => w.Reviews)
                .Include(w => w.Category) 
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<IEnumerable<Weapon>> SearchWeaponsByNameAsync(string searchTerm)
        {
            var query = _context.Weapons.Include(w => w.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(w => w.Name.Contains(searchTerm) || w.Type.Contains(searchTerm));
            }

            return await query.ToListAsync();
        }
    }
}