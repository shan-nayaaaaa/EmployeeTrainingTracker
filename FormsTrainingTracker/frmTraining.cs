using TrainingTrackerBusinessLayer;
using TrainingTrackerDataLayer.Models;

namespace FormsTrainingTracker
{
    public partial class frmTraining : Form
    {
        private readonly TrainingService service;
        private readonly Training? existing;

        // existing == null  -> Add mode, otherwise Edit mode
        public frmTraining(TrainingService service, Training? existing = null)
        {
            InitializeComponent();
            this.service = service;
            this.existing = existing;

            if (existing == null)
            {
                this.Text = "Add Training";
                dtpDate.Value = DateTime.Today;
            }
            else
            {
                this.Text = "Edit Training";
                tbName.Text = existing.Name;
                dtpDate.Value = existing.Date;
            }
        }

        private bool ValidateInputs()
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                errorProvider1.SetError(tbName, "Training name is required.");
                return false;
            }
            return true;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                if (existing == null)
                    service.AddTraining(tbName.Text, dtpDate.Value);
                else
                    service.UpdateTraining(existing.Id, tbName.Text, dtpDate.Value);

                this.DialogResult = DialogResult.OK;
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
