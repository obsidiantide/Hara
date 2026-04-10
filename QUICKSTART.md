# 🚀 Quick Start Guide - Hara

Get Hara up and running in 5 minutes!

## Prerequisites Checklist

- [ ] .NET 8.0 SDK installed
- [ ] Node.js 18+ installed
- [ ] PostgreSQL 14+ installed and running
- [ ] Git installed

## Step-by-Step Setup

### 1️⃣ Database Setup (2 minutes)

Open PostgreSQL and create the database:

```sql
CREATE DATABASE HaraDB;
```

### 2️⃣ Backend Setup (2 minutes)

```bash
# Navigate to backend directory
cd Backend/Hara.API

# Update appsettings.json with your PostgreSQL password
# Edit the file and change "Password=postgres" to your actual password

# Install EF Core tools (if not installed)
dotnet tool install --global dotnet-ef

# Create and apply migrations
dotnet ef migrations add InitialCreate
dotnet ef database update

# Restore packages and run
dotnet restore
dotnet run
```

✅ Backend should now be running at `http://localhost:5000`

### 3️⃣ Frontend Setup (1 minute)

Open a new terminal:

```bash
# Navigate to frontend directory
cd Frontend

# Install dependencies
npm install

# Start development server
npm run dev
```

✅ Frontend should now be running at `http://localhost:5173`

## 🎉 You're Done!

Open your browser and navigate to `http://localhost:5173`

### Test the Application

1. **Register a new account**
   - Click "Sign Up" in the navbar
   - Fill in your details
   - Submit the form

2. **Select a mood**
   - Click on any mood card (e.g., "Romantic")
   - View recommended places in Baku

3. **View place details**
   - Click on any place card
   - See full details and Google Maps link

## 🔍 Verify Everything is Working

### Backend Health Check
Visit `http://localhost:5000/swagger` - You should see the Swagger UI with all API endpoints.

### Frontend Health Check
Visit `http://localhost:5173` - You should see the Hara homepage with 5 mood cards.

### Database Health Check
```sql
-- Check if tables were created
SELECT table_name 
FROM information_schema.tables 
WHERE table_schema = 'public';

-- Check if seed data was loaded
SELECT COUNT(*) FROM "Places";
-- Should return 12 (pre-seeded places in Baku)
```

## 🐛 Troubleshooting

### Backend won't start
- **Error**: "Cannot connect to database"
  - Solution: Check PostgreSQL is running and credentials in `appsettings.json` are correct

- **Error**: "Port 5000 already in use"
  - Solution: Change port in `Properties/launchSettings.json` or kill the process using port 5000

### Frontend won't start
- **Error**: "Port 5173 already in use"
  - Solution: Kill the process or change port in `vite.config.js`

- **Error**: "Cannot connect to API"
  - Solution: Ensure backend is running on port 5000

### Database migration issues
- **Error**: "dotnet-ef command not found"
  - Solution: Run `dotnet tool install --global dotnet-ef`

- **Error**: "Migration already exists"
  - Solution: Delete the `Migrations` folder and run migrations again

## 📝 Default Credentials

The application comes with 12 pre-seeded places in Baku. No default user accounts - you need to register.

## 🎯 Next Steps

- Explore all 5 moods
- Check out different places
- Try the Google Maps integration
- Add your own places (requires authentication)

## 💡 Pro Tips

1. **Use Swagger UI** (`http://localhost:5000/swagger`) to test API endpoints directly
2. **Check browser console** for any frontend errors
3. **Use PostgreSQL GUI tools** like pgAdmin to view database contents
4. **Enable hot reload** - Both frontend and backend support hot reload during development

## 📞 Need Help?

- Check the main [README.md](README.md) for detailed documentation
- Review [Backend README](Backend/README.md) for API details
- Review [Frontend README](Frontend/README.md) for UI details
- Open an issue on GitHub

---

**Happy coding! 🎉**
