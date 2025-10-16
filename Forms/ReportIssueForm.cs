using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public class ReportIssueForm : Form
    {
        private readonly List<Issue> reportedIssues = new List<Issue>();
        private int progressValue = 0;

        // Modern colors
        private readonly Color primaryColor = Color.FromArgb(0, 102, 204);
        private readonly Color successColor = Color.FromArgb(76, 175, 80);

        // Controls
        private TextBox txtLocation;
        private ComboBox cmbCategory;
        private RichTextBox rtbDescription;
        private TextBox txtFilePath;
        private Button btnAttachMedia, btnSubmit, btnBackToMain;
        private ProgressBar progressBar;
        private Label lblEncouragement, lblProgress, lblTitle, lblCharCount;
        private Panel pnlHeader, pnlFooter;
        private PictureBox pbAttachmentPreview;
        private ToolTip toolTip;

        public ReportIssueForm()
        {
            InitializeComponent();
            InitializeEngagementFeature();
            ApplyModernStyling();
            EnhanceAccessibility();
            AddCharacterCounter();
        }

        private void InitializeComponent()
        {
            // Form settings
            this.Text = "Report Municipal Issue";
            this.Size = new Size(650, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Header panel
            pnlHeader = new Panel
            {
                Size = new Size(650, 80),
                BackColor = primaryColor,
                Dock = DockStyle.Top
            };

            lblTitle = new Label
            {
                Text = "REPORT AN ISSUE",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(250, 30)
            };

            pnlHeader.Controls.Add(lblTitle);

            // Main content
            var lblLocation = CreateLabel("Location:", 50, 100);
            txtLocation = CreateTextBox(50, 130, 250);
            txtLocation.TextChanged += TxtLocation_TextChanged;

            var lblCategory = CreateLabel("Category:", 320, 100);
            cmbCategory = CreateComboBox(320, 130, 250);
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;

            var lblDescription = CreateLabel("Description:", 50, 180);
            rtbDescription = CreateRichTextBox(50, 210, 520, 120);
            rtbDescription.TextChanged += RtbDescription_TextChanged;

            var lblAttachment = CreateLabel("Attachment:", 50, 350);
            txtFilePath = CreateTextBox(50, 380, 350);
            txtFilePath.ReadOnly = true;

            btnAttachMedia = CreateButton("Browse Files", 410, 380, 120, 23);
            btnAttachMedia.Click += BtnAttachMedia_Click;

            pbAttachmentPreview = new PictureBox
            {
                Size = new Size(100, 100),
                Location = new Point(540, 350),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
            };

            // Progress section
            var lblProgressTitle = CreateLabel("Reporting Progress:", 50, 450);
            lblProgressTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            progressBar = new ProgressBar
            {
                Location = new Point(50, 480),
                Size = new Size(520, 20)
            };

            lblProgress = CreateLabel("0% Complete", 580, 480);
            lblProgress.Font = new Font("Segoe UI", 9);

            lblEncouragement = CreateLabel("Start by describing the issue you've encountered...", 50, 510);
            lblEncouragement.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblEncouragement.ForeColor = Color.Gray;

            // Footer panel
            pnlFooter = new Panel
            {
                Size = new Size(650, 80),
                BackColor = Color.FromArgb(240, 240, 240),
                Dock = DockStyle.Bottom
            };

            btnSubmit = CreateButton("SUBMIT REPORT", 200, 15, 150, 40);
            btnSubmit.BackColor = successColor;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Click += BtnSubmit_Click;

            btnBackToMain = CreateButton("BACK", 370, 15, 100, 40);
            btnBackToMain.Click += BtnBackToMain_Click;

            pnlFooter.Controls.AddRange(new Control[] { btnSubmit, btnBackToMain });

            // Add all controls to form
            this.Controls.AddRange(new Control[] {
                pnlHeader, lblLocation, txtLocation, lblCategory, cmbCategory,
                lblDescription, rtbDescription, lblAttachment, txtFilePath,
                btnAttachMedia, pbAttachmentPreview, lblProgressTitle,
                progressBar, lblProgress, lblEncouragement, pnlFooter
            });

            this.FormClosing += ReportIssueForm_FormClosing;
        }

        // Helper methods for control creation
        private Label CreateLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true };
        }

        private TextBox CreateTextBox(int x, int y, int width)
        {
            return new TextBox { Location = new Point(x, y), Size = new Size(width, 23) };
        }

        private ComboBox CreateComboBox(int x, int y, int width)
        {
            var cmb = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmb.Items.AddRange(new object[] { "Select Category", "Sanitation", "Roads & Pavements", "Water & Utilities", "Electricity", "Parks & Recreation", "Public Safety", "Other" });
            cmb.SelectedIndex = 0;
            return cmb;
        }

        private RichTextBox CreateRichTextBox(int x, int y, int width, int height)
        {
            return new RichTextBox { Location = new Point(x, y), Size = new Size(width, height), BorderStyle = BorderStyle.FixedSingle };
        }

        private Button CreateButton(string text, int x, int y, int width, int height)
        {
            var button = new Button { Text = text, Location = new Point(x, y), Size = new Size(width, height), FlatStyle = FlatStyle.Flat };
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void ApplyModernStyling()
        {
            // Style all buttons
            foreach (Control control in this.Controls)
            {
                if (control is Button button && button != btnSubmit)
                {
                    button.BackColor = primaryColor;
                    button.ForeColor = Color.White;
                    button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 82, 184);
                }
            }

            // Style combo box and text boxes
            cmbCategory.Font = new Font("Segoe UI", 9);
            txtLocation.Font = new Font("Segoe UI", 9);
            rtbDescription.Font = new Font("Segoe UI", 9);
        }

        private void InitializeEngagementFeature()
        {
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = progressValue;
        }

        private void EnhanceAccessibility()
        {
            // Add tooltips
            toolTip = new ToolTip();
            toolTip.SetToolTip(txtLocation, "Enter the exact location where the issue was observed");
            toolTip.SetToolTip(cmbCategory, "Select the most relevant category for your issue");
            toolTip.SetToolTip(rtbDescription, "Provide detailed description including time, date, and specific details");
            toolTip.SetToolTip(btnAttachMedia, "Attach photos or documents related to the issue");

            // Set tab order
            txtLocation.TabIndex = 1;
            cmbCategory.TabIndex = 2;
            rtbDescription.TabIndex = 3;
            btnAttachMedia.TabIndex = 4;
            btnSubmit.TabIndex = 5;
            btnBackToMain.TabIndex = 6;
        }

        private void AddCharacterCounter()
        {
            lblCharCount = new Label
            {
                Location = new Point(50, 340),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8),
                Text = "0/500 characters"
            };

            this.Controls.Add(lblCharCount);
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter the location of the issue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLocation.Focus();
                return false;
            }

            if (cmbCategory.SelectedIndex <= 0)
            {
                MessageBox.Show("Please select a valid category for the issue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(rtbDescription.Text) || rtbDescription.Text.Length < 10)
            {
                MessageBox.Show("Please provide a detailed description (at least 10 characters).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rtbDescription.Focus();
                return false;
            }

            if (rtbDescription.Text.Length > 500)
            {
                MessageBox.Show("Description must be less than 500 characters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rtbDescription.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(txtFilePath.Text))
            {
                try
                {
                    FileInfo fileInfo = new FileInfo(txtFilePath.Text);
                    if (fileInfo.Length > 5 * 1024 * 1024) // 5MB limit
                    {
                        MessageBox.Show("File size must be less than 5MB.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                catch
                {
                    MessageBox.Show("Invalid file path. Please select a valid file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private void BtnAttachMedia_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Documents|*.pdf;*.doc;*.docx|All Files|*.*";
                    openFileDialog.Title = "Select a File to Attach";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        txtFilePath.Text = openFileDialog.FileName;
                        UpdateProgress(25);

                        // Show image preview if it's an image
                        if (IsImageFile(openFileDialog.FileName))
                        {
                            pbAttachmentPreview.Image = Image.FromFile(openFileDialog.FileName);
                            pbAttachmentPreview.Visible = true;
                        }
                        else
                        {
                            pbAttachmentPreview.Visible = false;
                        }

                        MessageBox.Show("File attached successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsImageFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return extension == ".jpg" || extension == ".jpeg" || extension == ".png" ||
                   extension == ".gif" || extension == ".bmp";
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Issue newIssue = new Issue
            {
                Location = txtLocation.Text,
                Category = cmbCategory.SelectedItem?.ToString() ?? "General",
                Description = rtbDescription.Text,
                FilePath = txtFilePath.Text,
                ReportDate = DateTime.Now,
                Status = "Submitted"
            };

            reportedIssues.Add(newIssue);

            string reference = "REF-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            MessageBox.Show($"Issue reported successfully!\nReference: {reference}\n\nTotal reports this session: {reportedIssues.Count}",
                          "Thank You", MessageBoxButtons.OK, MessageBoxIcon.Information);

            UpdateProgress(100);

            if (MessageBox.Show("Would you like to report another issue?", "Continue",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ClearForm();
            }
            else
            {
                ReturnToMainMenu();
            }
        }

        private void UpdateProgress(int value)
        {
            progressValue = value;
            progressBar.Value = progressValue;
            lblProgress.Text = $"{progressValue}% Complete";

            string[] messages = {
                "Start by describing the issue you've encountered...",
                "Great! You've provided the location details.",
                "Excellent! The category helps us route your issue properly.",
                "Perfect! Detailed descriptions help us resolve issues faster.",
                "Thank you for being an engaged citizen! Your report is complete."
            };

            int messageIndex = progressValue / 25;
            if (messageIndex < messages.Length)
            {
                lblEncouragement.Text = messages[messageIndex];
            }
        }

        private void ClearForm()
        {
            txtLocation.Clear();
            cmbCategory.SelectedIndex = 0;
            rtbDescription.Clear();
            txtFilePath.Clear();
            pbAttachmentPreview.Visible = false;
            pbAttachmentPreview.Image = null;
            progressValue = 0;
            progressBar.Value = 0;
            lblProgress.Text = "0% Complete";
            lblEncouragement.Text = "Start by describing the issue you've encountered...";
            lblCharCount.Text = "0/500 characters";
            lblCharCount.ForeColor = Color.Gray;
        }

        private void ReturnToMainMenu()
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnBackToMain_Click(object sender, EventArgs e)
        {
            ReturnToMainMenu();
        }

        private void TxtLocation_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtLocation.Text) && progressValue < 25)
            {
                UpdateProgress(25);
            }
        }

        private void RtbDescription_TextChanged(object sender, EventArgs e)
        {
            // Update character count
            lblCharCount.Text = $"{rtbDescription.Text.Length}/500 characters";
            lblCharCount.ForeColor = rtbDescription.Text.Length > 500 ? Color.Red : Color.Gray;

            if (!string.IsNullOrWhiteSpace(rtbDescription.Text) && progressValue < 50)
            {
                UpdateProgress(50);
            }
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedIndex > 0 && progressValue < 75)
            {
                UpdateProgress(75);
            }
        }

        private void ReportIssueForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Optional: Add confirmation dialog for unsaved changes
        }
    }

    public class Issue
    {
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
        public DateTime ReportDate { get; set; }
        public string Status { get; set; }
    }
}