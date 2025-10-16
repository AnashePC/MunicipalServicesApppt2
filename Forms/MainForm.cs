using System;
using System.Drawing;
using System.Windows.Forms;
using MunicipalServicesApp.Forms;

namespace MunicipalServicesApp
{
    public partial class MainForm : Form
    {
        private Button btnReportIssues;
        private Button btnLocalEvents;
        private Button btnServiceStatus;
        private Button btnExit;
        private Label lblTitle;

        public MainForm()
        {
            InitializeComponent();
            CreateControls();
            WireUpEventHandlers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "Municipal Services App";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            this.ResumeLayout(false);
        }

        private void CreateControls()
        {
            // Title Label
            lblTitle = new Label();
            lblTitle.Text = "Municipal Services";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 204);
            lblTitle.Size = new Size(300, 30);
            lblTitle.Location = new Point(100, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Report Issues Button
            btnReportIssues = new Button();
            btnReportIssues.Text = "Report Issues";
            btnReportIssues.Size = new Size(200, 40);
            btnReportIssues.Location = new Point(150, 80);
            btnReportIssues.Font = new Font("Arial", 10, FontStyle.Bold);
            btnReportIssues.BackColor = Color.FromArgb(0, 102, 204);
            btnReportIssues.ForeColor = Color.White;
            btnReportIssues.FlatStyle = FlatStyle.Flat;
            btnReportIssues.FlatAppearance.BorderSize = 0;
            btnReportIssues.Cursor = Cursors.Hand;
            this.Controls.Add(btnReportIssues);

            // Local Events Button
            btnLocalEvents = new Button();
            btnLocalEvents.Text = "Local Events & Announcements";
            btnLocalEvents.Size = new Size(200, 40);
            btnLocalEvents.Location = new Point(150, 140);
            btnLocalEvents.Font = new Font("Arial", 10, FontStyle.Bold);
            btnLocalEvents.BackColor = Color.FromArgb(0, 102, 204);
            btnLocalEvents.ForeColor = Color.White;
            btnLocalEvents.FlatStyle = FlatStyle.Flat;
            btnLocalEvents.FlatAppearance.BorderSize = 0;
            btnLocalEvents.Cursor = Cursors.Hand;
            this.Controls.Add(btnLocalEvents);

            // Service Status Button
            btnServiceStatus = new Button();
            btnServiceStatus.Text = "Service Request Status";
            btnServiceStatus.Size = new Size(200, 40);
            btnServiceStatus.Location = new Point(150, 200);
            btnServiceStatus.Font = new Font("Arial", 10, FontStyle.Bold);
            btnServiceStatus.BackColor = Color.FromArgb(0, 102, 204);
            btnServiceStatus.ForeColor = Color.White;
            btnServiceStatus.FlatStyle = FlatStyle.Flat;
            btnServiceStatus.FlatAppearance.BorderSize = 0;
            btnServiceStatus.Cursor = Cursors.Hand;
            this.Controls.Add(btnServiceStatus);

            // Exit Button
            btnExit = new Button();
            btnExit.Text = "Exit";
            btnExit.Size = new Size(200, 40);
            btnExit.Location = new Point(150, 260);
            btnExit.Font = new Font("Arial", 10, FontStyle.Bold);
            btnExit.BackColor = Color.FromArgb(220, 53, 69);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Cursor = Cursors.Hand;
            this.Controls.Add(btnExit);
        }

        private void WireUpEventHandlers()
        {
            btnReportIssues.Click += BtnReportIssues_Click;
            btnLocalEvents.Click += BtnLocalEvents_Click;
            btnServiceStatus.Click += BtnServiceStatus_Click;
            btnExit.Click += BtnExit_Click;
        }

        private void BtnReportIssues_Click(object sender, EventArgs e)
        {
            try
            {
                // Use your existing ReportIssueForm from Part 1
                ReportIssueForm reportForm = new ReportIssueForm();
                reportForm.Show();
                this.Hide();

                // When report form closes, show main form again
                reportForm.FormClosed += (s, args) => this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Report Issues: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLocalEvents_Click(object sender, EventArgs e)
        {
            try
            {
                LocalEventsForm eventsForm = new LocalEventsForm();
                eventsForm.Show();
                this.Hide();

                // When events form closes, show main form again
                eventsForm.FormClosed += (s, args) => this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Local Events: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnServiceStatus_Click(object sender, EventArgs e)
        {
            try
            {
                ServiceStatusForm statusForm = new ServiceStatusForm();
                statusForm.Show();
                this.Hide();

                // When status form closes, show main form again
                statusForm.FormClosed += (s, args) => this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Service Status: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to exit?",
                    "Exit Application",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
            base.OnFormClosing(e);
        }
    }
}