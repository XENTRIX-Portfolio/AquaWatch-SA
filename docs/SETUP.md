# AquaWatch SA - Setup Guide

Complete setup instructions for all three platforms.

## Prerequisites

- Node.js 18+ (for web)
- Flutter SDK 3.0+ (for mobile)
- .NET Framework 4.8+ (for desktop)
- Firebase account (free tier)

## Firebase Setup

### 1. Create Firebase Project

1. Go to [Firebase Console](https://console.firebase.google.com)
2. Click "Add Project"
3. Name it "AquaWatch SA" (or your preferred name)
4. Enable Google Analytics (optional)

### 2. Enable Services

#### Firestore Database
1. Go to Firestore Database
2. Click "Create Database"
3. Start in **production mode** (we'll add security rules)
4. Choose a location (e.g., `us-central1`)

#### Authentication
1. Go to Authentication
2. Click "Get Started"
3. Enable **Email/Password** provider
4. (Optional) Enable **Google Sign-In**

#### Storage
1. Go to Storage
2. Click "Get Started"
3. Start in **production mode**
4. Use the same location as Firestore

#### Cloud Messaging (FCM)
1. Go to Project Settings > Cloud Messaging
2. Note your **Server Key** (for backend use)
3. Generate **Web Push Certificate** (for web)

### 3. Deploy Security Rules

1. Install Firebase CLI:
   ```bash
   npm install -g firebase-tools
   ```

2. Login to Firebase:
   ```bash
   firebase login
   ```

3. Initialize Firebase in project root:
   ```bash
   firebase init firestore
   ```
   - Select your project
   - Use `firebase/firestore.rules` as rules file
   - Use `firebase/firestore.indexes.json` as indexes file

4. Deploy rules:
   ```bash
   firebase deploy --only firestore:rules
   firebase deploy --only firestore:indexes
   ```

### 4. Get Configuration

1. Go to Project Settings > General
2. Scroll to "Your apps"
3. Click the web icon (</>) to add a web app
4. Copy the `firebaseConfig` object
5. Save it for web app configuration

## Mobile App Setup (Flutter)

### 1. Install Flutter

Follow [Flutter Installation Guide](https://docs.flutter.dev/get-started/install)

### 2. Configure Firebase

1. Install Firebase CLI:
   ```bash
   npm install -g firebase-tools
   ```

2. Install FlutterFire CLI:
   ```bash
   dart pub global activate flutterfire_cli
   ```

3. Configure Firebase for Flutter:
   ```bash
   cd mobile
   flutterfire configure
   ```
   - Select your Firebase project
   - Select platforms (iOS, Android, or both)
   - This generates `lib/firebase_options.dart`

### 3. Install Dependencies

```bash
cd mobile
flutter pub get
```

### 4. Android Setup

1. Open `android/app/build.gradle`
2. Set `minSdkVersion` to 21 or higher
3. Add Google Maps API key to `android/app/src/main/AndroidManifest.xml`:
   ```xml
   <meta-data
       android:name="com.google.android.geo.API_KEY"
       android:value="YOUR_GOOGLE_MAPS_API_KEY"/>
   ```

### 5. iOS Setup (if building for iOS)

1. Open `ios/Runner.xcworkspace` in Xcode
2. Add Google Maps API key to `ios/Runner/AppDelegate.swift`
3. Update `ios/Podfile` if needed

### 6. Run the App

```bash
flutter run
```

## Web Portal Setup (React)

### 1. Install Dependencies

```bash
cd web
npm install
```

### 2. Configure Firebase

1. Open `web/src/firebase/config.js`
2. Replace the placeholder values with your Firebase config:
   ```javascript
   const firebaseConfig = {
     apiKey: "YOUR_API_KEY",
     authDomain: "YOUR_AUTH_DOMAIN",
     projectId: "YOUR_PROJECT_ID",
     storageBucket: "YOUR_STORAGE_BUCKET",
     messagingSenderId: "YOUR_MESSAGING_SENDER_ID",
     appId: "YOUR_APP_ID"
   }
   ```

### 3. Run Development Server

```bash
npm run dev
```

The app will open at `http://localhost:3000`

### 4. Build for Production

```bash
npm run build
```

### 5. Deploy to Firebase Hosting

```bash
firebase init hosting
# Select existing project
# Set public directory to: web/dist
# Configure as single-page app: Yes
# Don't overwrite index.html: No

firebase deploy --only hosting
```

## Desktop App Setup (WinForms)

### 1. Prerequisites

- Visual Studio 2019 or later
- .NET Framework 4.8 Developer Pack

### 2. Service Account Setup

1. Go to Firebase Console > Project Settings > Service Accounts
2. Click "Generate New Private Key"
3. Save the JSON file securely (e.g., `C:\firebase\service-account.json`)

### 3. Set Environment Variables

**Windows (PowerShell):**
```powershell
$env:GOOGLE_APPLICATION_CREDENTIALS = "C:\firebase\service-account.json"
$env:FIREBASE_PROJECT_ID = "your-project-id"
```

**Windows (Command Prompt):**
```cmd
set GOOGLE_APPLICATION_CREDENTIALS=C:\firebase\service-account.json
set FIREBASE_PROJECT_ID=your-project-id
```

**Permanent (System Properties):**
1. Right-click "This PC" > Properties
2. Advanced System Settings > Environment Variables
3. Add new System Variable:
   - Name: `GOOGLE_APPLICATION_CREDENTIALS`
   - Value: Path to your service account JSON file
4. Add another:
   - Name: `FIREBASE_PROJECT_ID`
   - Value: Your Firebase project ID

### 4. Open and Build

1. Open `desktop/AquaWatchDesktop/AquaWatchDesktop.csproj` in Visual Studio
2. Restore NuGet packages (right-click solution > Restore NuGet Packages)
3. Build the solution (Ctrl+Shift+B)
4. Run (F5)

## Testing

### Create Test User

1. Go to Firebase Console > Authentication
2. Click "Add User"
3. Enter email and password
4. Note the UID

### Create Test Municipality

1. Go to Firestore Database
2. Create collection `municipalities`
3. Add document with ID (e.g., "test-municipality"):
   ```json
   {
     "name": "Test Municipality",
     "province": "Gauteng",
     "contactEmail": "test@example.com",
     "contactPhone": "+27123456789",
     "totalLeaksReported": 0,
     "totalLeaksResolved": 0
   }
   ```

### Create Test User Document

1. In Firestore, create collection `users`
2. Add document with ID = your test user's UID:
   ```json
   {
     "name": "Test User",
     "email": "test@example.com",
     "phone": "+27123456789",
     "role": "citizen",
     "municipality": "test-municipality",
     "suburb": "Test Suburb",
     "points": 0,
     "leaksReported": 0,
     "waterSaved": 0,
     "createdAt": [timestamp]
   }
   ```

## Troubleshooting

### Mobile App

**Issue: Firebase not initialized**
- Check `lib/firebase_options.dart` exists
- Run `flutterfire configure` again

**Issue: Maps not showing**
- Verify Google Maps API key is set
- Enable Maps SDK in Google Cloud Console

### Web App

**Issue: CORS errors**
- Check Firebase config values
- Verify Firestore rules allow public read

**Issue: Maps not loading**
- Check browser console for errors
- Verify Leaflet CSS is loaded

### Desktop App

**Issue: Firebase connection failed**
- Verify `GOOGLE_APPLICATION_CREDENTIALS` is set
- Check service account JSON file path is correct
- Verify service account has Firestore permissions

**Issue: NuGet packages not restoring**
- Check internet connection
- Try clearing NuGet cache
- Verify .NET Framework 4.8 is installed

## Next Steps

1. Customize branding and colors
2. Add more municipalities
3. Set up FCM for push notifications
4. Configure analytics
5. Set up automated backups

## Support

For issues, check:
- Firebase Console logs
- Browser/device console
- Application logs
