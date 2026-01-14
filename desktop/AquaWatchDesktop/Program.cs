using System;
using System.Windows.Forms;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System.IO;
using FirebaseAdmin.Auth;

namespace AquaWatchDesktop
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Initialize Firebase Admin SDK
            InitializeFirebase();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        static void InitializeFirebase()
        {
            try
            {
                // Check if Firebase is already initialized
                if (FirebaseApp.DefaultInstance != null)
                {
                    return;
                }

                // Note: In production, use a service account JSON file
                // For now, we'll use default credentials or environment variable
                var credentialPath = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");
                
                if (!string.IsNullOrEmpty(credentialPath) && File.Exists(credentialPath))
                {
                    var credential = GoogleCredential.FromFile(credentialPath);
                    FirebaseApp.Create(new AppOptions()
                    {
                        Credential = credential
                    });
                }
                else
                {
                    // Try to use default credentials (for development)
                    try
                    {
                        FirebaseApp.Create(new AppOptions()
                        {
                            Credential = GoogleCredential.GetApplicationDefault()
                        });
                    }
                    catch
                    {
                        // If default credentials fail, create without credentials
                        // This will require authentication on each request
                        FirebaseApp.Create(new AppOptions());
                    }
                }
            }
            catch (Exception ex)
            {
                // Show warning but don't prevent app from starting
                // User can still use the app, but Firebase features won't work
                System.Diagnostics.Debug.WriteLine($"Firebase initialization failed: {ex.Message}");
            }
        }
    }
}
