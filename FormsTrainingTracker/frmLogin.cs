using TrainingTrackerBusinessLayer;

namespace FormsTrainingTracker
{
    public partial class frmLogin : Form
    {
        private const int MaxAttempts = 3;

        private readonly AuthService authService;
        private int attemptsLeft = MaxAttempts;

        public frmLogin(AuthService authService)
        {
            InitializeComponent();
            this.authService = authService;
        }

        // "Show password" checkbox: dots on, dots off.
        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private bool ValidateInputs()
        {
            bool isValid = true;
            errorProvider1.Clear();
            lblMessage.Text = "";

            if (string.IsNullOrWhiteSpace(tbUsername.Text))
            {
                errorProvider1.SetError(tbUsername, "Username is required.");
                isValid = false;
            }
            if (tbPassword.Text.Length == 0)
            {
                errorProvider1.SetError(tbPassword, "Password is required.");
                isValid = false;
            }
            return isValid;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            // The Business Layer decides if the login is correct. The form only shows the result.
            if (authService.Login(tbUsername.Text, tbPassword.Text))
            {
                this.DialogResult = DialogResult.OK;    // closes the login window
                return;
            }

            attemptsLeft--;

            if (attemptsLeft <= 0)
            {
                MessageBox.Show("Maximum login attempts reached.\nThe program will close.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            errorProvider1.SetError(tbPassword, "Wrong username or password.");
            lblMessage.Text = $"Invalid username or password. Attempts left: {attemptsLeft}";
            tbPassword.Clear();
            tbPassword.Focus();
        }
    }
}
