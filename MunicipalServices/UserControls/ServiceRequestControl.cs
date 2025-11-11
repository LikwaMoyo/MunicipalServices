using MunicipalServices.Classes.ModelClasses;
using MunicipalServices.Classes.ServiceRequest;
using System.Windows.Forms.DataVisualization.Charting;

namespace MunicipalServices.UserControls
{
    public partial class ServiceRequestControl : UserControl
    {
        /// <summary>
        /// Store the list of all service requests retrieved from the repository.
        /// Using List<T> because it provides fast enumeration and simple LINQ filtering.
        /// </summary>
        private List<ServiceRequest> _serviceRequests;

        /// <summary>
        /// AVL Tree to manage service requests in sorted order (by ID).
        /// AVL Trees are self-balancing binary search trees, ensuring O(log n) insertion, search, and traversal.
        /// Using an AVL tree here allows quick searching by ID while maintaining ordered data for display.
        /// </summary>
        private AVLTree<ServiceRequest> serviceRequestTree = new AVLTree<ServiceRequest>();

        //---------------------------------------------------------------------//
        /// <summary>
        /// Default constructor for ServiceRequestControl
        /// Sets up event handlers and initializes charts and controls.
        /// </summary>
        public ServiceRequestControl()
        {
            InitializeComponent();

            // Event handlers for status filter and date filter
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            dtpStartDate.ValueChanged += dtpStartDate_ValueChanged;

            // Initialize the pie chart for status distribution
            ServiceRequestControl_Load(this, EventArgs.Empty);
            InitializeChart();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to initialize the status chart (pie chart)
        /// Pie chart shows each status proportionally as in a “slice of a pie”.
        /// </summary>
        private void InitializeChart()
        {
            statusChart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke
            };

            // ChartArea is required to hold series and axes settings
            ChartArea chartArea = new ChartArea("MainArea");
            chartArea.BackColor = Color.White;
            statusChart.ChartAreas.Add(chartArea);

            // Series represents the data points in the chart
            Series series = new Series("StatusSeries")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            statusChart.Series.Add(series);

            pnlGraph.Controls.Clear();
            pnlGraph.Controls.Add(statusChart);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to update the status pie chart based on current filtered requests
        /// Counts Pending, In Progress, Completed requests and adds them to the chart.
        /// </summary>
        /// <param name="requests"></param>
        private void UpdateChart(List<ServiceRequest> requests)
        {
            // Initialize chart if not yet created
            if (statusChart == null || statusChart.Series.Count == 0)
                InitializeChart();

            // Get the series safely
            Series series = statusChart.Series.FirstOrDefault(s => s.Name == "StatusSeries");

            // Extra safety: create series if missin
            if (series == null)
            {
                series = new Series("StatusSeries")
                {
                    ChartType = SeriesChartType.Pie,
                    IsValueShownAsLabel = true
                };
                statusChart.Series.Add(series);
            }

            // Clear previous points before updating
            series.Points.Clear();

            // Count each status
            int pending = requests.Count(r => r.Status == "Pending");
            int inProgress = requests.Count(r => r.Status == "In Progress");
            int completed = requests.Count(r => r.Status == "Completed");

            // Add points to pie chart
            series.Points.AddXY("Pending", pending);
            series.Points.AddXY("In Progress", inProgress);
            series.Points.AddXY("Completed", completed);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Load all service requests into the AVL tree and display in DataGridView
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ServiceRequestControl_Load(object sender, EventArgs e)
        {
            _serviceRequests = ServiceRequestRepository.GetAllRequests();

            // Populate AVL tree
            // AVL ensures quick search by ID and keeps data sorted for display
            serviceRequestTree = new AVLTree<ServiceRequest>();
            foreach (var req in _serviceRequests)
                serviceRequestTree.Insert(req);

            // Display all requests in DataGridView sorted by ID
            dgvServiceRequests.DataSource = serviceRequestTree.InOrderTraversal();

            UpdateChart(serviceRequestTree.InOrderTraversal());
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Button click event to search service requests by ID
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchID.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                dgvServiceRequests.DataSource = _serviceRequests;
                return;
            }

            if (int.TryParse(searchText, out int searchID))
            {
                // Search in AVL tree
                ServiceRequest searchNode = new ServiceRequest { ID = searchID };
                var result = serviceRequestTree.Search(searchNode);
                dgvServiceRequests.DataSource = result != null
                    ? new List<ServiceRequest> { result }
                    : new List<ServiceRequest>();
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Button click event to refresh and clear search/filter
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchID.Clear();
            cmbStatusFilter.SelectedIndex = 0;           
            dtpStartDate.Value = new DateTime(2024, 1, 1);// Set the DateTimePicker to start at January 1st, 2024
            dgvServiceRequests.DataSource = serviceRequestTree.InOrderTraversal();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to update the progress bar based on request statuses
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to apply filters based on status and date
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dtpStartDate_ValueChanged(object sender, EventArgs e)
        {
            ApplyFilters();
            progressBarManager();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Updates the overall service request progress chart.
        /// Now shows only completed requests.
        /// </summary>
        private void UpdateProgressChart(List<ServiceRequest> requests)
        {
            // Safety check
            if (requests == null || requests.Count == 0)
            {
                ProgressChart.Series.Clear();
                ProgressChart.Titles.Clear();
                ProgressChart.ChartAreas.Clear();
                return;
            }

            // Count only completed
            int completed = requests.Count(r => r.Status == "Completed");
            int total = requests.Count;

            // Clear existing chart setup
            ProgressChart.Series.Clear();
            ProgressChart.ChartAreas.Clear();
            ProgressChart.Titles.Clear();
            ProgressChart.Legends.Clear();

            // Chart area configuration
            var chartArea = new ChartArea("MainArea")
            {
                BackColor = Color.WhiteSmoke
            };
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisY.MajorGrid.Enabled = false;
            chartArea.AxisX.LabelStyle.Enabled = false;
            chartArea.AxisY.LabelStyle.Enabled = false;
            chartArea.AxisY.Maximum = 100;
            ProgressChart.ChartAreas.Add(chartArea);

            // Series setup for stacked bar
            var series = new Series("Progress")
            {
                ChartType = SeriesChartType.StackedBar,
                IsValueShownAsLabel = false, // hide numeric labels
                ["PointWidth"] = "0.5"
            };

            series.IsVisibleInLegend = false;
            ProgressChart.Series.Add(series);

            // Add a single bar showing Completed % only
            string barLabel = "Service Requests";
            series.Points.AddXY(barLabel, (completed * 100.0) / total);

            // --- Colors ---
            series.Points[0].Color = Color.Red;

            // --- Legend ---
            var legend = new Legend("Legend")
            {
                Docking = Docking.Bottom,
                Font = new Font("Segoe UI", 9)
            };
            ProgressChart.Legends.Add(legend);

            series.Points[0].LegendText = $"Completed ({Math.Round((completed * 100.0) / total, 1)}%)";

            ProgressChart.Update();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Applies filtering by status and date using LINQ
        /// Filters are applied to the AVL tree traversal to maintain ordering
        /// </summary>
        private void ApplyFilters()
        {
            string selectedStatus = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
            DateTime selectedDate = dtpStartDate.Value.Date;

            // Get all requests in sorted order (in-order traversal of AVL tree)
            var allRequests = serviceRequestTree.InOrderTraversal();
            var filtered = allRequests;

            // Apply status filter if not "All"
            if (selectedStatus != "All")
                filtered = filtered.Where(r => r.Status == selectedStatus).ToList();

            // Date filter
            filtered = filtered.Where(r => r.DateSubmitted.Date >= selectedDate).ToList();

            dgvServiceRequests.DataSource = filtered;

            UpdateChart(filtered);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Updates the progress bar based on date filter only
        /// </summary>
        private void progressBarManager()
        {
            DateTime selectedDate = dtpStartDate.Value.Date;
            var allRequests = serviceRequestTree.InOrderTraversal();
            var filtered = allRequests;

            // Date filter
            filtered = filtered.Where(r => r.DateSubmitted.Date >= selectedDate).ToList();

            dgvServiceRequests.DataSource = filtered;

            // Update progress chart
            UpdateProgressChart(filtered);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Display selected service request details in labels when DataGridView row is clicked
        /// Shows ID, Status, Date, and Description
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvServiceRequests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvServiceRequests.Rows.Count)
                return;

            var selectedRow = dgvServiceRequests.Rows[e.RowIndex].DataBoundItem as ServiceRequest;

            if (selectedRow != null)
            {
                lblRequestID.Text = $"ID: {selectedRow.ID}      Status: {selectedRow.Status}      Date: {selectedRow.DateSubmitted.ToString("dd MMM yyyy")}";
                lblRequestDescription.Text = $"Description: {selectedRow.Description}";
            }
        }

    }
}
//---------------------------------------------[...]---------------------------------------------//