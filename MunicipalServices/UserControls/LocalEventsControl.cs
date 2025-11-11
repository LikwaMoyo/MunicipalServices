using MunicipalServices.Classes;

namespace MunicipalServices.UserControls
{
    /// <summary>
    /// UserControl that manages the display, filtering, and recommendation of local events.
    /// Handles loading events, managing search history, showing recommendations, and displaying
    /// event details to the user in a DataGridView and ListBox.
    /// </summary>
    public partial class LocalEventsControl : UserControl
    {
        // ----------------------------
        // Core Data Structures
        // ----------------------------

        /// <summary>
        /// Dictionary that stores events sorted by date for fast retrieval and filtering.
        /// Key: Event date, Value: List of events on that date.
        /// </summary>
        private SortedDictionary<DateTime, List<EventClass>> eventsByDate = new SortedDictionary<DateTime, List<EventClass>>();

        /// <summary>
        /// Stores unique categories of events to populate category filters.
        /// </summary>
        private HashSet<string> categories = new HashSet<string>();

        /// <summary>
        /// Queue used to simulate announcements; can be used for a chronological display of events.
        /// </summary>
        private Queue<EventClass> announcementsQueue = new Queue<EventClass>();

        /// <summary>
        /// Stack storing the user's most recent search categories.
        /// Ensures last-in-first-out retrieval and helps generate recommendations.
        /// </summary>
        private Stack<string> recentSearches = new Stack<string>();

        /// <summary>
        /// Reference to the main Form (Form1) to synchronize persistent data like search history
        /// and recommended events between controls and the main application.
        /// </summary>
        private Form1 mainForm;

        //---------------------------------------------------------------------//
        /// <summary>
        /// Constructor
        /// Initializes the UserControl by setting up sample events, loading user data, 
        /// populating categories, and displaying events. Ensures mainForm reference is obtained before restoring data.
        /// </summary>
        public LocalEventsControl()
        {
            InitializeComponent();
            LoadSampleEvents();
            mainForm = (Form1)Application.OpenForms["Form1"]; // Retrieve reference to Form1 to access shared collections
            RestoreUserData();
            PopulateCategoryComboBox();
            DisplayAllEvents();           
        }

        // ----------------------------
        // User Data Management
        // ----------------------------

