# Hara Backend API

ASP.NET Core Web API for the Hara location-based recommendation platform.

## Prerequisites

- .NET 8.0 SDK
- PostgreSQL 14+
- Visual Studio 2022 or VS Code

## Database Setup

1. Install PostgreSQL and create a database:
```sql
CREATE DATABASE HaraDB;
```

2. Update connection string in `appsettings.json` if needed:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=HaraDB;Username=postgres;Password=YOUR_PASSWORD"
}
```

3. Run migrations:
```bash
cd Backend/Hara.API
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Running the API

```bash
cd Backend/Hara.API
dotnet restore
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger: http://localhost:5000/swagger

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user

### Places
- `GET /api/places` - Get all places
- `GET /api/places/{id}` - Get place by ID
- `GET /api/places/mood/{mood}` - Get places by mood (Chill, Romantic, Fun, Productive, Social)
- `POST /api/places` - Create place (requires auth)
- `PUT /api/places/{id}` - Update place (requires auth)
- `DELETE /api/places/{id}` - Delete place (requires auth)

## Project Structure

```
Hara.API/
├── Controllers/       # API endpoints
├── Services/          # Business logic
├── Repositories/      # Data access layer
├── Models/            # Database entities
├── DTOs/              # Data transfer objects
├── Data/              # DbContext and migrations
└── Program.cs         # Application entry point
```

## Technologies

- ASP.NET Core 8.0
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- BCrypt for password hashing
- Swagger/OpenAPI
