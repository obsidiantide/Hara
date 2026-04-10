using Microsoft.EntityFrameworkCore;
using Hara.API.Models;

namespace Hara.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Place> Places { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
            entity.Property(e => e.MoodTags).IsRequired();
            entity.Property(e => e.Images).IsRequired();
            entity.Property(e => e.Address).IsRequired().HasMaxLength(300);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Place)
                .WithMany(p => p.Reviews)
                .HasForeignKey(e => e.PlaceId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Rating).IsRequired();
            entity.Property(e => e.Comment).HasMaxLength(500);
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        
        modelBuilder.Entity<Place>().HasData(
            new Place
            {
                Id = 1,
                Name = "Fountains Square",
                Description = "The heart of Baku, perfect for a romantic evening walk with beautiful fountains and vibrant atmosphere.",
                Category = "Park",
                MoodTags = "Romantic,Social,Chill",
                Latitude = 40.3777,
                Longitude = 49.8362,
                Rating = 4.7,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Nizami Street, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 2,
                Name = "Flame Towers",
                Description = "Iconic skyscrapers offering breathtaking views of Baku. Great for productive meetings or romantic dinners.",
                Category = "Landmark",
                MoodTags = "Romantic,Productive,Social",
                Latitude = 40.3586,
                Longitude = 49.8355,
                Rating = 4.8,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "1 Mehdi Huseyn Street, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 3,
                Name = "Baku Boulevard",
                Description = "A seaside promenade perfect for chilling, jogging, or socializing with friends. Beautiful Caspian Sea views.",
                Category = "Park",
                MoodTags = "Chill,Social,Fun",
                Latitude = 40.3656,
                Longitude = 49.8350,
                Rating = 4.9,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Neftchilar Avenue, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 4,
                Name = "Port Baku Mall",
                Description = "Modern shopping mall with restaurants, cafes, and entertainment. Perfect for fun shopping and dining.",
                Category = "Mall",
                MoodTags = "Fun,Social,Chill",
                Latitude = 40.3625,
                Longitude = 49.8372,
                Rating = 4.6,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "153 Neftchilar Avenue, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 5,
                Name = "Old City (Icherisheher)",
                Description = "Historic walled city with ancient architecture, museums, and cozy cafes. Great for romantic walks.",
                Category = "Historic Site",
                MoodTags = "Romantic,Chill,Productive",
                Latitude = 40.3663,
                Longitude = 49.8371,
                Rating = 4.9,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Old City, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 6,
                Name = "Cafe City",
                Description = "Popular cafe chain with great coffee and work-friendly atmosphere. Perfect for productive sessions.",
                Category = "Cafe",
                MoodTags = "Productive,Chill,Social",
                Latitude = 40.3775,
                Longitude = 49.8460,
                Rating = 4.5,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "28 May Street, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 7,
                Name = "Firuze Restaurant",
                Description = "Upscale Azerbaijani restaurant with traditional cuisine and elegant ambiance. Perfect for romantic dinners.",
                Category = "Restaurant",
                MoodTags = "Romantic,Social",
                Latitude = 40.3689,
                Longitude = 49.8383,
                Rating = 4.7,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Old City, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 8,
                Name = "Park Bulvar Mall",
                Description = "Seaside shopping center with restaurants, cinema, and entertainment. Great for fun outings.",
                Category = "Mall",
                MoodTags = "Fun,Social,Chill",
                Latitude = 40.3642,
                Longitude = 49.8358,
                Rating = 4.6,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Baku Boulevard, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 9,
                Name = "Heydar Aliyev Center",
                Description = "Stunning modern architecture and cultural center. Great for productive visits and cultural exploration.",
                Category = "Museum",
                MoodTags = "Productive,Chill,Social",
                Latitude = 40.3953,
                Longitude = 49.8678,
                Rating = 4.8,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "1 Heydar Aliyev Avenue, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 10,
                Name = "Yanar Dag (Burning Mountain)",
                Description = "Natural gas fire blazing on a hillside. Unique experience for adventurous and fun-seeking visitors.",
                Category = "Natural Wonder",
                MoodTags = "Fun,Chill",
                Latitude = 40.5019,
                Longitude = 49.8914,
                Rating = 4.4,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Mehemmedi Village, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 11,
                Name = "Nizami Street",
                Description = "Main shopping street with boutiques, cafes, and restaurants. Perfect for social outings and shopping.",
                Category = "Shopping Street",
                MoodTags = "Social,Fun,Chill",
                Latitude = 40.3775,
                Longitude = 49.8420,
                Rating = 4.7,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Nizami Street, Baku, Azerbaijan",
                CreatedAt = seedDate
            },
            new Place
            {
                Id = 12,
                Name = "Sahil Bar & Restaurant",
                Description = "Beachfront restaurant with live music and great food. Perfect for fun evenings with friends.",
                Category = "Restaurant",
                MoodTags = "Fun,Social,Romantic",
                Latitude = 40.3650,
                Longitude = 49.8345,
                Rating = 4.5,
                Images = "https://images.unsplash.com/photo-1589308078059-be1415eab4c3",
                Address = "Baku Boulevard, Baku, Azerbaijan",
                CreatedAt = seedDate
            }
        );
    }
}
