using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MunicipalServicesApp.Models;
using MunicipalServicesApp.CustomStructures;

namespace MunicipalServicesApp.Forms
{
    public partial class LocalEventsForm : BaseForm
    {
        private List<EventInfo> _events;
        private SmartEventRecommender _smartRecommender;
        private CircularBuffer<EventInfo> _recentEventsBuffer;
        private Queue<EventInfo> _upcomingQueue;
        private Stack<EventInfo> _browsingHistory;
        private HashSet<string> _categories;

        public LocalEventsForm()
        {
            InitializeComponent();
            InitializeDataStructures();
            LoadMockEvents();
            CreateControls();
            WireUpEventHandlers();
            DisplayEvents();
            UpdateDataStructureInfo();
        }

        private void InitializeComponent()
        {
            this.Text = "Local Events & Announcements - With Custom Data Structures";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
        }

        private void InitializeDataStructures()
        {
            _events = new List<EventInfo>();
            _smartRecommender = new SmartEventRecommender();
            _recentEventsBuffer = new CircularBuffer<EventInfo>(5); // Custom circular buffer
            _upcomingQueue = new Queue<EventInfo>();
            _browsingHistory = new Stack<EventInfo>();
            _categories = new HashSet<string>();
        }

        private void CreateControls()
        {
            this.Controls.Clear();

            // Title
            var lblTitle = new Label();
            lblTitle.Text = "Local Events & Announcements";
            lblTitle.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 204);
            lblTitle.Size = new Size(400, 30);
            lblTitle.Location = new Point(200, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Custom Data Structure Info
            var lblDataStructures = new Label();
            lblDataStructures.Name = "lblDataStructures";
            lblDataStructures.Text = "Custom Data Structures: SmartEventRecommender, CircularBuffer";
            lblDataStructures.Size = new Size(400, 20);
            lblDataStructures.Location = new Point(200, 50);
            lblDataStructures.ForeColor = Color.DarkGreen;
            lblDataStructures.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblDataStructures);

            // Search Box
            var txtSearch = new TextBox();
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.Location = new Point(50, 90);
            txtSearch.Text = "Search events...";
            this.Controls.Add(txtSearch);

            // Search Button
            var btnSearch = new Button();
            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(80, 25);
            btnSearch.Location = new Point(260, 90);
            btnSearch.BackColor = Color.FromArgb(0, 102, 204);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnSearch);

            // Events List
            var lstEvents = new ListBox();
            lstEvents.Name = "lstEvents";
            lstEvents.Size = new Size(600, 200);
            lstEvents.Location = new Point(50, 130);
            this.Controls.Add(lstEvents);

            // Smart Recommendations
            var lblRecommendation = new Label();
            lblRecommendation.Name = "lblRecommendation";
            lblRecommendation.Text = "Smart Recommendations: Interact with events to see suggestions";
            lblRecommendation.Size = new Size(400, 40);
            lblRecommendation.Location = new Point(50, 340);
            lblRecommendation.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(lblRecommendation);

            // Trending Categories
            var lblTrending = new Label();
            lblTrending.Name = "lblTrending";
            lblTrending.Text = "Trending Categories: ";
            lblTrending.Size = new Size(400, 40);
            lblTrending.Location = new Point(50, 390);
            lblTrending.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(lblTrending);

