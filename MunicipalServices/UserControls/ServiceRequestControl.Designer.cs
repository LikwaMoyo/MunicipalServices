namespace MunicipalServices.UserControls
{
    partial class ServiceRequestControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tblMain = new TableLayoutPanel();
            lblSearch = new Label();
            lblStatusHeader = new Label();
            flowLegend = new FlowLayoutPanel();
            lblInProgressLegend = new Label();
            lblPendingLegend = new Label();
            lblCompletedLegend = new Label();
            txtSearchID = new TextBox();
            dgvServiceRequests = new DataGridView();
            pnlGraph = new Panel();
            statusChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblFilter = new Label();
            cmbStatusFilter = new ComboBox();
            lblStatus = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartDate = new Label();
            ProgressChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnSearch = new Button();
            btnRefresh = new Button();
            lblRequestID = new Label();
            lblRequestDescription = new Label();
            tblMain.SuspendLayout();
            flowLegend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServiceRequests).BeginInit();
            pnlGraph.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)statusChart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ProgressChart).BeginInit();
            SuspendLayout();
            // 
            // tblMain
            // 
            tblMain.BackColor = Color.FromArgb(30, 30, 30);
            tblMain.ColumnCount = 3;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84.56014F));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.4398565F));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380F));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblMain.Controls.Add(lblSearch, 0, 0);
            tblMain.Controls.Add(lblStatusHeader, 2, 0);
            tblMain.Controls.Add(flowLegend, 2, 2);
            tblMain.Controls.Add(txtSearchID, 0, 1);
            tblMain.Controls.Add(dgvServiceRequests, 0, 3);
            tblMain.Controls.Add(pnlGraph, 3, 3);
            tblMain.Controls.Add(lblFilter, 2, 4);
            tblMain.Controls.Add(cmbStatusFilter, 2, 5);
            tblMain.Controls.Add(lblStatus, 1, 5);
            tblMain.Controls.Add(dtpStartDate, 2, 6);
            tblMain.Controls.Add(lblStartDate, 1, 6);
            tblMain.Controls.Add(ProgressChart, 2, 1);
            tblMain.Controls.Add(btnSearch, 0, 2);
            tblMain.Controls.Add(btnRefresh, 0, 4);
            tblMain.Controls.Add(lblRequestID, 0, 5);
            tblMain.Controls.Add(lblRequestDescription, 0, 6);
            tblMain.Dock = DockStyle.Left;
            tblMain.ForeColor = Color.Black;
            tblMain.Location = new Point(0, 0);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 10;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 23.015873F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 76.98412F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 275F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tblMain.Size = new Size(850, 561);
            tblMain.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Dock = DockStyle.Bottom;
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.White;
            lblSearch.Location = new Point(3, 8);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(391, 21);
            lblSearch.TabIndex = 3;
            lblSearch.Text = "Search";
            // 
            // lblStatusHeader
            // 
            lblStatusHeader.AutoSize = true;
            lblStatusHeader.Dock = DockStyle.Bottom;
            lblStatusHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusHeader.ForeColor = Color.White;
            lblStatusHeader.Location = new Point(472, 8);
            lblStatusHeader.Name = "lblStatusHeader";
            lblStatusHeader.Size = new Size(375, 21);
            lblStatusHeader.TabIndex = 0;
            lblStatusHeader.Text = "Status Over Time";
            // 
            // flowLegend
            // 
            flowLegend.Controls.Add(lblInProgressLegend);
            flowLegend.Controls.Add(lblPendingLegend);
            flowLegend.Controls.Add(lblCompletedLegend);
            flowLegend.Dock = DockStyle.Fill;
            flowLegend.Location = new Point(472, 129);
            flowLegend.Name = "flowLegend";
            flowLegend.Size = new Size(375, 26);
            flowLegend.TabIndex = 2;
            // 
            // lblInProgressLegend
            // 
            lblInProgressLegend.AutoSize = true;
            lblInProgressLegend.BackColor = Color.Transparent;
            lblInProgressLegend.Dock = DockStyle.Left;
            lblInProgressLegend.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInProgressLegend.ForeColor = Color.Red;
            lblInProgressLegend.Location = new Point(3, 0);
            lblInProgressLegend.Name = "lblInProgressLegend";
            lblInProgressLegend.Size = new Size(68, 15);
            lblInProgressLegend.TabIndex = 1;
            lblInProgressLegend.Text = "Completed";
            // 
            // lblPendingLegend
            // 
            lblPendingLegend.AutoSize = true;
            lblPendingLegend.Dock = DockStyle.Left;
            lblPendingLegend.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingLegend.ForeColor = Color.RoyalBlue;
            lblPendingLegend.Location = new Point(77, 0);
            lblPendingLegend.Name = "lblPendingLegend";
            lblPendingLegend.Size = new Size(52, 15);
            lblPendingLegend.TabIndex = 0;
            lblPendingLegend.Text = "Pending";
            // 
            // lblCompletedLegend
            // 
            lblCompletedLegend.AutoSize = true;
            lblCompletedLegend.Dock = DockStyle.Left;
            lblCompletedLegend.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedLegend.ForeColor = Color.FromArgb(255, 128, 0);
            lblCompletedLegend.Location = new Point(135, 0);
            lblCompletedLegend.Name = "lblCompletedLegend";
            lblCompletedLegend.Size = new Size(69, 15);
            lblCompletedLegend.TabIndex = 2;
            lblCompletedLegend.Text = "In Progress";
            // 
            // txtSearchID
            // 
            txtSearchID.Location = new Point(3, 32);
            txtSearchID.Name = "txtSearchID";
            txtSearchID.PlaceholderText = "Enter Request ID";
            txtSearchID.Size = new Size(204, 23);
            txtSearchID.TabIndex = 4;
            // 
            // dgvServiceRequests
            // 
            dgvServiceRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServiceRequests.Dock = DockStyle.Fill;
            dgvServiceRequests.Location = new Point(3, 161);
            dgvServiceRequests.Name = "dgvServiceRequests";
            dgvServiceRequests.Size = new Size(391, 269);
            dgvServiceRequests.TabIndex = 6;
            dgvServiceRequests.CellClick += dgvServiceRequests_CellClick;
            // 
            // pnlGraph
            // 
            pnlGraph.BorderStyle = BorderStyle.FixedSingle;
            pnlGraph.Controls.Add(statusChart);
            pnlGraph.Dock = DockStyle.Fill;
            pnlGraph.Location = new Point(472, 161);
            pnlGraph.Name = "pnlGraph";
            pnlGraph.Size = new Size(375, 269);
            pnlGraph.TabIndex = 7;
            // 
            // statusChart
            // 
            chartArea1.Name = "ChartArea1";
            statusChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            statusChart.Legends.Add(legend1);
            statusChart.Location = new Point(-1, -1);
            statusChart.Name = "statusChart";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            statusChart.Series.Add(series1);
            statusChart.Size = new Size(371, 264);
            statusChart.TabIndex = 0;
            statusChart.Text = "chart1";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFilter.ForeColor = Color.White;
            lblFilter.Location = new Point(472, 433);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(49, 21);
            lblFilter.TabIndex = 8;
            lblFilter.Text = "Filter";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Pending", "In Progress", "Completed" });
            cmbStatusFilter.Location = new Point(472, 470);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(200, 23);
            cmbStatusFilter.TabIndex = 9;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Dock = DockStyle.Right;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(424, 467);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 32);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(472, 502);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(200, 23);
            dtpStartDate.TabIndex = 11;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Dock = DockStyle.Right;
            lblStartDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartDate.ForeColor = Color.White;
            lblStartDate.Location = new Point(401, 499);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(65, 38);
            lblStartDate.TabIndex = 12;
            lblStartDate.Text = "Start Date";
            // 
            // ProgressChart
            // 
            chartArea2.Name = "ChartArea1";
            ProgressChart.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            ProgressChart.Legends.Add(legend2);
            ProgressChart.Location = new Point(472, 32);
            ProgressChart.Name = "ProgressChart";
            series2.ChartArea = "ChartArea1";
            series2.Color = Color.Transparent;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            ProgressChart.Series.Add(series2);
            ProgressChart.Size = new Size(371, 91);
            ProgressChart.TabIndex = 15;
            ProgressChart.Text = "chart1";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 120, 215);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Dock = DockStyle.Left;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(3, 129);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(204, 26);
            btnSearch.TabIndex = 16;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(60, 60, 60);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(190, 436);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(204, 28);
            btnRefresh.TabIndex = 17;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblRequestID
            // 
            lblRequestID.AutoSize = true;
            lblRequestID.Font = new Font("Segoe UI", 10F);
            lblRequestID.ForeColor = Color.White;
            lblRequestID.Location = new Point(3, 467);
            lblRequestID.Name = "lblRequestID";
            lblRequestID.Size = new Size(26, 19);
            lblRequestID.TabIndex = 18;
            lblRequestID.Text = "ID:";
            // 
            // lblRequestDescription
            // 
            lblRequestDescription.AutoSize = true;
            lblRequestDescription.Font = new Font("Segoe UI", 10F);
            lblRequestDescription.ForeColor = Color.White;
            lblRequestDescription.Location = new Point(3, 499);
            lblRequestDescription.Name = "lblRequestDescription";
            lblRequestDescription.Size = new Size(18, 19);
            lblRequestDescription.TabIndex = 19;
            lblRequestDescription.Text = "...";
            // 
            // ServiceRequestControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblMain);
            Name = "ServiceRequestControl";
            Size = new Size(850, 561);
            tblMain.ResumeLayout(false);
            tblMain.PerformLayout();
            flowLegend.ResumeLayout(false);
            flowLegend.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServiceRequests).EndInit();
            pnlGraph.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)statusChart).EndInit();
            ((System.ComponentModel.ISupportInitialize)ProgressChart).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblMain;
        private Label lblStatusHeader;
        private FlowLayoutPanel flowLegend;
        private Label lblPendingLegend;
        private Label lblInProgressLegend;
        private Label lblSearch;
        private Label lblCompletedLegend;
        private TextBox txtSearchID;
        private DataGridView dgvServiceRequests;
        private Panel pnlGraph;
        private Label lblFilter;
        private ComboBox cmbStatusFilter;
        private Label lblStatus;
        private DateTimePicker dtpStartDate;
        private Label lblStartDate;
        private System.Windows.Forms.DataVisualization.Charting.Chart statusChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart ProgressChart;
        private Button btnSearch;
        private Button btnRefresh;
        private Label lblRequestID;
        private Label lblRequestDescription;
    }
}
