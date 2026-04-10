# Hara? - Mood-Based Location Recommendation Platform

<div align="center">

**Discover amazing places in Baku based on your mood!**

[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-blue)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18.2-61dafb)](https://reactjs.org/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14+-336791)](https://www.postgresql.org/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind%20CSS-3.3-38bdf8)](https://tailwindcss.com/)

</div>

---

## 📖 Overview

**Hara?** is a location-based recommendation platform that helps users discover places and events in Baku and across Azerbaijan based on their current mood. Instead of manually searching, users simply select their mood (Chill, Romantic, Fun, Productive, or Social), and the system suggests relevant places like restaurants, cafes, parks, and events.

## ✨ Features

### Core Features
- 🎭 **Mood-Based Discovery** - Select your mood and get personalized recommendations
- 🔐 **Authentication System** - Secure JWT-based user registration and login
- 📍 **Location Details** - Comprehensive information about each place including ratings, address, and coordinates
- 🗺️ **Google Maps Integration** - Direct links to view locations on Google Maps
- ⭐ **Rating System** - View ratings and reviews for each location
- 📱 **Responsive Design** - Beautiful, mobile-friendly interface

### Moods Available
- **Chill** 😌 - Relax and unwind at peaceful spots
- **Romantic** 💕 - Perfect places for a romantic date
- **Fun** 🎉 - Exciting places for entertainment
- **Productive** 💼 - Great spots to get work done
- **Social** 👥 - Meet friends and socialize

## 🏗️ Architecture

### Backend (ASP.NET Core Web API)
```
Backend/Hara.API/
├── Controllers/       # API endpoints
│   ├── AuthController.cs
│   └── PlacesController.cs
├── Services/          # Business logic layer
│   ├── AuthService.cs
│   └── PlaceService.cs
├── Repositories/      # Data access layer
│   ├── UserRepository.cs
│   └── PlaceRepository.cs
├── Models/            # Database entities
│   ├── User.cs
│   ├── Place.cs
│   ├── Review.cs
│   └── MoodType.cs
├── DTOs/              # Data transfer objects
├── Data/              # DbContext and configurations
│   └── ApplicationDbContext.cs
└── Program.cs         # Application entry point
```

### Frontend (React + Vite)
```
Frontend/src/
├── components/        # Reusable UI components
│   ├── Navbar.jsx
│   ├── MoodCard.jsx
│   ├── PlaceCard.jsx
│   └── PrivateRoute.jsx
├── pages/             # Page components
│   ├── HomePage.jsx
│   ├── LoginPage.jsx
│   ├── RegisterPage.jsx
│   ├── ResultsPage.jsx
│   └── PlaceDetailsPage.jsx
├── context/           # React context
│   └── AuthContext.jsx
├── services/          # API services
│   └── api.js
├── App.jsx            # Main app component
└── main.jsx           # Entry point
```

## 🛠️ Tech Stack

### Backend
- **Framework**: ASP.NET Core 8.0 Web API
- **Database**: PostgreSQL 14+
- **ORM**: Entity Framework Core 8.0
- **Authentication**: JWT (JSON Web Tokens)
- **Password Hashing**: BCrypt.Net
- **API Documentation**: Swagger/OpenAPI

### Frontend
- **Framework**: React 18.2
- **Build Tool**: Vite 5.0
- **Styling**: Tailwind CSS 3.3
- **Routing**: React Router DOM 6.20
- **HTTP Client**: Axios 1.6
- **Icons**: Lucide React

## 🚀 Getting Started

### Prerequisites

Before you begin, ensure you have the following installed:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [PostgreSQL 14+](https://www.postgresql.org/download/)
- [Git](https://git-scm.com/)

### Installation

#### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/Hara.git
cd Hara
```

#### 2. Backend Setup

**Step 1: Install PostgreSQL and create database**
```sql
CREATE DATABASE HaraDB;
```

**Step 2: Update connection string**

Edit `Backend/Hara.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=HaraDB;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

**Step 3: Install EF Core tools (if not already installed)**
```bash
dotnet tool install --global dotnet-ef
```

**Step 4: Run migrations**
```bash
cd Backend/Hara.API
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**Step 5: Run the API**
```bash
dotnet restore
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000/swagger`

#### 3. Frontend Setup

**Step 1: Install dependencies**
```bash
cd Frontend
npm install
```

**Step 2: Run the development server**
```bash
npm run dev
```

The frontend will be available at: `http://localhost:5173`

## 📡 API Endpoints

### Authentication
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register new user | No |
| POST | `/api/auth/login` | Login user | No |

### Places
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/places` | Get all places | No |
| GET | `/api/places/{id}` | Get place by ID | No |
| GET | `/api/places/mood/{mood}` | Get places by mood | No |
| POST | `/api/places` | Create new place | Yes |
| PUT | `/api/places/{id}` | Update place | Yes |
| DELETE | `/api/places/{id}` | Delete place | Yes |

### Example Requests

**Register User**
```bash
POST /api/auth/register
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "password123"
}
```

**Get Places by Mood**
```bash
GET /api/places/mood/Romantic
```

## 🗄️ Database Schema

### Users Table
- `Id` (int, PK)
- `Name` (string)
- `Email` (string, unique)
- `PasswordHash` (string)
- `CreatedAt` (datetime)
- `Preferences` (string, nullable)

### Places Table
- `Id` (int, PK)
- `Name` (string)
- `Description` (string)
- `Category` (string)
- `MoodTags` (string, comma-separated)
- `Latitude` (double)
- `Longitude` (double)
- `Rating` (double)
- `Images` (string, comma-separated URLs)
- `Address` (string)
- `CreatedAt` (datetime)

### Reviews Table
- `Id` (int, PK)
- `UserId` (int, FK)
- `PlaceId` (int, FK)
- `Rating` (int)
- `Comment` (string)
- `CreatedAt` (datetime)

## 🎨 UI Screenshots

The application features:
- **Modern gradient design** with smooth transitions
- **Card-based layout** for easy browsing
- **Responsive navigation** that works on all devices
- **Interactive mood selection** with emoji icons
- **Detailed place cards** with ratings and tags

## 🔒 Security Features

- **JWT Authentication** - Secure token-based authentication
- **Password Hashing** - BCrypt for secure password storage
- **CORS Configuration** - Controlled cross-origin requests
- **Input Validation** - Server-side validation for all inputs
- **Secure Headers** - Protection against common vulnerabilities

## 🧪 Testing

### Backend Testing
```bash
cd Backend/Hara.API
dotnet test
```

### Frontend Testing
```bash
cd Frontend
npm run test
```

## 📦 Building for Production

### Backend
```bash
cd Backend/Hara.API
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd Frontend
npm run build
```

The production build will be in the `Frontend/dist` directory.

## 🌍 Deployment

### Backend Deployment Options
- **Azure App Service**
- **AWS Elastic Beanstalk**
- **Docker Container**
- **Heroku**

### Frontend Deployment Options
- **Vercel** (Recommended)
- **Netlify**
- **AWS S3 + CloudFront**
- **Azure Static Web Apps**

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👥 Authors

- **Your Name** - Initial work

## 🙏 Acknowledgments

- Inspired by the vibrant city of Baku, Azerbaijan
- Built with modern web technologies
- Designed for the local community

## 📞 Support

For support, email support@hara.az or open an issue in the repository.

---

<div align="center">

**Made with ❤️ in Azerbaijan**

[Report Bug](https://github.com/yourusername/Hara/issues) · [Request Feature](https://github.com/yourusername/Hara/issues)

</div>
