namespace MunicipalServices.UserControls
{
    partial class RegisterControl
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
            lblTitle = new Label();
            btnCreateAccount = new Button();
            label1 = new Label();
            lblCategory = new Label();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            label2 = new Label();
            txtFirstName = new TextBox();
            lblSurname = new Label();
            txtSurname = new TextBox();
            label3 = new Label();
            txtPhoneNumber = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(75, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(244, 32);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Register an Account";
            // 
            // btnCreateAccount
            // 
            btnCreateAccount.BackColor = Color.FromArgb(64, 64, 64);
            btnCreateAccount.ForeColor = Color.White;
            btnCreateAccount.Location = new Point(138, 351);
            btnCreateAccount.Name = "btnCreateAccount";
            btnCreateAccount.Size = new Size(155, 29);
            btnCreateAccount.TabIndex = 11;
            btnCreateAccount.Text = "Create Account";
            btnCreateAccount.UseVisualStyleBackColor = false;
            btnCreateAccount.Click += btnRegister_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(30, 151);
            label1.Name = "label1";
            label1.Size = new Size(70, 19);
            label1.TabIndex = 10;
            label1.Text = "Password:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.ForeColor = Color.White;
            lblCategory.Location = new Point(30, 102);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(125, 19);
            lblCategory.TabIndex = 9;
            lblCategory.Text = "Type an Username:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(117, 151);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(221, 23);
            txtPassword.TabIndex = 8;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(161, 101);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(177, 23);
            txtUsername.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(30, 202);
            label2.Name = "label2";
            label2.Size = new Size(72, 19);
            label2.TabIndex = 13;
            label2.Text = "Firstname:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(117, 202);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(221, 23);
            txtFirstName.TabIndex = 12;
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Font = new Font("Segoe UI", 10F);
            lblSurname.ForeColor = Color.White;
            lblSurname.Location = new Point(30, 251);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(63, 19);
            lblSurname.TabIndex = 15;
            lblSurname.Text = "Surname";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(117, 251);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(221, 23);
            txtSurname.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(30, 303);
            label3.Name = "label3";
            label3.Size = new Size(73, 19);
            label3.TabIndex = 17;
            label3.Text = "Phone No:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(117, 303);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(221, 23);
            txtPhoneNumber.TabIndex = 16;
            // 
            // RegisterControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(label3);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblSurname);
            Controls.Add(txtSurname);
            Controls.Add(label2);
            Controls.Add(txtFirstName);
            Controls.Add(btnCreateAccount);
            Controls.Add(label1);
            Controls.Add(lblCategory);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblTitle);
            Name = "RegisterControl";
            Size = new Size(402, 450);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnCreateAccount;
        private Label label1;
        private Label lblCategory;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label label2;
        private TextBox txtFirstName;
        private Label lblSurname;
        private TextBox txtSurname;
        private Label label3;
        private TextBox txtPhoneNumber;
    }
}
