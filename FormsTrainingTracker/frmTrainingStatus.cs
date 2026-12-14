using TrainingTrackerBusinessLayer;
using TrainingTrackerDataLayer.Models;

namespace FormsTrainingTracker
{
    public partial class frmTrainingStatus : Form
    {
        private readonly TrainingStatusService statusService;
        private readonly TrainingStatusView? existing;

        // existing == null  -> Add mode, otherwise Edit mode (only the status can change)
        public frmTrainingStatus(
            TraineeService traineeService,
            TrainingService trainingService,
            TrainingStatusService statusService,
            TrainingStatusView? existing = null)
        {
            InitializeComponent();
            this.statusService = statusService;
            this.existing = existing;

            // Fill the drop-downs. We keep the real objects in the list and read them back
            // with SelectedItem (the Id column is hidden with [Browsable(false)], so ValueMember can't see it).
            List<Trainee> trainees = traineeService.GetAllTrainees().OrderBy(t => t.Name).ToList();
            List<Training> trainings = trainingService.GetAllTrainings().OrderBy(t => t.Name).ToList();

            cbTrainee.DisplayMember = "Name";
            cbTrainee.DataSource = trainees;

            cbTraining.DisplayMember = "Name";
            cbTraining.DataSource = trainings;

            if (existing == null)
            {
                this.Text = "Add Training Status";
                cbTrainee.SelectedIndex = -1;    // start with nothing chosen
                cbTraining.SelectedIndex = -1;
                rbNotStarted.Checked = true;
            }
            else
            {
                this.Text = "Edit Training Status";
                cbTrainee.SelectedItem = trainees.FirstOrDefault(t => t.Id == existing.TraineeId);
                cbTraining.SelectedItem = trainings.FirstOrDefault(t => t.Id == existing.TrainingId);
                cbTrainee.Enabled = false;       // who and what stay fixed; only the status changes
                cbTraining.Enabled = false;

                rbNotStarted.Checked = existing.Status == TrainingStatusType.NotStarted;
                rbInProgress.Checked = existing.Status == TrainingStatusType.InProgress;
                rbCompleted.Checked = existing.Status == TrainingStatusType.Completed;
            }
        }

        private TrainingStatusType SelectedStatus() =>
            rbCompleted.Checked ? TrainingStatusType.Completed
            : rbInProgress.Checked ? TrainingStatusType.InProgress
            : TrainingStatusType.NotStarted;

        private bool ValidateInputs()
        {
            bool isValid = true;
            errorProvider1.Clear();

            if (cbTrainee.SelectedIndex == -1)
            {
                errorProvider1.SetError(cbTrainee, "Choose a trainee.");
                isValid = false;
            }
            if (cbTraining.SelectedIndex == -1)
            {
                errorProvider1.SetError(cbTraining, "Choose a training.");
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
                    statusService.AddStatus(((Trainee)cbTrainee.SelectedItem!).Id, ((Training)cbTraining.SelectedItem!).Id, SelectedStatus());
                else
                    statusService.UpdateStatus(existing.Id, SelectedStatus());

                this.DialogResult = DialogResult.OK;
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Cannot save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}