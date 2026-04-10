using Hara.API.DTOs;
using Hara.API.Models;
using Hara.API.Repositories;

namespace Hara.API.Services;

public class PlaceService : IPlaceService
{
    private readonly IPlaceRepository _placeRepository;

    public PlaceService(IPlaceRepository placeRepository)
    {
        _placeRepository = placeRepository;
    }

    public async Task<IEnumerable<PlaceDto>> GetAllPlacesAsync()
    {
        var places = await _placeRepository.GetAllAsync();
        return places.Select(MapToDto);
    }

    public async Task<PlaceDto?> GetPlaceByIdAsync(int id)
    {
        var place = await _placeRepository.GetByIdAsync(id);
        return place != null ? MapToDto(place) : null;
    }

    public async Task<IEnumerable<PlaceDto>> GetPlacesByMoodAsync(string mood)
    {
        var places = await _placeRepository.GetByMoodAsync(mood);
        return places.Select(MapToDto);
    }

    public async Task<PlaceDto> CreatePlaceAsync(CreatePlaceRequest request)
    {
        var place = new Place
        {
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            MoodTags = string.Join(",", request.MoodTags),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Rating = request.Rating,
            Images = string.Join(",", request.Images),
            Address = request.Address
        };

        var createdPlace = await _placeRepository.CreateAsync(place);
        return MapToDto(createdPlace);
    }

    public async Task<PlaceDto> UpdatePlaceAsync(int id, CreatePlaceRequest request)
    {
        var place = await _placeRepository.GetByIdAsync(id);
        if (place == null)
        {
            throw new Exception("Place not found");
        }

        place.Name = request.Name;
        place.Description = request.Description;
        place.Category = request.Category;
        place.MoodTags = string.Join(",", request.MoodTags);
        place.Latitude = request.Latitude;
        place.Longitude = request.Longitude;
        place.Rating = request.Rating;
        place.Images = string.Join(",", request.Images);
        place.Address = request.Address;

        var updatedPlace = await _placeRepository.UpdateAsync(place);
        return MapToDto(updatedPlace);
    }

    public async Task<bool> DeletePlaceAsync(int id)
    {
        return await _placeRepository.DeleteAsync(id);
    }

    private PlaceDto MapToDto(Place place)
    {
        return new PlaceDto
        {
            Id = place.Id,
            Name = place.Name,
            Description = place.Description,
            Category = place.Category,
            MoodTags = place.MoodTags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
            Latitude = place.Latitude,
            Longitude = place.Longitude,
            Rating = place.Rating,
            Images = place.Images.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
            Address = place.Address
        };
    }
}
