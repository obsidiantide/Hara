using Hara.API.Models;

namespace Hara.API.Repositories;

public interface IPlaceRepository
{
    Task<IEnumerable<Place>> GetAllAsync();
    Task<Place?> GetByIdAsync(int id);
    Task<IEnumerable<Place>> GetByMoodAsync(string mood);
    Task<Place> CreateAsync(Place place);
    Task<Place> UpdateAsync(Place place);
    Task<bool> DeleteAsync(int id);
}
