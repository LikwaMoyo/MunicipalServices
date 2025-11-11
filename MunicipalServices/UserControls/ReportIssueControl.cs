using MunicipalServices.Classes;

namespace MunicipalServices.UserControls
{
    /// <summary>
    /// UserControl that allows users to report issues to municipal services.
    /// Handles input validation, file uploads, and displays submission progress and feedback.
    /// </summary>
    public partial class ReportIssueControl : UserControl
    {
        /// <summary>
        /// Event raised when a user successfully submits an issue.
        /// Allows external components (e.g., main form) to handle the submission.
        /// </summary>
        public event EventHandler<IssueClass> SubmitIssue;

        /// <summary>
        /// Stores the uploaded file as a byte array for saving or transmission.
        /// </summary>
        private byte[] fileData = null;

        /// <summary>
        /// Stores the path of the uploaded file for reference and metadata extraction.
        /// </summary>
        private string filePath = string.Empty;

        //---------------------------------------------------------------------//
        /// <summary>
        /// Initializes the ReportIssueControl user interface and sets default states.
        /// Configures progress bar and prepares the control for user interaction.
        /// </summary>
        public ReportIssueControl()
        {
            InitializeComponent();
            pgBar.Value = 0;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Dynamically updates the progress bar as the user fills in fields.
        /// Ensures feedback on how much of the form is completed before submission.
        /// </summary>
        private void UpdateProgress()
        {
            int completed = 0;

            if (!string.IsNullOrWhiteSpace(txtLocation.Text) && txtLocation.Text.Trim().Length >= 3)
                completed++;

            if (cbCategory.SelectedIndex >= 0)
                completed++;

            if (!string.IsNullOrWhiteSpace(rtxtDescription.Text) && rtxtDescription.Text.Trim().Length >= 10)
                completed++;

            if (!string.IsNullOrEmpty(filePath))
                completed++;

            // Total fields counted
            const int total = 4;

            // Calculate percentage with built-in clamping
            int percent = (int)Math.Round((double)completed / total * 100);
            percent = Math.Clamp(percent, pgBar.Minimum, pgBar.Maximum);

            // Only update if different (avoids flicker)
            if (pgBar.Value != percent)
                pgBar.Value = percent;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Handles changes in the category ComboBox.
        /// Updates progress whenever a new category is selected.
        /// </summary>
        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Tracks typing changes in the description box and updates progress accordingly.
        /// </summary>
        private void rtxtDescription_TextChanged(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Handles user input for location field and refreshes progress bar.
        /// </summary>
        private void txtLocation_TextChanged(object sender, EventArgs e)
        {
            UpdateProgress();

        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Opens a file dialog for the user to select an image or document related to the issue.
        /// Reads the selected file into memory and provides success/error feedback.
        /// </summary>
        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "All Files (*.*)|*.*";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = openFileDialog.FileName;

                    try
                    {
                        fileData = File.ReadAllBytes(filePath);

                        MessageBox.Show($"File '{Path.GetFileName(filePath)}' uploaded successfully.",
                                        "Upload Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UpdateProgress();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error uploading file: {ex.Message}",
                                        "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        filePath = string.Empty;
                        fileData = null;
                    }
                }
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Validates all required form fields to ensure completeness before submission.
        /// Prevents submission if any mandatory data is missing.
        /// </summary>
        private bool ValidateInput()
        {
            if (!ValidateField(txtLocation, "Location field is required.")) return false;
            if (cbCategory.SelectedIndex < 0) return ShowWarning("Please select a category.");
            if (!ValidateField(rtxtDescription, "Description field is required.")) return false;
            if (string.IsNullOrEmpty(filePath) || fileData == null) return ShowWarning("Please upload a file.");
            return true;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Validates individual text or input fields and shows warnings for missing data.
        /// Highlights the specific control needing attention.
        /// </summary>
        private bool ValidateField(Control control, string message)
        {
            if (string.IsNullOrWhiteSpace(control.Text))
            {
                ShowWarning(message);
                control.Focus();
                return false;
            }
            return true;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Displays a MessageBox warning with a specified message.
        /// Used to notify users about missing or invalid input.
        /// </summary>
        private bool ShowWarning(string message)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Constructs and returns a fully populated IssueClass object from form data.
        /// Ensures all inputs are validated before creating the object.
        /// </summary>
        public IssueClass GetIssueData()
        {
            if (!ValidateInput())
            {
                return null;
            }

            return new IssueClass
            {
                Location = txtLocation.Text,
                Category = cbCategory.Text,
                Description = rtxtDescription.Text,
                FilePath = filePath,
                FileName = Path.GetFileName(filePath),
                FileData = fileData
            };
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Clears all input fields and resets form state after issue submission.
        /// Resets progress bar to 0%.
        /// </summary>
        private void ResetForm()
        {
            txtLocation.Clear();
            cbCategory.SelectedIndex = -1;
            rtxtDescription.Clear();
            filePath = string.Empty;
            fileData = null;
            pgBar.Value = 0;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Handles the Submit button click event.
        /// Validates data, triggers the SubmitIssue event, and resets the form.
        /// Displays success feedback to the user.
        /// </summary>
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var data = GetIssueData();

            if (data == null)
            {
                return;
            }
            else
            {
                SubmitIssue?.Invoke(this, data);
                MessageBox.Show("Issue Submitted Successfully", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pgBar.Value = 0;
            }

            ResetForm();
        }

        ////---------------------------------------------------------------------//
        ///// <summary>
        ///// Handles the Exit button click event.
        ///// Closes or removes this UserControl from its parent container safely.
        ///// </summary>
        //private void btnExit_Click(object sender, EventArgs e)
        //{
        //    Form parentForm = this.FindForm();

        //    if (parentForm != null)
        //    {
        //        this.Parent.Controls.Remove(this); // remove this UserControl
        //    }
        //}
    }
}
//---------------------------------------------[...]---------------------------------------------//