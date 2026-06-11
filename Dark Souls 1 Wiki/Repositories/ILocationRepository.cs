using Dark_Souls_1_Wiki.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Repositories
{
    public interface ILocationRepository : IGenericRepository<Location>
    {
        Task<Location?> GetLocationWithReviewsAsync(int id);
        Task<IEnumerable<Location>> SearchLocationsByNameAsync(string searchTerm);
    }
}