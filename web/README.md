# AquaWatch Web Portal

React web application for public map and municipal dashboard.

## Features

- ✅ Public leak heatmap
- ✅ Municipal dashboard with analytics
- ✅ Real-time updates
- ✅ Responsive design
- ✅ Role-based access

## Setup

1. Install dependencies:
   ```bash
   npm install
   ```

2. Configure Firebase in `src/firebase/config.js`

3. Run development server:
   ```bash
   npm run dev
   ```

4. Build for production:
   ```bash
   npm run build
   ```

## Deployment

### Firebase Hosting
```bash
firebase deploy --only hosting
```

### Netlify/Vercel
Connect your GitHub repository and deploy automatically.

## Project Structure

```
src/
├── main.jsx                 # Entry point
├── App.jsx                  # Main app component
├── pages/                   # Page components
│   ├── PublicMap.jsx
│   ├── Login.jsx
│   └── Dashboard.jsx
├── components/              # Reusable components
│   └── ProtectedRoute.jsx
├── contexts/                # React contexts
│   └── AuthContext.jsx
└── firebase/                # Firebase config
    └── config.js
```

## Technologies

- React 18
- Vite
- Firebase SDK
- Leaflet (maps)
- Recharts (charts)
- React Router
