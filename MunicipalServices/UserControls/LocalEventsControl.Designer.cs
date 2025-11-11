namespace MunicipalServices.UserControls
{
    partial class LocalEventsControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblDate = new Label();
            btnSearch = new Button();
            dgvEvents = new DataGridView();
            lblRecommendations = new Label();
            lstRecommendations = new ListBox();
            lblRecentSearches = new Label();
            lstRecentSearches = new ListBox();
            rtbEventDetails = new RichTextBox();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            label1 = new Label();
            btnReset = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(398, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Local Events and Announcements";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.ForeColor = Color.White;
            lblCategory.Location = new Point(20, 70);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(68, 19);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category:";
            // 
            // cboCategory
            // 
            cboCategory.BackColor = Color.FromArgb(45, 45, 45);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FlatStyle = FlatStyle.Flat;
            cboCategory.ForeColor = Color.White;
            cboCategory.Location = new Point(95, 68);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(190, 23);
            cboCategory.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10F);
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(354, 70);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(41, 19);
            lblDate.TabIndex = 4;
            lblDate.Text = "Start:";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 120, 215);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(175, 114);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 39);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvEvents
            // 
            dgvEvents.BackgroundColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvEvents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvEvents.DefaultCellStyle = dataGridViewCellStyle2;
            dgvEvents.EnableHeadersVisualStyles = false;
            dgvEvents.GridColor = Color.FromArgb(30, 30, 30);
            dgvEvents.Location = new Point(11, 175);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.Size = new Size(418, 158);
            dgvEvents.TabIndex = 9;
            dgvEvents.SelectionChanged += dgvEvents_SelectionChanged;
            // 
            // lblRecommendations
            // 
            lblRecommendations.AutoSize = true;
            lblRecommendations.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecommendations.ForeColor = Color.FromArgb(0, 200, 255);
            lblRecommendations.Location = new Point(17, 336);
            lblRecommendations.Name = "lblRecommendations";
            lblRecommendations.Size = new Size(191, 20);
            lblRecommendations.TabIndex = 10;
            lblRecommendations.Text = "⭐ Recommended for You:";
            // 
            // lstRecommendations
            // 
            lstRecommendations.BackColor = Color.FromArgb(30, 30, 30);
            lstRecommendations.BorderStyle = BorderStyle.None;
            lstRecommendations.ForeColor = Color.White;
            lstRecommendations.ItemHeight = 15;
            lstRecommendations.Location = new Point(11, 370);
            lstRecommendations.Name = "lstRecommendations";
            lstRecommendations.Size = new Size(418, 135);
            lstRecommendations.TabIndex = 11;
            lstRecommendations.SelectedIndexChanged += lstRecommendations_SelectedIndexChanged;
            // 
            // lblRecentSearches
            // 
            lblRecentSearches.AutoSize = true;
            lblRecentSearches.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentSearches.ForeColor = Color.FromArgb(0, 200, 255);
            lblRecentSearches.Location = new Point(466, 336);
            lblRecentSearches.Name = "lblRecentSearches";
            lblRecentSearches.Size = new Size(188, 20);
            lblRecentSearches.TabIndex = 12;
            lblRecentSearches.Text = "🕓 Your Recent Searches:";
            // 
            // lstRecentSearches
            // 
            lstRecentSearches.BackColor = Color.FromArgb(30, 30, 30);
            lstRecentSearches.BorderStyle = BorderStyle.None;
            lstRecentSearches.ForeColor = Color.White;
            lstRecentSearches.ItemHeight = 15;
            lstRecentSearches.Location = new Point(466, 370);
            lstRecentSearches.Name = "lstRecentSearches";
            lstRecentSearches.Size = new Size(174, 135);
            lstRecentSearches.TabIndex = 13;
            // 
            // rtbEventDetails
            // 
            rtbEventDetails.BackColor = Color.FromArgb(30, 30, 30);
            rtbEventDetails.BorderStyle = BorderStyle.None;
            rtbEventDetails.Font = new Font("Segoe UI", 9F);
            rtbEventDetails.ForeColor = Color.WhiteSmoke;
            rtbEventDetails.Location = new Point(447, 175);
            rtbEventDetails.Name = "rtbEventDetails";
            rtbEventDetails.ReadOnly = true;
            rtbEventDetails.Size = new Size(193, 158);
            rtbEventDetails.TabIndex = 14;
            rtbEventDetails.Text = "";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(414, 68);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(226, 23);
            dtpStartDate.TabIndex = 15;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(414, 114);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(226, 23);
            dtpEndDate.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(354, 114);
            label1.Name = "label1";
            label1.Size = new Size(35, 19);
            label1.TabIndex = 17;
            label1.Text = "End:";
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(60, 60, 60);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(49, 122);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(71, 23);
            btnReset.TabIndex = 18;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // LocalEventsControl
            // 
            BackColor = Color.FromArgb(30, 30, 30);
            Controls.Add(btnReset);
            Controls.Add(label1);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(lblTitle);
            Controls.Add(lblCategory);
            Controls.Add(cboCategory);
            Controls.Add(lblDate);
            Controls.Add(btnSearch);
            Controls.Add(dgvEvents);
            Controls.Add(lblRecommendations);
            Controls.Add(lstRecommendations);
            Controls.Add(lblRecentSearches);
            Controls.Add(lstRecentSearches);
            Controls.Add(rtbEventDetails);
            ForeColor = Color.White;
            Name = "LocalEventsControl";
            Size = new Size(693, 522);
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCategory;
        private Label lblDate;
        private ComboBox cboCategory;
        private Button btnSearch;
        private DataGridView dgvEvents;
        private Label lblRecommendations;
        private ListBox lstRecommendations;
        private Label lblRecentSearches;
        private ListBox lstRecentSearches;
        private RichTextBox rtbEventDetails;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label label1;
        private Button btnReset;
    }
}
