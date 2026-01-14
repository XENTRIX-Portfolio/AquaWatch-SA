# 💧 AquaWatch SA - "Every Drop Counts"

Empower South African communities and municipalities to combat water loss, monitor consumption, and ensure sustainable water access through crowdsourced reporting and smart analytics.

## 🏗️ Project Structure

```
AquaWatchSA/
├── mobile_app/      # Flutter mobile app (iOS/Android)
├── web/             # React web portal
├── desktop/         # WinForms desktop app
├── firebase/        # Firestore rules and configs
└── docs/            # Documentation
```

## 🚀 Tech Stack

- **Database**: Firebase Firestore (Blaze Plan - Pay-as-you-go)
- **Authentication**: Firebase Auth
- **Notifications**: FCM (Firebase Cloud Messaging)
- **Storage**: Firebase Storage
- **Hosting**: Firebase Hosting (web), GitHub Pages (alternative)

> **Note**: This project uses Firebase Blaze plan for production scalability. See [docs/COST_OPTIMIZATION.md](docs/COST_OPTIMIZATION.md) for cost optimization strategies.

## 📱 Platforms

### Mobile App (Flutter)
- Quick leak reporting with photo + GPS
- Interactive leak map
- Water usage tracking
- Gamification (challenges, leaderboards)
- Offline-first design

### Web Portal (React)
- Public leak heatmap
- Municipal dashboard
- Analytics and reporting
- Real-time updates

### Desktop App (WinForms)
- Advanced leak management
- Bulk operations
- Work order system
- Offline capability

## 🔧 Quick Start

See [docs/SETUP.md](docs/SETUP.md) for complete setup instructions.

### Prerequisites
- Node.js 18+
- Flutter SDK 3.0+
- .NET Framework 4.8+ (for desktop app)
- Firebase account (free tier)

### Quick Setup

1. **Firebase Setup:**
   - Create project at https://console.firebase.google.com
   - Enable Firestore, Auth, Storage, FCM
   - Upgrade to Blaze plan (pay-as-you-go) for production
   - Deploy security rules: `firebase deploy --only firestore:rules`
   - Deploy indexes: `firebase deploy --only firestore:indexes`
   - (Optional) Deploy Cloud Functions: `cd firebase/functions && npm install && firebase deploy --only functions`

2. **Mobile App:**
   ```bash
   cd mobile_app
   flutterfire configure
   flutter pub get
   flutter run
   ```

3. **Web Portal:**
   ```bash
   cd web
   npm install
   # Update src/firebase/config.js with your Firebase config
   npm run dev
   ```

4. **Desktop App:**
   - Set `GOOGLE_APPLICATION_CREDENTIALS` environment variable
   - Open in Visual Studio
   - Build and run

## 📊 Firestore Collections

- `users/` - User profiles and stats
- `leakReports/` - Citizen-reported leaks
- `waterUsage/` - Household consumption data
- `challenges/` - Conservation challenges
- `municipalities/` - Municipality data
- `notifications/` - System notifications

## 🎨 Design System

- **Primary Color**: Deep Blue (#0066CC)
- **Secondary Color**: Vibrant Cyan (#00D9FF)
- **Accent Color**: Sunset Orange (#FF6B35)
- **Success Color**: Fresh Green (#00C48C)
- **Typography**: Poppins (headings), Inter (body)

## 📈 Pricing & Limits

**Blaze Plan (Pay-as-you-go):**
- Firestore: $0.06 per 100K reads, $0.18 per 100K writes
- Storage: $0.18 per GB/month
- Hosting: 10GB storage, 360MB/day transfer (free tier)
- FCM: Unlimited notifications
- Cloud Functions: 2M invocations/month free

**Cost Optimization:** All queries are optimized with limits, indexes, and caching. See [docs/COST_OPTIMIZATION.md](docs/COST_OPTIMIZATION.md) for detailed strategies.

## 🤝 Contributing

This is a community-driven project. Contributions welcome!

## 📄 License

MIT License - Free for all use cases