        //---------------------------------------------------------------------//
        /// <summary>
        /// Restores previous user data from Form1 including:
        /// - Recent search history (used for recommendations)
        /// - Previously saved recommended events
        /// Ensures the user’s search and recommendations persist across sessions.
        /// </summary>
        private void RestoreUserData()
        {
            // Restore previous search history
            if (mainForm.EventSearchHistory.Any())
            {
                recentSearches = new Stack<string>(mainForm.EventSearchHistory.Reverse());
                ShowRecentSearches();
            }

            // Restore recommendations
            if (mainForm.RecommendedEvents.Any())
            {
                lstRecommendations.Items.Clear();
                foreach (var ev in mainForm.RecommendedEvents)
                {
                    var item = new ListBoxHelperClass
                    {
                        Event = ev,
                        DisplayText = $"{ev.Name} - {ev.Category} ({ev.Date.ToShortDateString()})"
                    };
                    lstRecommendations.Items.Add(item);
                }
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Saves user data back to Form1 including:
        /// - Current search history
        /// - Updated recommended events based on recent searches
        /// Ensures persistence across user interactions and sessions.
        /// </summary>
        private void SaveUserData()
        {
            // Update recent search history
            mainForm.EventSearchHistory.Clear();
            foreach (var search in recentSearches.Reverse())
            {
                mainForm.EventSearchHistory.AddLast(search);
            }

            // Update recommendations
            mainForm.RecommendedEvents.Clear();
            foreach (var ev in GetRecommendedEvents())
            {
                mainForm.RecommendedEvents.AddLast(ev);
            }
        }

        // ----------------------------
        // Event Loading and Management 
        // ----------------------------

        //---------------------------------------------------------------------//
        /// <summary>
        /// Loads events from the repository into internal data structures.
        /// Each event is added to the dictionary, category list, and announcements queue.
        /// </summary>
        private void LoadSampleEvents()
        {
            var events = EventRepository.GetAllEvents();

            foreach (var ev in events)
            {
                AddEvent(ev);
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Adds a single event to internal data structures.
        /// - Updates eventsByDate dictionary
        /// - Adds the category to the HashSet
        /// - Enqueues event into announcementsQueue
        /// </summary>
        /// <param name="ev">Event to add</param>
        private void AddEvent(EventClass ev)
        {
            if (!eventsByDate.ContainsKey(ev.Date))
                eventsByDate[ev.Date] = new List<EventClass>();

            eventsByDate[ev.Date].Add(ev);
            categories.Add(ev.Category);
            announcementsQueue.Enqueue(ev);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Populates the category ComboBox.
        /// Clears existing items, adds "All" option, then adds unique categories from HashSet.
        /// </summary>
        private void PopulateCategoryComboBox()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.Add("All");

            foreach (var cat in categories)
            {
                cboCategory.Items.Add(cat);
            }

            cboCategory.SelectedIndex = 0;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Displays all events in the DataGridView.
        /// Flattens the dictionary to a list and selects relevant columns for display.
        /// Hides Description column by default for cleaner UI.
        /// </summary>
        private void DisplayAllEvents()
        {
            var allEvents = eventsByDate.Values.SelectMany(list => list).ToList();
            dgvEvents.DataSource = allEvents
                .Select(ev => new
                {
                    ev.Name,
                    ev.Category,
                    Date = ev.Date.ToShortDateString(),
                    ev.Description
                }).ToList();

            // Hide Description column after binding
            if (dgvEvents.Columns["Description"] != null)
                dgvEvents.Columns["Description"].Visible = false;
        }

        // ----------------------------
        // Search & Filtering
        // ----------------------------

        //---------------------------------------------------------------------//
        /// <summary>
        /// Handles the Search button click.
        /// Filters events by selected category and date range.
        /// Updates DataGridView, recent searches, and dynamic recommendations.
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string selectedCategory = cboCategory.SelectedItem?.ToString() ?? "All";
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Start date cannot be after end date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var filteredEvents = eventsByDate.Values.SelectMany(list => list).ToList();

            filteredEvents = filteredEvents
                .Where(ev => ev.Date.Date >= startDate && ev.Date.Date <= endDate)
                .ToList();

            if (selectedCategory != "All")
            {
                filteredEvents = filteredEvents
                    .Where(ev => ev.Category.Equals(selectedCategory, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Update smart search memory
            if (selectedCategory != "All")
                UpdateRecentSearches(selectedCategory);

            ShowRecentSearches();

            dgvEvents.DataSource = filteredEvents
                .Select(ev => new
                {
                    ev.Name,
                    ev.Category,
                    Date = ev.Date.ToShortDateString(),
                    ev.Description
                }).ToList();

            // Hide Description column after binding
            if (dgvEvents.Columns["Description"] != null)
                dgvEvents.Columns["Description"].Visible = false;

            if (filteredEvents.Count == 0)
                MessageBox.Show("No events found for the selected range or category.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShowRecommendations();
            SaveUserData();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Updates the recent searches stack in a smart way:
        /// - Keeps most recent at the top
        /// - Avoids duplicates
        /// - Limits to 5 recent searches
        /// </summary>
        /// <param name="category">Category to add</param>
        private void UpdateRecentSearches(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return;

            // Remove duplicates so same category doesn’t stack up
            var tempList = recentSearches.ToList();

            // If already exists, remove it (so it can be re-added at the top)
            tempList.RemoveAll(c => c.Equals(category, StringComparison.OrdinalIgnoreCase));

            // Add the newest one on top
            tempList.Insert(0, category);

            // Keep only the last 5 most recent searches
            while (tempList.Count > 5)
                tempList.RemoveAt(tempList.Count - 1);

            // Replace the stack with updated order
            recentSearches = new Stack<string>(tempList.Reverse<string>());
        }

        // ----------------------------
        // Recommendations
        // ----------------------------

        //---------------------------------------------------------------------//
        /// <summary>
        /// Retrieves up to 5 recommended events based on recent searches.
        /// Recommendations prioritize upcoming events and most recent categories.
        /// </summary>
        /// <returns>List of recommended EventClass objects</returns>
        private List<EventClass> GetRecommendedEvents()
        {
            if (recentSearches.Count == 0)
                return new List<EventClass>();

            // Get categories (most recent first)
            var categories = recentSearches.Reverse().Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            // Get upcoming events only
            var upcomingEvents = eventsByDate.Values
                .SelectMany(list => list)
                .Where(ev => ev.Date >= DateTime.Today)
                .OrderBy(ev => ev.Date)
                .ToList();

            var recommended = new List<EventClass>();

            foreach (var category in categories)
            {
                var matches = upcomingEvents
                    .Where(ev => ev.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(ev => ev.Date)
                    .ToList();

                foreach (var ev in matches)
                {
                    if (!recommended.Any(r => r.Name.Equals(ev.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        recommended.Add(ev);
                        if (recommended.Count >= 5)
                            break;
                    }
                }

                if (recommended.Count >= 5)
                    break;
            }

            // Ensure exactly 5 max and sort by nearest date
            return recommended.OrderBy(ev => ev.Date).Take(5).ToList();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Displays recommended events in the ListBox.
        /// Updates Form1's RecommendedEvents collection to persist recommendations.
        /// If no recommendations exist, shows a placeholder message.
        /// </summary>
        private void ShowRecommendations()
        {
            lstRecommendations.Items.Clear();

            var recommended = GetRecommendedEvents();

            // Save to Form1
            if (this.FindForm() is Form1 mainForm)
            {
                mainForm.RecommendedEvents.Clear();
                foreach (var ev in recommended)
                {
                    mainForm.RecommendedEvents.AddLast(ev);
                }
            }

            if (recommended.Count == 0)
            {
                lstRecommendations.Items.Add("No upcoming recommendations available.");
                return;
            }

            foreach (var ev in recommended)
            {
                var item = new ListBoxHelperClass
                {
                    Event = ev,
                    DisplayText = $"{ev.Name} - {ev.Category} ({ev.Date.ToShortDateString()})"
                };
                lstRecommendations.Items.Add(item);
            }
        }

        // ----------------------------
        // Recent Searches Display
        // ----------------------------

        //---------------------------------------------------------------------//
        /// <summary>
        /// Updates the Recent Searches ListBox.
        /// Saves current searches to Form1 for persistence.
        /// </summary>
        private void ShowRecentSearches()
        {
            lstRecentSearches.Items.Clear();

            if (recentSearches.Count == 0)
            {
                lstRecentSearches.Items.Add("No recent searches");
                return;
            }

            // Save to Form1
            if (this.FindForm() is Form1 mainForm)
            {
                mainForm.EventSearchHistory.Clear();
                foreach (var cat in recentSearches.Reverse())
                {
                    mainForm.EventSearchHistory.AddLast(cat);
                }
            }

            // Show most recent first
            foreach (var cat in recentSearches.Reverse())
            {
                lstRecentSearches.Items.Add(cat);
            }
        }

        // ----------------------------
        // Event Selection Handlers
        // ----------------------------

        //---------------------------------------------------------------------//
        /// <summary>
        /// Displays details of the selected event from DataGridView in the RichTextBox.
        /// </summary>
        private void dgvEvents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count > 0)
            {
                var row = dgvEvents.SelectedRows[0];
                string name = row.Cells["Name"].Value.ToString();
                string category = row.Cells["Category"].Value.ToString();
                string date = row.Cells["Date"].Value.ToString();
                string description = row.Cells["Description"].Value.ToString();

                rtbEventDetails.Text =
                    $"📌 Event Details\n" +
                    $"🗓 Name: {name}\n" +
                    $"🏷 Category: {category}\n" +
                    $"📅 Date: {date}\n" +
                    $"📝 Description:\n{description}\n";
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Displays details of the selected recommended event from ListBox.
        /// </summary>
        private void lstRecommendations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRecommendations.SelectedItem is ListBoxHelperClass selectedItem)
            {
                var ev = selectedItem.Event;
                rtbEventDetails.Text =
                    $"📌 Event Details\n" +
                    $"🗓 Name: {ev.Name}\n" +
                    $"🏷 Category: {ev.Category}\n" +
                    $"📅 Date: {ev.Date.ToShortDateString()}\n" +
                    $"📝 Description:\n{ev.Description}\n";
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Resets filters and displays all events.
        /// Keeps recent searches intact.
        /// Clears selections and resets event details placeholder.
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            cboCategory.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddMonths(1); //preferred default range
            DisplayAllEvents();
            ShowRecentSearches();
            rtbEventDetails.Text = "Select an event to see details here.";
            dgvEvents.ClearSelection();
            lstRecommendations.ClearSelected();
        }

    }
}
//---------------------------------------------[...]---------------------------------------------//