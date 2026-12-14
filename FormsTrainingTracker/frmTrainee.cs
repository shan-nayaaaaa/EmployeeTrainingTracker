using TrainingTrackerBusinessLayer;
using TrainingTrackerDataLayer.Models;

namespace FormsTrainingTracker
{
    public partial class frmTrainee : Form
    {
        private readonly TraineeService service;
        private readonly Trainee? existing;

        // existing == null  -> Add mode, otherwise Edit mode
        public frmTrainee(TraineeService service, Trainee? existing = null)
        {
            InitializeComponent();
            this.service = service;
            this.existing = existing;

            cbPosition.Items.AddRange(new string[]
            {
                "Software Developer", "QA Tester", "HR Associate", "Accountant",
                "Sales Associate", "Customer Support", "Team Leader", "Intern"
            });

            if (existing == null)
            {
                this.Text = "Add Trainee";
            }
            else
            {
                this.Text = "Edit Trainee";
                tbName.Text = existing.Name;
                cbPosition.Text = existing.Position;
            }
        }

        // The form checks for empty boxes; the Business Layer checks the real rules (like duplicates).
        private bool ValidateInputs()
        {
            bool isValid = true;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                errorProvider1.SetError(tbName, "Name is required.");
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(cbPosition.Text))
            {
                errorProvider1.SetError(cbPosition, "Position is required.");
                isValid = false;
            }
            return isValid;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                if (existing == null)
                    service.AddTrainee(tbName.Text, cbPosition.Text);
                else
                    service.UpdateTrainee(existing.Id, tbName.Text, cbPosition.Text);

                this.DialogResult = DialogResult.OK;   // closes the dialog
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
