namespace Hara.API.Models;

public class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PlaceId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User User { get; set; } = null!;
    public Place Place { get; set; } = null!;
}
