using Hara.API.DTOs;

namespace Hara.API.Services;

public interface IPlaceService
{
    Task<IEnumerable<PlaceDto>> GetAllPlacesAsync();
    Task<PlaceDto?> GetPlaceByIdAsync(int id);
    Task<IEnumerable<PlaceDto>> GetPlacesByMoodAsync(string mood);
    Task<PlaceDto> CreatePlaceAsync(CreatePlaceRequest request);
    Task<PlaceDto?> UpdatePlaceAsync(int id, CreatePlaceRequest request);
    Task<bool> DeletePlaceAsync(int id);
}
