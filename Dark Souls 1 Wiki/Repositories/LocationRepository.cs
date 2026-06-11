using Dark_Souls_1_Wiki.Data;
using Dark_Souls_1_Wiki.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public class LocationRepository : GenericRepository<Location>, ILocationRepository
    {
        public LocationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Location?> GetLocationWithReviewsAsync(int id)
        {
            return await _context.Locations
                .Include(l => l.Reviews)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Location>> SearchLocationsByNameAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.Locations
                .Where(l => l.Name.Contains(searchTerm) || l.KeyFeatures.Contains(searchTerm))
                .ToListAsync();
        }
    }
}