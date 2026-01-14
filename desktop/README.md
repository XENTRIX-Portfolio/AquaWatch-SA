# AquaWatch Desktop - Command Center

WinForms desktop application for municipal water leak management.

## Setup

1. Install .NET Framework 4.8 or later
2. Install Visual Studio 2019 or later
3. Set environment variable `GOOGLE_APPLICATION_CREDENTIALS` to your Firebase service account JSON file
4. Set environment variable `FIREBASE_PROJECT_ID` to your Firebase project ID
5. Open `AquaWatchDesktop.sln` in Visual Studio
6. Restore NuGet packages
7. Build and run

## Features

- Leak Management: View, assign, and resolve leak reports
- Analytics Dashboard: View statistics and trends
- Work Order System: Manage maintenance tasks
- CSV Import/Export: Bulk operations
- Offline Support: SQLite local cache (coming soon)

## Configuration

Create a `app.config` file with your Firebase project settings:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
  <appSettings>
    <add key="FirebaseProjectId" value="your-project-id" />
  </appSettings>
</configuration>
```

## Service Account Setup

1. Go to Firebase Console > Project Settings > Service Accounts
2. Click "Generate New Private Key"
3. Save the JSON file
4. Set `GOOGLE_APPLICATION_CREDENTIALS` environment variable to the file path
