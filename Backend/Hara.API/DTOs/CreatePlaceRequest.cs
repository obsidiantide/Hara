using System.ComponentModel.DataAnnotations;
using Hara.API.Validation;

namespace Hara.API.DTOs;

public class CreatePlaceRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [MoodTags]
    public List<string> MoodTags { get; set; } = new();

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }

    [Range(0, 5)]
    public double Rating { get; set; }

    public List<string> Images { get; set; } = new();

    [Required]
    [StringLength(300)]
    public string Address { get; set; } = string.Empty;
}
