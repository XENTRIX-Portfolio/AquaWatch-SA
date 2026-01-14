# 🚀 AquaWatch SA - Quick Start Guide

Get up and running in 15 minutes!

## Step 1: Firebase Setup (5 min)

1. Go to https://console.firebase.google.com
2. Create new project: "AquaWatch SA"
3. Enable these services:
   - ✅ Firestore Database (production mode)
   - ✅ Authentication (Email/Password)
   - ✅ Storage
   - ✅ Cloud Messaging

4. Get your config:
   - Project Settings > General > Your apps > Web app
   - Copy the `firebaseConfig` object

## Step 2: Deploy Security Rules (2 min)

```bash
npm install -g firebase-tools
firebase login
firebase init firestore
# Select your project
# Use firebase/firestore.rules
firebase deploy --only firestore:rules
```

## Step 3: Mobile App (3 min)

```bash
cd mobile
flutterfire configure  # Select your Firebase project
flutter pub get
flutter run
```

**Note:** For Android, add Google Maps API key to `android/app/src/main/AndroidManifest.xml`

## Step 4: Web Portal (3 min)

```bash
cd web
npm install
```

Edit `web/src/firebase/config.js` and paste your Firebase config:

```javascript
const firebaseConfig = {
  apiKey: "YOUR_API_KEY",
  authDomain: "YOUR_AUTH_DOMAIN",
  projectId: "YOUR_PROJECT_ID",
  // ... rest of config
}
```

```bash
npm run dev
```

Visit http://localhost:3000

## Step 5: Desktop App (2 min)

1. Set environment variable:
   ```powershell
   $env:GOOGLE_APPLICATION_CREDENTIALS = "path/to/service-account.json"
   $env:FIREBASE_PROJECT_ID = "your-project-id"
   ```

2. Get service account:
   - Firebase Console > Project Settings > Service Accounts
   - Generate New Private Key
   - Save JSON file

3. Open `desktop/AquaWatchDesktop/AquaWatchDesktop.csproj` in Visual Studio
4. Build and run (F5)

## Test It Out!

1. **Create a test user:**
   - Mobile app: Sign up with email/password
   - Or Firebase Console > Authentication > Add User

2. **Report a leak:**
   - Open mobile app
   - Tap "Report" tab
   - Take photo, fill details, submit

3. **View on web:**
   - Open http://localhost:3000
   - See your leak on the map!

4. **Manage in desktop:**
   - Open desktop app
   - See leak in "Leak Management" tab
   - Assign or resolve it

## Troubleshooting

**Mobile: Maps not showing?**
- Add Google Maps API key to AndroidManifest.xml

**Web: Can't connect to Firebase?**
- Check `src/firebase/config.js` has correct values
- Check browser console for errors

**Desktop: Firebase connection failed?**
- Verify `GOOGLE_APPLICATION_CREDENTIALS` is set
- Check service account JSON file path

## Next Steps

- 📖 Read [docs/SETUP.md](docs/SETUP.md) for detailed setup
- 📚 Check [docs/API.md](docs/API.md) for Firestore structure
- 🚀 See [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md) for production deployment

## Free Tier Limits

- **Firestore:** 50K reads/day, 20K writes/day, 1GB storage
- **Storage:** 5GB storage, 1GB/day transfer
- **Hosting:** 10GB storage, 360MB/day transfer
- **FCM:** Unlimited notifications

Perfect for testing and small deployments! 🎉
