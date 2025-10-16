using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public class EventsForm : Form
    {
        // Data Structures
        private Dictionary<int, Event> eventsDictionary;
        private SortedDictionary<DateTime, List<Event>> eventsByDate;
        private HashSet<string> uniqueCategories;
        private Queue<Event> recentlyViewedQueue;
        private Stack<Event> browsingHistory;
        private Dictionary<string, int> userPreferences;

        private ListView eventsListView;
        private ComboBox categoryComboBox;
        private TextBox searchTextBox;
        private ListBox recentListBox;
        private ListBox recommendationsListBox;
        private Label dataStructuresLabel;

        private readonly Color primaryColor = Color.FromArgb(0, 102, 204);

        public EventsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Events Management System";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            InitializeDataStructures();
            CreateUI();
            LoadSampleData();
            DisplayAllEvents();
            UpdateDataStructuresInfo();
        }

        private void InitializeDataStructures()
        {
            eventsDictionary = new Dictionary<int, Event>();
            eventsByDate = new SortedDictionary<DateTime, List<Event>>();
            uniqueCategories = new HashSet<string>();
            recentlyViewedQueue = new Queue<Event>();
            browsingHistory = new Stack<Event>();
            userPreferences = new Dictionary<string, int>();
        }

        private void CreateUI()
        {
            // Header
            var headerPanel = new Panel
            {
                Size = new Size(900, 80),
                Dock = DockStyle.Top,
                BackColor = primaryColor
            };

            var titleLabel = new Label
            {
                Text = "EVENTS MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(300, 25)
            };

            headerPanel.Controls.Add(titleLabel);

            // Search Panel
            var searchPanel = new Panel
            {
                Size = new Size(900, 50),
                Location = new Point(0, 80),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            var searchLabel = new Label { Text = "Search:", Location = new Point(20, 15), AutoSize = true };
            searchTextBox = new TextBox { Location = new Point(80, 12), Size = new Size(200, 23) };
            searchTextBox.TextChanged += OnSearch;

            var categoryLabel = new Label { Text = "Category:", Location = new Point(300, 15), AutoSize = true };
            categoryComboBox = new ComboBox { Location = new Point(370, 12), Size = new Size(150, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            searchPanel.Controls.AddRange(new Control[] { searchLabel, searchTextBox, categoryLabel, categoryComboBox });

            // Main Content
            var mainPanel = new Panel
            {
                Size = new Size(600, 440),
                Location = new Point(20, 140)
            };

            // Events List
            eventsListView = new ListView
            {
                Size = new Size(580, 300),
                Location = new Point(10, 10),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };

            eventsListView.Columns.Add("Date", 100);
            eventsListView.Columns.Add("Title", 250);
            eventsListView.Columns.Add("Category", 120);
            eventsListView.Columns.Add("Priority", 80);
            eventsListView.DoubleClick += (s, e) => ShowSelectedEventDetails();

            // Sidebar
            var sidebarPanel = new Panel
            {
                Size = new Size(250, 440),
                Location = new Point(630, 140),
                BorderStyle = BorderStyle.FixedSingle
            };

            var recentLabel = new Label { Text = "Recently Viewed (Queue):", Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            recentListBox = new ListBox { Location = new Point(10, 35), Size = new Size(230, 80) };

            var recommendationsLabel = new Label { Text = "Recommendations:", Location = new Point(10, 130), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            recommendationsListBox = new ListBox { Location = new Point(10, 155), Size = new Size(230, 100) };

            dataStructuresLabel = new Label
            {
                Text = "Data Structures:\n• Dictionary\n• SortedDictionary\n• HashSet\n• Queue\n• Stack",
                Location = new Point(10, 270),
                Size = new Size(230, 100),
                Font = new Font("Segoe UI", 8)
            };

            var backButton = new Button
            {
                Text = "Back to Main",
                Location = new Point(10, 380),
                Size = new Size(100, 30),
                BackColor = primaryColor,
                ForeColor = Color.White
            };
            backButton.Click += (s, e) => this.Close();

            sidebarPanel.Controls.AddRange(new Control[] { recentLabel, recentListBox, recommendationsLabel, recommendationsListBox, dataStructuresLabel, backButton });

            mainPanel.Controls.Add(eventsListView);

            this.Controls.AddRange(new Control[] { headerPanel, searchPanel, mainPanel, sidebarPanel });
        }

        private void LoadSampleData()
        {
            var events = new[]
            {
                new Event(1, "Community Clean-up", "Park maintenance day", "Environment", DateTime.Now.AddDays(2), "High"),
                new Event(2, "Town Hall Meeting", "Monthly council meeting", "Government", DateTime.Now.AddDays(5), "High"),
                new Event(3, "Youth Sports Day", "Soccer tournament", "Sports", DateTime.Now.AddDays(7), "Medium"),
                new Event(4, "Water Maintenance", "System maintenance", "Utilities", DateTime.Now.AddDays(1), "High"),
                new Event(5, "Art Exhibition", "Local artists showcase", "Arts", DateTime.Now.AddDays(10), "Low")
            };

            foreach (var evt in events)
            {
                eventsDictionary.Add(evt.Id, evt);

                var dateKey = evt.Date.Date;
                if (!eventsByDate.ContainsKey(dateKey))
                    eventsByDate[dateKey] = new List<Event>();
                eventsByDate[dateKey].Add(evt);

                uniqueCategories.Add(evt.Category);
            }

            categoryComboBox.Items.Add("All Categories");
            foreach (var category in uniqueCategories.OrderBy(c => c))
            {
                categoryComboBox.Items.Add(category);
            }
            categoryComboBox.SelectedIndex = 0;
        }

        private void DisplayAllEvents()
        {
            eventsListView.Items.Clear();

            foreach (var dateGroup in eventsByDate)
            {
                foreach (var evt in dateGroup.Value.OrderBy(e => e.Date))
                {
                    var item = new ListViewItem(evt.Date.ToString("MMM dd, yyyy"));
                    item.SubItems.Add(evt.Title);
                    item.SubItems.Add(evt.Category);
                    item.SubItems.Add(evt.Priority);
                    item.Tag = evt;

                    if (evt.Priority == "High")
                        item.BackColor = Color.LightCoral;
                    else if (evt.Priority == "Medium")
                        item.BackColor = Color.LightYellow;

                    eventsListView.Items.Add(item);
                }
            }
        }

        private void OnSearch(object sender, EventArgs e)
        {
            var filteredEvents = eventsDictionary.Values.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                string searchTerm = searchTextBox.Text.ToLower();
                filteredEvents = filteredEvents.Where(evt =>
                    evt.Title.ToLower().Contains(searchTerm) ||
                    evt.Description.ToLower().Contains(searchTerm));

                TrackUserPreference($"search:{searchTerm}");
            }

            if (categoryComboBox.SelectedIndex > 0)
            {
                string selectedCategory = categoryComboBox.SelectedItem.ToString();
                filteredEvents = filteredEvents.Where(evt => evt.Category == selectedCategory);
                TrackUserPreference($"category:{selectedCategory}");
            }

            eventsListView.Items.Clear();
            foreach (var evt in filteredEvents.OrderBy(e => e.Date))
            {
                var item = new ListViewItem(evt.Date.ToString("MMM dd, yyyy"));
                item.SubItems.Add(evt.Title);
                item.SubItems.Add(evt.Category);
                item.SubItems.Add(evt.Priority);
                item.Tag = evt;
                eventsListView.Items.Add(item);
            }

            UpdateRecommendations();
        }

        private void ShowSelectedEventDetails()
        {
            if (eventsListView.SelectedItems.Count == 0) return;

            var selectedEvent = eventsListView.SelectedItems[0].Tag as Event;
            if (selectedEvent != null)
            {
                string details = $@"Event Details:

Title: {selectedEvent.Title}
Category: {selectedEvent.Category}
Priority: {selectedEvent.Priority}
Date: {selectedEvent.Date:MMMM dd, yyyy}

Description:
{selectedEvent.Description}

Data Structures Used:
• Dictionary (fast lookup)
• Queue (recently viewed)
• Stack (browsing history)";

                MessageBox.Show(details, "Event Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Add to queue
                if (recentlyViewedQueue.Count >= 5)
                    recentlyViewedQueue.Dequeue();
                recentlyViewedQueue.Enqueue(selectedEvent);
                UpdateRecentList();

                // Add to stack
                browsingHistory.Push(selectedEvent);

                // Track preferences
                TrackUserPreference($"view:{selectedEvent.Category}");
                UpdateRecommendations();
                UpdateDataStructuresInfo();
            }
        }

        private void TrackUserPreference(string preference)
        {
            if (userPreferences.ContainsKey(preference))
                userPreferences[preference]++;
            else
                userPreferences[preference] = 1;
        }

        private void UpdateRecommendations()
        {
            recommendationsListBox.Items.Clear();

            if (userPreferences.Count == 0)
            {
                recommendationsListBox.Items.Add("Browse events to get recommendations");
                return;
            }

            var topCategory = userPreferences
                .Where(p => p.Key.StartsWith("category:") || p.Key.StartsWith("view:"))
                .OrderByDescending(p => p.Value)
                .FirstOrDefault();

            if (topCategory.Key != null)
            {
                string category = topCategory.Key.Split(':')[1];
                var recommendations = eventsDictionary.Values
                    .Where(e => e.Category == category)
                    .Where(e => !recentlyViewedQueue.Contains(e))
                    .Take(3);

                foreach (var rec in recommendations)
                {
                    recommendationsListBox.Items.Add(rec.Title);
                }
            }
        }

        private void UpdateRecentList()
        {
            recentListBox.Items.Clear();
            foreach (var evt in recentlyViewedQueue.Reverse())
            {
                recentListBox.Items.Add(evt.Title);
            }
        }

        private void UpdateDataStructuresInfo()
        {
            string info = $@"Data Structures:

Dictionary: {eventsDictionary.Count} events
SortedDictionary: {eventsByDate.Count} dates
HashSet: {uniqueCategories.Count} categories
Queue: {recentlyViewedQueue.Count} recent
Stack: {browsingHistory.Count} history
User Prefs: {userPreferences.Count} tracked";

            dataStructuresLabel.Text = info;
        }
    }

    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Priority { get; set; }

        public Event(int id, string title, string description, string category, DateTime date, string priority)
        {
            Id = id;
            Title = title;
            Description = description;
            Category = category;
            Date = date;
            Priority = priority;
        }
    }
}