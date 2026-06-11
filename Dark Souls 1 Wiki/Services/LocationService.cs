using Dark_Souls_1_Wiki.Models;
using Dark_Souls_1_Wiki.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dark_Souls_1_Wiki.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<IEnumerable<Location>> GetAllLocationsAsync() => await _locationRepository.GetAllAsync();
        public async Task<Location?> GetLocationByIdAsync(int id) => await _locationRepository.GetByIdAsync(id);
        public async Task<Location?> GetLocationDetailsWithReviewsAsync(int id) => await _locationRepository.GetLocationWithReviewsAsync(id);
        public async Task<IEnumerable<Location>> SearchLocationsAsync(string searchTerm) => await _locationRepository.SearchLocationsByNameAsync(searchTerm);
        public async Task CreateLocationAsync(Location location) => await _locationRepository.AddAsync(location);
        public async Task UpdateLocationAsync(Location location) => await _locationRepository.UpdateAsync(location);
        public async Task DeleteLocationAsync(int id) => await _locationRepository.DeleteAsync(id);
    }
}