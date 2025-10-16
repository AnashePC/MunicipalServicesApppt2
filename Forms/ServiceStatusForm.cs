using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MunicipalServicesApp.Forms
{
    public partial class ServiceStatusForm : BaseForm
    {
        public ServiceStatusForm()
        {
            InitializeComponent();
            CreateControls();
            WireUpEventHandlers();
        }

        private void InitializeComponent()
        {
            this.Text = "Service Request Status";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void CreateControls()
        {
            // Clear any existing controls
            this.Controls.Clear();

            // Title Label
            var lblTitle = new Label();
            lblTitle.Text = "Service Request Status";
            lblTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitle.Size = new Size(300, 30);
            lblTitle.Location = new Point(100, 50);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Status message
            var lblStatus = new Label();
            lblStatus.Text = "Service status functionality will be implemented in Part 3\n\nThis feature will allow citizens to:\n• Track service request progress\n• View estimated completion times\n• Receive status updates";
            lblStatus.Size = new Size(400, 120);
            lblStatus.Location = new Point(50, 120);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblStatus);

            // Back Button
            var btnBack = new Button();
            btnBack.Name = "btnBack";
            btnBack.Text = "Back to Main Menu";
            btnBack.Size = new Size(150, 35);
            btnBack.Location = new Point(175, 280);
            this.Controls.Add(btnBack);
        }

        private void WireUpEventHandlers()
        {
            var btnBack = this.Controls.Find("btnBack", true).FirstOrDefault() as Button;
            if (btnBack != null)
            {
                btnBack.Click += BtnBack_Click;
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            ReturnToMainMenu(this);
        }
    }
}