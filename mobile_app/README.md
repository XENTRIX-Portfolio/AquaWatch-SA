# AquaWatch Mobile App

Flutter mobile application for iOS and Android.

## Features

- ✅ Quick leak reporting with photo + GPS
- ✅ Interactive leak map
- ✅ Water usage tracking
- ✅ Leaderboard and gamification
- ✅ Offline-first design
- ✅ Push notifications

## Setup

1. Install Flutter SDK 3.0+
2. Run `flutterfire configure` to set up Firebase
3. Install dependencies: `flutter pub get`
4. Run: `flutter run`

## Configuration

### Android

Add Google Maps API key to `android/app/src/main/AndroidManifest.xml`:

```xml
<meta-data
    android:name="com.google.android.geo.API_KEY"
    android:value="YOUR_GOOGLE_MAPS_API_KEY"/>
```

### iOS

Add Google Maps API key to `ios/Runner/AppDelegate.swift`.

## Building

### Android APK
```bash
flutter build apk --release
```

### Android App Bundle
```bash
flutter build appbundle --release
```

### iOS
```bash
flutter build ios --release
```

## Project Structure

```
lib/
├── main.dart                 # App entry point
├── screens/                 # UI screens
│   ├── splash_screen.dart
│   ├── auth/
│   └── home/
├── providers/               # State management
│   ├── auth_provider.dart
│   ├── leak_provider.dart
│   └── user_provider.dart
├── services/                # Services
│   └── notification_service.dart
└── utils/                   # Utilities
    └── theme.dart
```
