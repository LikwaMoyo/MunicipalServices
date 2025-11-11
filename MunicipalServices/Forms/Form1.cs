using MunicipalServices.Classes;
using MunicipalServices.UserControls;

namespace MunicipalServices
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// Represents a linked list containing all reported issues within the system.
        /// </summary>
        /// <remarks>
        /// This collection is dynamically updated whenever a user submits a new issue
        /// through the <see cref="ReportIssueControl"/>. Using a <see cref="LinkedList{T}"/>
        /// provides efficient insertion and removal without reindexing.
        /// </remarks>
        private LinkedList<IssueClass> issues_ = new LinkedList<IssueClass>();

        /// <summary>
        /// Maintains a record of recent event search queries performed by the user.
        /// </summary>
        /// <remarks>
        /// Used primarily to populate search history or provide personalized event
        /// recommendations in the <see cref="LocalEventsControl"/>.
        /// </remarks>
        public LinkedList<string> EventSearchHistory { get; private set; } = new LinkedList<string>();

        /// <summary>
        /// Holds a list of event recommendations generated for the user.
        /// </summary>
        /// <remarks>
        /// These events are displayed in the local events section of the application,
        /// helping users discover relevant community activities.
        /// </remarks>
        public LinkedList<EventClass> RecommendedEvents { get; private set; } = new LinkedList<EventClass>();

        //---------------------------------------------------------------------//
        //                         USER MANAGEMENT
        //---------------------------------------------------------------------//

        /// <summary>
        /// Manages user registration and login operations.
        /// </summary>
        private readonly UserManager userManager = new UserManager();

        /// <summary>
        /// The currently logged-in user (null if no one is logged in).
        /// </summary>
        private UserClass? currentUser = null;

        //-----------------------------------------------------//
        /// <summary>
        /// Initializes the main form and prepares the default UI layout.
        /// </summary>
        /// <remarks>
        public Form1()
        {
            InitializeComponent();
            ShowLoginScreen();
            UserAuthenticationDisableMenu();
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Loads the login control into the main panel.
        /// </summary>
        private void ShowLoginScreen()
        {
            var loginControl = new LoginControl(userManager);
            loginControl.LoginSuccess += OnLoginSuccess;

            pnlMenu.Controls.Clear();
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Controls.Add(loginControl);
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Loads the registration control into the main panel.
        /// </summary>
        private void ShowRegisterScreen()
        {
            var registerControl = new RegisterControl(userManager);
            registerControl.RegisterSuccess += OnRegisterSuccess;

            pnlMenu.Controls.Clear();
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Controls.Add(registerControl);
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Displays the main dashboard after successful login.
        /// </summary>
        private void ShowMainDashboard()
        {
            pnlMenu.Controls.Clear();

            Label welcomeLabel = new Label
            {
                Text = $"Welcome, {currentUser?.FirstName} {currentUser?.Surname}",
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Padding = new Padding(10)
            };

            pnlMenu.Controls.Add(welcomeLabel);
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Handles the <see cref="ReportIssueControl.SubmitIssue"/> event and stores the submitted issue.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="issue">The submitted <see cref="IssueClass"/> instance containing issue details.</param>
        private void OnSubmitIssue(object? sender, IssueClass issue)
        {
            this.issues_.AddLast(issue);
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Loads and displays the <see cref="ReportIssueControl"/> for submitting a new issue.
        /// </summary>
        /// <param name="sender">The Report Issue button that triggered the action.</param>
        /// <param name="e">Event arguments.</param>
        /// <remarks>
        /// The control replaces the current panel contents, allowing users to
        /// input details about a municipal issue and upload a supporting file.
        /// </remarks>
        private void btnReportIssue_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Please log in to access this feature.", "Access Denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var reportIssuesControl = new ReportIssueControl();
            reportIssuesControl.SubmitIssue += OnSubmitIssue;

            pnlMenu.Controls.Clear();
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Controls.Add(reportIssuesControl);
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Loads and displays the <see cref="LocalEventsControl"/> for browsing local events.
        /// </summary>
        /// <param name="sender">The Local Events button that triggered the action.</param>
        /// <param name="e">Event arguments.</param>
        /// <remarks>
        /// This control presents local community events and recommendations.
        /// It replaces the main menu panel contents to show event-related features.
        /// </remarks>
        private void btnLocalEvents_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Please log in to access this feature.", "Access Denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var localEventsControl = new LocalEventsControl();

            pnlMenu.Controls.Clear();
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Controls.Add(localEventsControl);
        }

        //-----------------------------------------------------//
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnServiceStatus_Click(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                MessageBox.Show("Please log in to access this feature.", "Access Denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var serviceRequestControl = new ServiceRequestControl();

            pnlMenu.Controls.Clear();
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Controls.Add(serviceRequestControl);
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Button click handler to load the registration control into the main panel.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            ShowLoginScreen();
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Button click handler to load the registration control.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            ShowRegisterScreen();
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Logs out the currently logged-in user.
        /// </summary>
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (currentUser != null)
            {
                DialogResult confirm = MessageBox.Show(
                    $"Are you sure you want to log out, {currentUser.FirstName}?",
                    "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    currentUser = null;
                    MessageBox.Show("You have successfully logged out.", "Logged Out",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ShowLoginScreen();
                    UserAuthenticationDisableMenu();
                }
            }
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Triggered when the user successfully logs in.
        /// </summary>
        private void OnLoginSuccess(object? sender, UserClass user)
        {
            currentUser = user;

            MessageBox.Show($"Login successful. Welcome {user.GetFullName()}!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShowMainDashboard();
            UserAuthenticationEnableMenu();
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Triggered when a user successfully registers.
        /// </summary>
        private void OnRegisterSuccess(object? sender, UserClass user)
        {
            MessageBox.Show($"Registration successful for {user.GetFullName()}. You can now log in.",
                            "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShowLoginScreen();
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Method to enable menu buttons that require user authentication.
        /// </summary>
        private void UserAuthenticationEnableMenu()
        {
            btnIssueControl.Enabled = true;
            btnLocalEvents.Enabled = true;
            btnServiceStatus.Enabled = true;
        }

        //-----------------------------------------------------//
        /// <summary>
        /// Method to disable menu buttons that require user authentication.
        /// </summary>
        private void UserAuthenticationDisableMenu()
        {
            btnIssueControl.Enabled = false;
            btnLocalEvents.Enabled = false;
            btnServiceStatus.Enabled = false;
        }      
    }
}
//---------------------------------------------[...]---------------------------------------------//