namespace MunicipalServices
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnIssueControl = new Button();
            pnlMenuLeft = new Panel();
            btnLogOut = new Button();
            label1 = new Label();
            lblTitle = new Label();
            btnRegister = new Button();
            btnLogin = new Button();
            btnServiceStatus = new Button();
            btnLocalEvents = new Button();
            pnlNoticeBoard = new Panel();
            lblNoticeHeader = new Label();
            txtNoticeBoard = new TextBox();
            pnlMenu = new Panel();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            pnlMenuBottom2 = new Panel();
            pnlMenuLeft.SuspendLayout();
            pnlNoticeBoard.SuspendLayout();
            pnlMenu.SuspendLayout();
            pnlMenuBottom2.SuspendLayout();
            SuspendLayout();
            // 
            // btnIssueControl
            // 
            btnIssueControl.BackColor = Color.FromArgb(45, 45, 48);
            btnIssueControl.Font = new Font("Arial Narrow", 12F, FontStyle.Bold);
            btnIssueControl.ForeColor = Color.White;
            btnIssueControl.Location = new Point(12, 240);
            btnIssueControl.Name = "btnIssueControl";
            btnIssueControl.Size = new Size(194, 57);
            btnIssueControl.TabIndex = 0;
            btnIssueControl.Text = "Report an Issue";
            btnIssueControl.UseVisualStyleBackColor = false;
            btnIssueControl.Click += btnReportIssue_Click;
            // 
            // pnlMenuLeft
            // 
            pnlMenuLeft.BackColor = Color.FromArgb(30, 30, 30);
            pnlMenuLeft.Controls.Add(btnLogOut);
            pnlMenuLeft.Controls.Add(label1);
            pnlMenuLeft.Controls.Add(lblTitle);
            pnlMenuLeft.Controls.Add(btnRegister);
            pnlMenuLeft.Controls.Add(btnLogin);
            pnlMenuLeft.Controls.Add(btnServiceStatus);
            pnlMenuLeft.Controls.Add(btnLocalEvents);
            pnlMenuLeft.Controls.Add(btnIssueControl);
            pnlMenuLeft.Dock = DockStyle.Left;
            pnlMenuLeft.Location = new Point(0, 0);
            pnlMenuLeft.Name = "pnlMenuLeft";
            pnlMenuLeft.Size = new Size(220, 618);
            pnlMenuLeft.TabIndex = 0;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.FromArgb(64, 64, 64);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.Location = new Point(67, 110);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(87, 29);
            btnLogOut.TabIndex = 12;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(35, 202);
            label1.Name = "label1";
            label1.Size = new Size(149, 21);
            label1.TabIndex = 10;
            label1.Text = "Click on an option";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(62, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(98, 30);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "Account";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(64, 64, 64);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(121, 66);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(87, 29);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(64, 64, 64);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(12, 66);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(87, 29);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnServiceStatus
            // 
            btnServiceStatus.BackColor = Color.FromArgb(45, 45, 48);
            btnServiceStatus.Font = new Font("Arial Narrow", 11F, FontStyle.Bold);
            btnServiceStatus.ForeColor = Color.White;
            btnServiceStatus.Location = new Point(12, 423);
            btnServiceStatus.Name = "btnServiceStatus";
            btnServiceStatus.Size = new Size(194, 57);
            btnServiceStatus.TabIndex = 2;
            btnServiceStatus.Text = "Service Request Status";
            btnServiceStatus.UseVisualStyleBackColor = false;
            btnServiceStatus.Click += btnServiceStatus_Click;
            // 
            // btnLocalEvents
            // 
            btnLocalEvents.BackColor = Color.FromArgb(45, 45, 48);
            btnLocalEvents.Font = new Font("Arial Narrow", 11F, FontStyle.Bold);
            btnLocalEvents.ForeColor = Color.White;
            btnLocalEvents.Location = new Point(12, 331);
            btnLocalEvents.Name = "btnLocalEvents";
            btnLocalEvents.Size = new Size(194, 57);
            btnLocalEvents.TabIndex = 1;
            btnLocalEvents.Text = "Local Events and Announcements";
            btnLocalEvents.UseVisualStyleBackColor = false;
            btnLocalEvents.Click += btnLocalEvents_Click;
            // 
            // pnlNoticeBoard
            // 
            pnlNoticeBoard.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlNoticeBoard.BackColor = Color.FromArgb(32, 32, 32);
            pnlNoticeBoard.Controls.Add(lblNoticeHeader);
            pnlNoticeBoard.Controls.Add(txtNoticeBoard);
            pnlNoticeBoard.Location = new Point(9, 0);
            pnlNoticeBoard.Name = "pnlNoticeBoard";
            pnlNoticeBoard.Size = new Size(741, 122);
            pnlNoticeBoard.TabIndex = 2;
            // 
            // lblNoticeHeader
            // 
            lblNoticeHeader.BackColor = Color.FromArgb(0, 122, 204);
            lblNoticeHeader.Dock = DockStyle.Top;
            lblNoticeHeader.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblNoticeHeader.ForeColor = Color.White;
            lblNoticeHeader.Location = new Point(0, 0);
            lblNoticeHeader.Name = "lblNoticeHeader";
            lblNoticeHeader.Size = new Size(741, 45);
            lblNoticeHeader.TabIndex = 0;
            lblNoticeHeader.Text = "   Municipal Notice Board";
            lblNoticeHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNoticeBoard
            // 
            txtNoticeBoard.BackColor = Color.FromArgb(45, 45, 48);
            txtNoticeBoard.BorderStyle = BorderStyle.None;
            txtNoticeBoard.Font = new Font("Calibri", 11F);
            txtNoticeBoard.ForeColor = Color.White;
            txtNoticeBoard.Location = new Point(0, 48);
            txtNoticeBoard.Multiline = true;
            txtNoticeBoard.Name = "txtNoticeBoard";
            txtNoticeBoard.ReadOnly = true;
            txtNoticeBoard.ScrollBars = ScrollBars.Vertical;
            txtNoticeBoard.Size = new Size(738, 57);
            txtNoticeBoard.TabIndex = 1;
            txtNoticeBoard.Text = "📢 Water outage scheduled on 30th Sept, 9AM - 3PM.\r\n\U0001f9f9 Community clean-up event this Saturday at 8AM.\r\n🏛️ Municipal office closed on 1st Oct for public holiday.";
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(37, 37, 38);
            pnlMenu.BackgroundImage = (Image)resources.GetObject("pnlMenu.BackgroundImage");
            pnlMenu.BackgroundImageLayout = ImageLayout.Stretch;
            pnlMenu.Controls.Add(textBox2);
            pnlMenu.Controls.Add(textBox1);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic);
            pnlMenu.Location = new Point(220, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(759, 510);
            pnlMenu.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Arial Narrow", 8.25F, FontStyle.Italic);
            textBox2.Location = new Point(139, 221);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(104, 20);
            textBox2.TabIndex = 1;
            textBox2.Text = "“Your City, Your Voice”";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Arial Narrow", 12F, FontStyle.Bold | FontStyle.Italic);
            textBox1.Location = new Point(6, 197);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(367, 26);
            textBox1.TabIndex = 0;
            textBox1.Text = "WELCOME TO THE MUNICIPAL SERVICE PORTAL";
            // 
            // pnlMenuBottom2
            // 
            pnlMenuBottom2.BackColor = Color.FromArgb(30, 30, 30);
            pnlMenuBottom2.Controls.Add(pnlNoticeBoard);
            pnlMenuBottom2.Dock = DockStyle.Bottom;
            pnlMenuBottom2.Location = new Point(220, 510);
            pnlMenuBottom2.Name = "pnlMenuBottom2";
            pnlMenuBottom2.Size = new Size(759, 108);
            pnlMenuBottom2.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(979, 618);
            Controls.Add(pnlMenu);
            Controls.Add(pnlMenuBottom2);
            Controls.Add(pnlMenuLeft);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            Text = "Municipal Services Portal";
            pnlMenuLeft.ResumeLayout(false);
            pnlMenuLeft.PerformLayout();
            pnlNoticeBoard.ResumeLayout(false);
            pnlNoticeBoard.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            pnlMenuBottom2.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnIssueControl;
        private System.Windows.Forms.Panel pnlMenuLeft;
        private System.Windows.Forms.Button btnServiceStatus;
        private System.Windows.Forms.Button btnLocalEvents;
        private System.Windows.Forms.Panel pnlNoticeBoard;
        private System.Windows.Forms.TextBox txtNoticeBoard;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlMenuBottom2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private Label lblNoticeHeader;
        private Button btnRegister;
        private Button btnLogin;
        private Label label1;
        private Label lblTitle;
        private Button btnLogOut;
    }
}
