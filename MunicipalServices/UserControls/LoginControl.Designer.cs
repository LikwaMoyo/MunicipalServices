namespace MunicipalServices.UserControls
{
    partial class LoginControl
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            lblCategory = new Label();
            label1 = new Label();
            lblTitle = new Label();
            btnConfirmDetails = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(110, 73);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(202, 23);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(110, 123);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(202, 23);
            txtPassword.TabIndex = 1;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.ForeColor = Color.White;
            lblCategory.Location = new Point(23, 73);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(74, 19);
            lblCategory.TabIndex = 3;
            lblCategory.Text = "Username:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(23, 123);
            label1.Name = "label1";
            label1.Size = new Size(70, 19);
            label1.TabIndex = 4;
            label1.Text = "Password:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(154, 13);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(78, 32);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Login";
            // 
            // btnConfirmDetails
            // 
            btnConfirmDetails.BackColor = Color.FromArgb(64, 64, 64);
            btnConfirmDetails.ForeColor = Color.White;
            btnConfirmDetails.Location = new Point(124, 168);
            btnConfirmDetails.Name = "btnConfirmDetails";
            btnConfirmDetails.Size = new Size(155, 29);
            btnConfirmDetails.TabIndex = 6;
            btnConfirmDetails.Text = "Log In";
            btnConfirmDetails.UseVisualStyleBackColor = false;
            btnConfirmDetails.Click += btnLogin_Click;
            // 
            // LoginControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(btnConfirmDetails);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Controls.Add(lblCategory);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            ForeColor = Color.Black;
            Name = "LoginControl";
            Size = new Size(365, 225);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblCategory;
        private Label label1;
        private Label lblTitle;
        private Button btnConfirmDetails;
    }
}
