using Microsoft.EntityFrameworkCore;
using Hara.API.Data;
using Hara.API.Models;

namespace Hara.API.Repositories;

public class PlaceRepository : IPlaceRepository
{
    private readonly ApplicationDbContext _context;

    public PlaceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Place>> GetAllAsync()
    {
        return await _context.Places.OrderByDescending(p => p.Rating).ToListAsync();
    }

    public async Task<Place?> GetByIdAsync(int id)
    {
        return await _context.Places.FindAsync(id);
    }

    public async Task<IEnumerable<Place>> GetByMoodAsync(string mood)
    {
        return await _context.Places
            .Where(p => p.MoodTags.Contains(mood))
            .OrderByDescending(p => p.Rating)
            .Take(10)
            .ToListAsync();
    }

    public async Task<Place> CreateAsync(Place place)
    {
        _context.Places.Add(place);
        await _context.SaveChangesAsync();
        return place;
    }

    public async Task<Place> UpdateAsync(Place place)
    {
        _context.Places.Update(place);
        await _context.SaveChangesAsync();
        return place;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var place = await _context.Places.FindAsync(id);
        if (place == null) return false;

        _context.Places.Remove(place);
        await _context.SaveChangesAsync();
        return true;
    }
}
