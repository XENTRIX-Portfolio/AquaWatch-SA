using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Google.Cloud.Firestore;
using System.Threading.Tasks;

namespace AquaWatchDesktop
{
    public partial class MainForm : Form
    {
        private FirestoreDb db;
        private TabControl tabControl;
        private DataGridView leaksGridView;
        private Label statsLabel;
        private List<LeakReport> leaks = new List<LeakReport>();

        public MainForm()
        {
            InitializeComponent();
            InitializeFirestore();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "AquaWatch SA - Command Center";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // Create menu bar
            var menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("Export to CSV", null, ExportToCsv_Click);
            fileMenu.DropDownItems.Add("Import from CSV", null, ImportFromCsv_Click);
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());
            
            var toolsMenu = new ToolStripMenuItem("Tools");
            toolsMenu.DropDownItems.Add("Settings", null, Settings_Click);
            toolsMenu.DropDownItems.Add("Sync Data", null, SyncData_Click);
            
            var helpMenu = new ToolStripMenuItem("Help");
            helpMenu.DropDownItems.Add("About", null, About_Click);

            menuStrip.Items.AddRange(new[] { fileMenu, toolsMenu, helpMenu });
            this.MainMenuStrip = menuStrip;

            // Create tab control
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            // Leak Management Tab
            var leakTab = new TabPage("Leak Management");
            leakTab.Controls.Add(CreateLeakManagementPanel());
            tabControl.TabPages.Add(leakTab);

            // Analytics Tab
            var analyticsTab = new TabPage("Analytics");
            analyticsTab.Controls.Add(CreateAnalyticsPanel());
            tabControl.TabPages.Add(analyticsTab);

            // Work Orders Tab
            var workOrdersTab = new TabPage("Work Orders");
            workOrdersTab.Controls.Add(CreateWorkOrdersPanel());
            tabControl.TabPages.Add(workOrdersTab);

            this.Controls.Add(tabControl);
            this.Controls.Add(menuStrip);
        }

