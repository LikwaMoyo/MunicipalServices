using MunicipalServices.Classes;

namespace MunicipalServices.UserControls
{
    /// <summary>
    /// A user control that provides a login interface for existing users.
    /// It validates credentials using the shared <see cref="UserManager"/> instance.
    /// </summary>
    public partial class LoginControl : UserControl
    {
        /// <summary>
        /// Raised when a user successfully logs in.
        /// </summary>
        public event EventHandler<UserClass>? LoginSuccess;

        /// <summary>
        /// Reference to the user management system for validating credentials.
        /// </summary>
        private readonly UserManager userManager;

        /// <summary>
        /// Creates a new instance of the login control with the given user manager.
        /// </summary>
        /// <param name="userManager">Shared user management instance.</param>
        public LoginControl(UserManager userManager)
        {
            InitializeComponent();
            this.userManager = userManager;
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Manages the login button click event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            TextBox? txtUsername = this.Controls["txtUsername"] as TextBox;
            TextBox? txtPassword = this.Controls["txtPassword"] as TextBox;

            if (txtUsername == null || txtPassword == null)
                return;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.",
                                "Missing Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = userManager.ValidateLogin(username, password);

                if (user != null)
                {
                    // Trigger event to notify parent form
                    LoginSuccess?.Invoke(this, user);
                }
                else
                {
                    MessageBox.Show("Invalid username or password.",
                                    "Login Failed",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
