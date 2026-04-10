using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hara.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Places",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    MoodTags = table.Column<string>(type: "text", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Rating = table.Column<double>(type: "double precision", nullable: false),
                    Images = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Places", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Preferences = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    PlaceId = table.Column<int>(type: "integer", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Places_PlaceId",
                        column: x => x.PlaceId,
                        principalTable: "Places",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "Id", "Address", "Category", "CreatedAt", "Description", "Images", "Latitude", "Longitude", "MoodTags", "Name", "Rating" },
                values: new object[,]
                {
                    { 1, "Nizami Street, Baku, Azerbaijan", "Park", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "The heart of Baku, perfect for a romantic evening walk with beautiful fountains and vibrant atmosphere.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.377699999999997, 49.836199999999998, "Romantic,Social,Chill", "Fountains Square", 4.7000000000000002 },
                    { 2, "1 Mehdi Huseyn Street, Baku, Azerbaijan", "Landmark", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Iconic skyscrapers offering breathtaking views of Baku. Great for productive meetings or romantic dinners.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.358600000000003, 49.835500000000003, "Romantic,Productive,Social", "Flame Towers", 4.7999999999999998 },
                    { 3, "Neftchilar Avenue, Baku, Azerbaijan", "Park", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A seaside promenade perfect for chilling, jogging, or socializing with friends. Beautiful Caspian Sea views.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.365600000000001, 49.835000000000001, "Chill,Social,Fun", "Baku Boulevard", 4.9000000000000004 },
                    { 4, "153 Neftchilar Avenue, Baku, Azerbaijan", "Mall", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Modern shopping mall with restaurants, cafes, and entertainment. Perfect for fun shopping and dining.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.362499999999997, 49.837200000000003, "Fun,Social,Chill", "Port Baku Mall", 4.5999999999999996 },
                    { 5, "Old City, Baku, Azerbaijan", "Historic Site", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Historic walled city with ancient architecture, museums, and cozy cafes. Great for romantic walks.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.366300000000003, 49.8371, "Romantic,Chill,Productive", "Old City (Icherisheher)", 4.9000000000000004 },
                    { 6, "28 May Street, Baku, Azerbaijan", "Cafe", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Popular cafe chain with great coffee and work-friendly atmosphere. Perfect for productive sessions.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.377499999999998, 49.845999999999997, "Productive,Chill,Social", "Cafe City", 4.5 },
                    { 7, "Old City, Baku, Azerbaijan", "Restaurant", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Upscale Azerbaijani restaurant with traditional cuisine and elegant ambiance. Perfect for romantic dinners.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.368899999999996, 49.838299999999997, "Romantic,Social", "Firuze Restaurant", 4.7000000000000002 },
                    { 8, "Baku Boulevard, Baku, Azerbaijan", "Mall", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Seaside shopping center with restaurants, cinema, and entertainment. Great for fun outings.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.364199999999997, 49.835799999999999, "Fun,Social,Chill", "Park Bulvar Mall", 4.5999999999999996 },
                    { 9, "1 Heydar Aliyev Avenue, Baku, Azerbaijan", "Museum", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Stunning modern architecture and cultural center. Great for productive visits and cultural exploration.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.395299999999999, 49.867800000000003, "Productive,Chill,Social", "Heydar Aliyev Center", 4.7999999999999998 },
                    { 10, "Mehemmedi Village, Baku, Azerbaijan", "Natural Wonder", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Natural gas fire blazing on a hillside. Unique experience for adventurous and fun-seeking visitors.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.501899999999999, 49.891399999999997, "Fun,Chill", "Yanar Dag (Burning Mountain)", 4.4000000000000004 },
                    { 11, "Nizami Street, Baku, Azerbaijan", "Shopping Street", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Main shopping street with boutiques, cafes, and restaurants. Perfect for social outings and shopping.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.377499999999998, 49.841999999999999, "Social,Fun,Chill", "Nizami Street", 4.7000000000000002 },
                    { 12, "Baku Boulevard, Baku, Azerbaijan", "Restaurant", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Beachfront restaurant with live music and great food. Perfect for fun evenings with friends.", "https://images.unsplash.com/photo-1589308078059-be1415eab4c3", 40.365000000000002, 49.834499999999998, "Fun,Social,Romantic", "Sahil Bar & Restaurant", 4.5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_PlaceId",
                table: "Reviews",
                column: "PlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Places");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