        private void InitializeFirestore()
        {
            try
            {
                // Get project ID from environment or config
                var projectId = Environment.GetEnvironmentVariable("FIREBASE_PROJECT_ID") ?? "your-project-id";
                db = FirestoreDb.Create(projectId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to Firestore: {ex.Message}", 
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateLeakManagementPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill };

            // Stats panel at top
            var statsPanel = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(0, 102, 204)
            };

            statsLabel = new Label
            {
                Text = "Loading...",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            statsPanel.Controls.Add(statsLabel);

            // Data grid view
            leaksGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            leaksGridView.Columns.Add("Id", "ID");
            leaksGridView.Columns.Add("Address", "Address");
            leaksGridView.Columns.Add("Severity", "Severity");
            leaksGridView.Columns.Add("Status", "Status");
            leaksGridView.Columns.Add("UrgencyScore", "Urgency");
            leaksGridView.Columns.Add("CreatedAt", "Reported");

            leaksGridView.CellDoubleClick += LeaksGridView_CellDoubleClick;

            // Action buttons
            var buttonPanel = new Panel
            {
                Height = 50,
                Dock = DockStyle.Bottom
            };

            var refreshBtn = new Button
            {
                Text = "Refresh",
                Dock = DockStyle.Left,
                Width = 120,
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            refreshBtn.Click += (s, e) => LoadData();

            var assignBtn = new Button
            {
                Text = "Assign to Crew",
                Dock = DockStyle.Left,
                Width = 150,
                BackColor = Color.FromArgb(0, 217, 255),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            assignBtn.Click += AssignBtn_Click;

            var resolveBtn = new Button
            {
                Text = "Mark Resolved",
                Dock = DockStyle.Left,
                Width = 150,
                BackColor = Color.FromArgb(0, 196, 140),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            resolveBtn.Click += ResolveBtn_Click;

            buttonPanel.Controls.AddRange(new Control[] { refreshBtn, assignBtn, resolveBtn });

            panel.Controls.Add(leaksGridView);
            panel.Controls.Add(statsPanel);
            panel.Controls.Add(buttonPanel);

            return panel;
        }

        private Panel CreateAnalyticsPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill };
            var label = new Label
            {
                Text = "Analytics Dashboard\n\n" +
                       "• Consumption trends\n" +
                       "• Loss patterns\n" +
                       "• Hotspot identification\n" +
                       "• Response time metrics",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F)
            };
            panel.Controls.Add(label);
            return panel;
        }

        private Panel CreateWorkOrdersPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill };
            var label = new Label
            {
                Text = "Work Order System\n\n" +
                       "• Auto-generate tickets from reports\n" +
                       "• Assign crews\n" +
                       "• Track completion\n" +
                       "• Generate reports",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F)
            };
            panel.Controls.Add(label);
            return panel;
        }

        private async void LoadData()
        {
            if (db == null) return;

            try
            {
                statsLabel.Text = "Loading data...";
                var collection = db.Collection("leakReports");
                var snapshot = await collection
                    .WhereEqualTo("status", "pending")
                    .OrderByDescending("urgencyScore")
                    .Limit(100)
                    .GetSnapshotAsync();

                leaks.Clear();
                leaksGridView.Rows.Clear();

                foreach (var doc in snapshot.Documents)
                {
                    var data = doc.ToDictionary();
                    var leak = new LeakReport
                    {
                        Id = doc.Id,
                        Address = data.ContainsKey("address") ? data["address"].ToString() : "",
                        Severity = data.ContainsKey("severity") ? data["severity"].ToString() : "",
                        Status = data.ContainsKey("status") ? data["status"].ToString() : "",
                        UrgencyScore = data.ContainsKey("urgencyScore") ? Convert.ToInt32(data["urgencyScore"]) : 0,
                        CreatedAt = data.ContainsKey("createdAt") && data["createdAt"] is Timestamp ts 
                            ? ts.ToDateTime().ToString("yyyy-MM-dd HH:mm") 
                            : ""
                    };

                    leaks.Add(leak);
                    leaksGridView.Rows.Add(
                        leak.Id,
                        leak.Address,
                        leak.Severity,
                        leak.Status,
                        leak.UrgencyScore,
                        leak.CreatedAt
                    );
                }

                var total = leaks.Count;
                var pending = leaks.Count(l => l.Status == "pending");
                var inProgress = leaks.Count(l => l.Status == "in_progress");
                var resolved = leaks.Count(l => l.Status == "resolved");

                statsLabel.Text = $"Total: {total} | Pending: {pending} | In Progress: {inProgress} | Resolved: {resolved}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LeaksGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var leak = leaks[e.RowIndex];
                var detailForm = new LeakDetailForm(leak, db);
                detailForm.ShowDialog();
                LoadData(); // Refresh after detail view
            }
        }

        private async void AssignBtn_Click(object sender, EventArgs e)
        {
            if (leaksGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a leak to assign.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedIndex = leaksGridView.SelectedRows[0].Index;
            var leak = leaks[selectedIndex];

            // In production, show a dialog to select crew member
            var crewId = "crew-001"; // Placeholder

            try
            {
                var docRef = db.Collection("leakReports").Document(leak.Id);
                await docRef.UpdateAsync("assignedTo", crewId);
                await docRef.UpdateAsync("status", "in_progress");

                MessageBox.Show("Leak assigned successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error assigning leak: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ResolveBtn_Click(object sender, EventArgs e)
        {
            if (leaksGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a leak to resolve.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedIndex = leaksGridView.SelectedRows[0].Index;
            var leak = leaks[selectedIndex];

            try
            {
                var docRef = db.Collection("leakReports").Document(leak.Id);
                await docRef.UpdateAsync("status", "resolved");
                await docRef.UpdateAsync("resolvedAt", Timestamp.GetCurrentTimestamp());

                MessageBox.Show("Leak marked as resolved!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resolving leak: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv_Click(object sender, EventArgs e)
        {
            // TODO: Implement CSV export
            MessageBox.Show("CSV export feature coming soon!", "Info", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ImportFromCsv_Click(object sender, EventArgs e)
        {
            // TODO: Implement CSV import
            MessageBox.Show("CSV import feature coming soon!", "Info", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Settings_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Settings feature coming soon!", "Info", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void SyncData_Click(object sender, EventArgs e)
        {
            await LoadData();
            MessageBox.Show("Data synced successfully!", "Success", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void About_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "AquaWatch SA - Command Center\n\n" +
                "Version 1.0.0\n" +
                "Every Drop Counts\n\n" +
                "Built with Firebase Firestore",
                "About AquaWatch",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

    public class LeakReport
    {
        public string Id { get; set; }
        public string Address { get; set; }
        public string Severity { get; set; }
        public string Status { get; set; }
        public int UrgencyScore { get; set; }
        public string CreatedAt { get; set; }
    }
}
