# Deployment Guide

## Mobile App Deployment

### Android

1. Generate signing key:
   ```bash
   keytool -genkey -v -keystore ~/aquawatch-release-key.jks -keyalg RSA -keysize 2048 -validity 10000 -alias aquawatch
   ```

2. Create `android/key.properties`:
   ```properties
   storePassword=your-password
   keyPassword=your-password
   keyAlias=aquawatch
   storeFile=/path/to/aquawatch-release-key.jks
   ```

3. Build release APK:
   ```bash
   flutter build apk --release
   ```

4. Build App Bundle (for Play Store):
   ```bash
   flutter build appbundle --release
   ```

### iOS

1. Open `ios/Runner.xcworkspace` in Xcode
2. Configure signing & capabilities
3. Archive the app (Product > Archive)
4. Upload to App Store Connect

## Web Deployment

### Firebase Hosting

```bash
cd web
npm run build
firebase deploy --only hosting
```

### Alternative: Netlify

1. Connect GitHub repository
2. Build command: `npm run build`
3. Publish directory: `dist`
4. Deploy

### Alternative: Vercel

```bash
npm install -g vercel
cd web
vercel
```

## Desktop App Distribution

1. Build Release version in Visual Studio
2. Publish using ClickOnce or create installer
3. Distribute via:
   - Internal network share
   - Download link
   - USB drives

## Environment Variables

### Production

Set these in your deployment environment:

- `FIREBASE_PROJECT_ID`
- `GOOGLE_APPLICATION_CREDENTIALS` (desktop only)
- `GOOGLE_MAPS_API_KEY` (mobile)

## Monitoring

- Firebase Console > Analytics
- Firebase Console > Performance Monitoring
- Firebase Console > Crashlytics (if enabled)
