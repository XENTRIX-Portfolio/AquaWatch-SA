using System;
using System.Drawing;
using System.Windows.Forms;
using Google.Cloud.Firestore;

namespace AquaWatchDesktop
{
    public partial class LeakDetailForm : Form
    {
        private LeakReport leak;
        private FirestoreDb db;

        public LeakDetailForm(LeakReport leak, FirestoreDb db)
        {
            this.leak = leak;
            this.db = db;
            InitializeComponent();
            LoadLeakDetails();
        }

        private void InitializeComponent()
        {
            this.Text = $"Leak Details - {leak.Id}";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            var idLabel = new Label
            {
                Text = $"ID: {leak.Id}",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var addressLabel = new Label
            {
                Text = $"Address: {leak.Address}",
                Location = new Point(20, 50),
                AutoSize = true
            };

            var severityLabel = new Label
            {
                Text = $"Severity: {leak.Severity}",
                Location = new Point(20, 80),
                AutoSize = true
            };

            var statusLabel = new Label
            {
                Text = $"Status: {leak.Status}",
                Location = new Point(20, 110),
                AutoSize = true
            };

            var urgencyLabel = new Label
            {
                Text = $"Urgency Score: {leak.UrgencyScore}",
                Location = new Point(20, 140),
                AutoSize = true
            };

            var createdAtLabel = new Label
            {
                Text = $"Reported: {leak.CreatedAt}",
                Location = new Point(20, 170),
                AutoSize = true
            };

            var closeBtn = new Button
            {
                Text = "Close",
                Size = new Size(100, 30),
                Location = new Point(450, 400),
                DialogResult = DialogResult.OK
            };

            panel.Controls.AddRange(new Control[]
            {
                idLabel, addressLabel, severityLabel, statusLabel,
                urgencyLabel, createdAtLabel, closeBtn
            });

            this.Controls.Add(panel);
        }

        private async void LoadLeakDetails()
        {
            try
            {
                var docRef = db.Collection("leakReports").Document(leak.Id);
                var snapshot = await docRef.GetSnapshotAsync();

                if (snapshot.Exists)
                {
                    var data = snapshot.ToDictionary();
                    // Load additional details if needed
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading details: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
