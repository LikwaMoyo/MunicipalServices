namespace MunicipalServices.UserControls
{
    partial class ReportIssueControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtLocation = new TextBox();
            cbCategory = new ComboBox();
            label2 = new Label();
            rtxtDescription = new RichTextBox();
            label3 = new Label();
            btnUpload = new Button();
            label4 = new Label();
            pgBar = new ProgressBar();
            lblTitle = new Label();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.Gainsboro;
            label1.Location = new Point(31, 54);
            label1.Name = "label1";
            label1.Size = new Size(199, 19);
            label1.TabIndex = 18;
            label1.Text = "Location (more than 3 letters):";
            // 
            // txtLocation
            // 
            txtLocation.BackColor = Color.FromArgb(45, 45, 48);
            txtLocation.BorderStyle = BorderStyle.FixedSingle;
            txtLocation.ForeColor = Color.White;
            txtLocation.Location = new Point(31, 81);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(200, 23);
            txtLocation.TabIndex = 1;
            txtLocation.TextChanged += txtLocation_TextChanged;
            // 
            // cbCategory
            // 
            cbCategory.BackColor = Color.FromArgb(45, 45, 48);
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.FlatStyle = FlatStyle.Flat;
            cbCategory.ForeColor = Color.White;
            cbCategory.Items.AddRange(new object[] { "Water Issue", "Electricity Issue", "Plumbing Issue", "Public Notice Issue", "Other" });
            cbCategory.Location = new Point(31, 141);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(200, 23);
            cbCategory.TabIndex = 2;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.Gainsboro;
            label2.Location = new Point(31, 119);
            label2.Name = "label2";
            label2.Size = new Size(154, 19);
            label2.TabIndex = 17;
            label2.Text = "Category (choose one):";
            // 
            // rtxtDescription
            // 
            rtxtDescription.BackColor = Color.FromArgb(45, 45, 48);
            rtxtDescription.BorderStyle = BorderStyle.FixedSingle;
            rtxtDescription.ForeColor = Color.White;
            rtxtDescription.Location = new Point(31, 201);
            rtxtDescription.Name = "rtxtDescription";
            rtxtDescription.Size = new Size(264, 96);
            rtxtDescription.TabIndex = 4;
            rtxtDescription.Text = "";
            rtxtDescription.TextChanged += rtxtDescription_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.ForeColor = Color.Gainsboro;
            label3.Location = new Point(31, 179);
            label3.Name = "label3";
            label3.Size = new Size(229, 19);
            label3.TabIndex = 16;
            label3.Text = "Description (at least 10 characters):";
            // 
            // btnUpload
            // 
            btnUpload.BackColor = Color.FromArgb(60, 60, 60);
            btnUpload.FlatAppearance.BorderColor = Color.DimGray;
            btnUpload.FlatStyle = FlatStyle.Flat;
            btnUpload.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpload.ForeColor = Color.White;
            btnUpload.Location = new Point(210, 305);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(85, 30);
            btnUpload.TabIndex = 6;
            btnUpload.Text = "Upload";
            btnUpload.UseVisualStyleBackColor = false;
            btnUpload.Click += btnUpload_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.ForeColor = Color.Gainsboro;
            label4.Location = new Point(31, 307);
            label4.Name = "label4";
            label4.Size = new Size(180, 19);
            label4.TabIndex = 15;
            label4.Text = "Upload Any Doc (optional):";
            // 
            // pgBar
            // 
            pgBar.BackColor = Color.FromArgb(40, 40, 40);
            pgBar.ForeColor = Color.LimeGreen;
            pgBar.Location = new Point(31, 353);
            pgBar.Name = "pgBar";
            pgBar.Size = new Size(255, 23);
            pgBar.Style = ProgressBarStyle.Continuous;
            pgBar.TabIndex = 14;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(31, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(139, 28);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "Report Issues";
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(0, 120, 215);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(31, 392);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(110, 39);
            btnSubmit.TabIndex = 19;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // ReportIssueControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            Controls.Add(btnSubmit);
            Controls.Add(lblTitle);
            Controls.Add(pgBar);
            Controls.Add(label4);
            Controls.Add(btnUpload);
            Controls.Add(label3);
            Controls.Add(rtxtDescription);
            Controls.Add(label2);
            Controls.Add(cbCategory);
            Controls.Add(txtLocation);
            Controls.Add(label1);
            Name = "ReportIssueControl";
            Size = new Size(324, 487);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtLocation;
        private ComboBox cbCategory;
        private Label label2;
        private RichTextBox rtxtDescription;
        private Label label3;
        private Button btnUpload;
        private Label label4;
        private ProgressBar pgBar;
        private Label lblTitle;
        private Button btnSubmit;
    }
} 