            // Action Buttons
            var btnShowUpcoming = new Button();
            btnShowUpcoming.Name = "btnShowUpcoming";
            btnShowUpcoming.Text = "Show Next Upcoming (Queue)";
            btnShowUpcoming.Size = new Size(180, 35);
            btnShowUpcoming.Location = new Point(50, 440);
            btnShowUpcoming.BackColor = Color.FromArgb(40, 167, 69);
            btnShowUpcoming.ForeColor = Color.White;
            btnShowUpcoming.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnShowUpcoming);

            var btnViewRecent = new Button();
            btnViewRecent.Name = "btnViewRecent";
            btnViewRecent.Text = "View Recent (Circular Buffer)";
            btnViewRecent.Size = new Size(180, 35);
            btnViewRecent.Location = new Point(240, 440);
            btnViewRecent.BackColor = Color.FromArgb(255, 193, 7);
            btnViewRecent.ForeColor = Color.Black;
            btnViewRecent.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnViewRecent);

            var btnViewHistory = new Button();
            btnViewHistory.Name = "btnViewHistory";
            btnViewHistory.Text = "Browsing History (Stack)";
            btnViewHistory.Size = new Size(180, 35);
            btnViewHistory.Location = new Point(430, 440);
            btnViewHistory.BackColor = Color.FromArgb(111, 66, 193);
            btnViewHistory.ForeColor = Color.White;
            btnViewHistory.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnViewHistory);

            // Back Button
            var btnBack = new Button();
            btnBack.Name = "btnBack";
            btnBack.Text = "Back to Main Menu";
            btnBack.Size = new Size(150, 35);
            btnBack.Location = new Point(320, 490);
            btnBack.BackColor = Color.FromArgb(108, 117, 125);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            this.Controls.Add(btnBack);
        }

        private void WireUpEventHandlers()
        {
            var btnSearch = this.Controls.Find("btnSearch", true).FirstOrDefault() as Button;
            var btnBack = this.Controls.Find("btnBack", true).FirstOrDefault() as Button;
            var btnShowUpcoming = this.Controls.Find("btnShowUpcoming", true).FirstOrDefault() as Button;
            var btnViewRecent = this.Controls.Find("btnViewRecent", true).FirstOrDefault() as Button;
            var btnViewHistory = this.Controls.Find("btnViewHistory", true).FirstOrDefault() as Button;
            var txtSearch = this.Controls.Find("txtSearch", true).FirstOrDefault() as TextBox;
            var lstEvents = this.Controls.Find("lstEvents", true).FirstOrDefault() as ListBox;

            if (btnSearch != null) btnSearch.Click += BtnSearch_Click;
            if (btnBack != null) btnBack.Click += BtnBack_Click;
            if (btnShowUpcoming != null) btnShowUpcoming.Click += BtnShowUpcoming_Click;
            if (btnViewRecent != null) btnViewRecent.Click += BtnViewRecent_Click;
            if (btnViewHistory != null) btnViewHistory.Click += BtnViewHistory_Click;
            if (txtSearch != null) txtSearch.KeyPress += TxtSearch_KeyPress;
            if (lstEvents != null) lstEvents.DoubleClick += LstEvents_DoubleClick;
        }

        private void TxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnSearch_Click(sender, e);
                e.Handled = true;
            }
        }

        private void LoadMockEvents()
        {
            _events = new List<EventInfo>
            {
                new EventInfo { Title = "Community Clean-Up", Category = "Environment", Date = DateTime.Now.AddDays(2), Description = "Join us for a neighbourhood clean-up." },
                new EventInfo { Title = "Youth Sports Day", Category = "Sports", Date = DateTime.Now.AddDays(4), Description = "Fun games for youth and families." },
                new EventInfo { Title = "Power Maintenance", Category = "Utilities", Date = DateTime.Now.AddDays(1), Description = "Scheduled maintenance for local substations." },
                new EventInfo { Title = "Town Hall Meeting", Category = "Governance", Date = DateTime.Now.AddDays(3), Description = "Discuss community issues and solutions." },
                new EventInfo { Title = "Art Exhibition", Category = "Arts", Date = DateTime.Now.AddDays(5), Description = "Local artists showcase their work." }
            };

            // Fill Queue (upcoming events in chronological order)
            foreach (var e in _events.OrderBy(ev => ev.Date))
                _upcomingQueue.Enqueue(e);

            // Fill Set (unique categories)
            foreach (var e in _events)
                _categories.Add(e.Category);
        }

        private void DisplayEvents(IEnumerable<EventInfo> eventsToDisplay = null)
        {
            var lstEvents = this.Controls.Find("lstEvents", true).FirstOrDefault() as ListBox;
            if (lstEvents == null) return;

            lstEvents.Items.Clear();
            var events = eventsToDisplay ?? _events;

            foreach (var ev in events.OrderBy(e => e.Date))
                lstEvents.Items.Add(ev);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            var txtSearch = this.Controls.Find("txtSearch", true).FirstOrDefault() as TextBox;
            if (txtSearch == null) return;

            string query = txtSearch.Text.ToLower();

            // Record search in custom recommender
            _smartRecommender.RecordUserAction(query, "search");

            var results = _events.Where(ev =>
                ev.Title.ToLower().Contains(query) ||
                ev.Category.ToLower().Contains(query) ||
                ev.Description.ToLower().Contains(query)).ToList();

            DisplayEvents(results);
            UpdateRecommendations();
            UpdateDataStructureInfo();

            // Track in recent stack
            foreach (var ev in results)
                _browsingHistory.Push(ev);
        }

        private void BtnShowUpcoming_Click(object sender, EventArgs e)
        {
            if (_upcomingQueue.Count > 0)
            {
                var next = _upcomingQueue.Dequeue();
                MessageBox.Show($"Next Upcoming Event:\n\nTitle: {next.Title}\nDate: {next.Date.ToShortDateString()}\nCategory: {next.Category}\n\nDescription: {next.Description}",
                              "Upcoming Event (Queue)");
            }
            else
            {
                MessageBox.Show("No more upcoming events in the queue!");
            }
        }

        private void BtnViewRecent_Click(object sender, EventArgs e)
        {
            if (_recentEventsBuffer.Count > 0)
            {
                var recentEvents = string.Join("\n", _recentEventsBuffer.GetBufferContents().Select(e => $"• {e.Title}"));
                MessageBox.Show($"Recently Viewed Events (Circular Buffer):\n\n{recentEvents}", "Recent Events");
            }
            else
            {
                MessageBox.Show("No recent events viewed yet! Double-click on events to add them to the buffer.");
            }
        }

        private void BtnViewHistory_Click(object sender, EventArgs e)
        {
            if (_browsingHistory.Count > 0)
            {
                var history = string.Join("\n", _browsingHistory.Take(5).Select(e => $"• {e.Title}"));
                MessageBox.Show($"Browsing History (Stack - LIFO):\n\n{history}", "Browsing History");
            }
            else
            {
                MessageBox.Show("No browsing history yet!");
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            ReturnToMainMenu(this);
        }

        private void LstEvents_DoubleClick(object sender, EventArgs e)
        {
            var lstEvents = this.Controls.Find("lstEvents", true).FirstOrDefault() as ListBox;
            if (lstEvents?.SelectedItem is EventInfo selectedEvent)
            {
                // Record user view action in custom recommender
                _smartRecommender.RecordUserAction(selectedEvent.Category, "view");

                // Add to circular buffer
                _recentEventsBuffer.Enqueue(selectedEvent);

                // Add to browsing history stack
                _browsingHistory.Push(selectedEvent);

                MessageBox.Show($"Event Details:\n\nTitle: {selectedEvent.Title}\nCategory: {selectedEvent.Category}\nDate: {selectedEvent.Date.ToShortDateString()}\n\nDescription: {selectedEvent.Description}",
                              "Event Information");

                UpdateRecommendations();
                UpdateDataStructureInfo();
            }
        }

        private void UpdateDataStructureInfo()
        {
            var lblDataStructures = this.Controls.Find("lblDataStructures", true).FirstOrDefault() as Label;
            if (lblDataStructures != null)
            {
                lblDataStructures.Text = $"Custom Structures: SmartRecommender({_smartRecommender.TotalInteractions} interactions), CircularBuffer({_recentEventsBuffer.Count}/5 items)";
            }
        }

        private void UpdateRecommendations()
        {
            var lblRecommendation = this.Controls.Find("lblRecommendation", true).FirstOrDefault() as Label;
            var lblTrending = this.Controls.Find("lblTrending", true).FirstOrDefault() as Label;

            if (lblRecommendation != null)
            {
                var recommendations = _smartRecommender.GetSmartRecommendations(3);
                lblRecommendation.Text = $"Smart Recommendations: {string.Join(", ", recommendations)}";
            }

            if (lblTrending != null)
            {
                var trending = _smartRecommender.GetTrendingCategories(2);
                lblTrending.Text = $"Trending Categories: {string.Join(", ", trending)}";
            }
        }
    }
}