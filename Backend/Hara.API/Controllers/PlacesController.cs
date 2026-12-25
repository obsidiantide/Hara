using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Hara.API.DTOs;
using Hara.API.Models;
using Hara.API.Services;

namespace Hara.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacesController : ControllerBase
{
    private readonly IPlaceService _placeService;

    public PlacesController(IPlaceService placeService)
    {
        _placeService = placeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPlaces()
    {
        var places = await _placeService.GetAllPlacesAsync();
        return Ok(places);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPlaceById(int id)
    {
        var place = await _placeService.GetPlaceByIdAsync(id);
        if (place == null)
        {
            return NotFound(new { message = "Place not found" });
        }
        return Ok(place);
    }

    [HttpGet("mood/{mood}")]
    public async Task<IActionResult> GetPlacesByMood(string mood)
    {
        if (int.TryParse(mood, out _) || !Enum.TryParse<MoodType>(mood, ignoreCase: true, out var moodType))
        {
            var allowed = string.Join(", ", Enum.GetNames<MoodType>());
            return BadRequest(new { message = $"Unknown mood '{mood}'. Allowed: {allowed}" });
        }

        var places = await _placeService.GetPlacesByMoodAsync(moodType.ToString());
        return Ok(places);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreatePlace([FromBody] CreatePlaceRequest request)
    {
        var place = await _placeService.CreatePlaceAsync(request);
        return CreatedAtAction(nameof(GetPlaceById), new { id = place.Id }, place);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlace(int id, [FromBody] CreatePlaceRequest request)
    {
        var place = await _placeService.UpdatePlaceAsync(id, request);
        if (place == null)
        {
            return NotFound(new { message = "Place not found" });
        }
        return Ok(place);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlace(int id)
    {
        var result = await _placeService.DeletePlaceAsync(id);
        if (!result)
        {
            return NotFound(new { message = "Place not found" });
        }
        return NoContent();
    }
}
