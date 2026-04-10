# Hara Frontend

React frontend application for the Hara mood-based location recommendation platform.

## 🚀 Quick Start

### Prerequisites
- Node.js 18+ and npm

### Installation

```bash
# Install dependencies
npm install

# Run development server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview
```

## 🛠️ Technologies

- **React 18.2** - UI library
- **Vite 5.0** - Build tool and dev server
- **React Router DOM 6.20** - Client-side routing
- **Tailwind CSS 3.3** - Utility-first CSS framework
- **Axios 1.6** - HTTP client
- **Lucide React** - Icon library

## 📁 Project Structure

```
src/
├── components/          # Reusable components
│   ├── Navbar.jsx      # Navigation bar
│   ├── MoodCard.jsx    # Mood selection card
│   ├── PlaceCard.jsx   # Place display card
│   └── PrivateRoute.jsx # Protected route wrapper
├── pages/              # Page components
│   ├── HomePage.jsx    # Landing page with mood selection
│   ├── LoginPage.jsx   # User login
│   ├── RegisterPage.jsx # User registration
│   ├── ResultsPage.jsx # Mood-based results
│   └── PlaceDetailsPage.jsx # Individual place details
├── context/            # React context
│   └── AuthContext.jsx # Authentication state management
├── services/           # API services
│   └── api.js         # API client and endpoints
├── App.jsx            # Main app component
├── main.jsx           # Application entry point
└── index.css          # Global styles and Tailwind directives
```

## 🎨 Styling

This project uses Tailwind CSS with custom configurations:

- **Custom color palette** - Primary blue and purple gradients
- **Responsive design** - Mobile-first approach
- **Custom components** - Reusable button and input styles
- **Smooth animations** - Transitions and hover effects

### Custom Tailwind Classes

```css
.btn-primary       /* Primary button style */
.btn-secondary     /* Secondary button style */
.input-field       /* Form input style */
.card              /* Card container style */
```

## 🔌 API Integration

The frontend connects to the backend API at `http://localhost:5000/api`.

### API Service Structure

```javascript
// Authentication
authAPI.login(email, password)
authAPI.register(name, email, password)

// Places
placesAPI.getAll()
placesAPI.getById(id)
placesAPI.getByMood(mood)
placesAPI.create(placeData)
placesAPI.update(id, placeData)
placesAPI.delete(id)
```

## 🔐 Authentication

The app uses JWT-based authentication with the following flow:

1. User logs in or registers
2. Token is stored in localStorage
3. Token is automatically attached to API requests
4. Protected routes check for valid token

## 📱 Pages

### Home Page
- Displays 5 mood cards (Chill, Romantic, Fun, Productive, Social)
- Each card navigates to mood-specific results
- Includes app description

### Results Page
- Shows places filtered by selected mood
- Displays top 10 results sorted by rating
- Each place card shows name, description, rating, and tags

### Place Details Page
- Full place information
- Google Maps integration
- Mood tags and category
- Rating display

### Login/Register Pages
- Form validation
- Error handling
- Automatic redirect after successful authentication

## 🎯 Features

- **Responsive Design** - Works on mobile, tablet, and desktop
- **Loading States** - Spinner animations during API calls
- **Error Handling** - User-friendly error messages
- **Protected Routes** - Authentication-required pages
- **Persistent Auth** - Login state persists across sessions
- **Smooth Transitions** - Animated page transitions and hover effects

## 🔧 Configuration

### Vite Config
- React plugin enabled
- Proxy configured for API requests
- Port set to 5173

### Tailwind Config
- Custom primary color palette
- Content paths configured
- PostCSS integration

## 📦 Build

```bash
# Production build
npm run build

# Output directory: dist/
```

The build is optimized with:
- Code splitting
- Minification
- Tree shaking
- Asset optimization

## 🌐 Environment Variables

Create a `.env` file in the Frontend directory:

```env
VITE_API_URL=http://localhost:5000/api
```

## 🐛 Common Issues

### Tailwind CSS not working
- Ensure PostCSS and Tailwind are properly installed
- Check `tailwind.config.js` content paths
- Verify `@tailwind` directives in `index.css`

### API connection issues
- Verify backend is running on port 5000
- Check CORS settings in backend
- Confirm proxy configuration in `vite.config.js`

## 📄 License

MIT License - see LICENSE file for details
