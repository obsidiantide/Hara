namespace Hara.API.DTOs;

public class PlaceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<string> MoodTags { get; set; } = new();
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Rating { get; set; }
    public List<string> Images { get; set; } = new();
    public string Address { get; set; } = string.Empty;
}
