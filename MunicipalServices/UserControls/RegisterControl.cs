using MunicipalServices.Classes;

namespace MunicipalServices.UserControls
{
    public partial class RegisterControl : UserControl
    {
        /// <summary>
        /// Reference to the UserManager to handle registration.
        /// </summary>
        private readonly UserManager userManager;

        /// <summary>
        /// Event triggered when registration is successful.
        /// </summary>
        public event EventHandler<UserClass> RegisterSuccess;

        //---------------------------------------------------------------------//
        /// <summary>
        /// Default constructor
        /// </summary>
        public RegisterControl(UserManager manager)
        {
            InitializeComponent();
            userManager = manager ?? throw new ArgumentNullException(nameof(manager));
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Handles the Register button click event.
        /// Validates input and registers the user.
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string firstName = txtFirstName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string phoneNumber = txtPhoneNumber.Text.Trim();

            // Validate fields
            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(firstName) ||
                string.IsNullOrEmpty(surname) ||
                string.IsNullOrEmpty(phoneNumber))
            {
                MessageBox.Show("Please fill in all fields.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Register the user
            bool success = userManager.RegisterUser(username, password, firstName, surname, phoneNumber);
            if (success)
            {
                MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Trigger event to notify parent form
                RegisterSuccess?.Invoke(this, new UserClass(username, firstName, surname, phoneNumber));

                ClearFields();
            }
            else
            {
                MessageBox.Show("Username already exists. Please choose a different username.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Clears all input fields after successful registration
        /// </summary>
        private void ClearFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtFirstName.Clear();
            txtSurname.Clear();
            txtPhoneNumber.Clear();
        }
    }
}
