using TrainingTrackerBusinessLayer;
using TrainingTrackerDataLayer.Json;
using TrainingTrackerDataLayer.Models;
using TrainingTrackerDataLayer.Repositories;

namespace FormsTrainingTracker
{
    public partial class frmMain : Form
    {
        // ---- Data layer: the lists live here ----
        private readonly TraineeRepository traineeRepo = new();
        private readonly TrainingRepository trainingRepo = new();
        private readonly TrainingStatusRepository statusRepo = new();

        // ---- Business layer: the forms only talk to these ----
        private readonly TraineeService traineeService;
        private readonly TrainingService trainingService;
        private readonly TrainingStatusService statusService;
        private readonly TrackerFileService fileService;

        private string? currentFile = null;
        private bool isDirty = false;

        // Tab positions (same order as the tabs in the designer)
        private const int TraineesTab = 0;
        private const int TrainingsTab = 1;
        private const int StatusTab = 2;

        public frmMain()
        {
            InitializeComponent();

            traineeService = new TraineeService(traineeRepo, statusRepo);
            trainingService = new TrainingService(trainingRepo, statusRepo);
            statusService = new TrainingStatusService(traineeRepo, trainingRepo, statusRepo);
            fileService = new TrackerFileService(traineeRepo, trainingRepo, statusRepo, new JsonDataStore());

            StyleGrid(dgvTrainees);
            StyleGrid(dgvTrainings);
            StyleGrid(dgvStatus);
        }

        // ---------- Startup ----------
        private void frmMain_Load(object sender, EventArgs e)
        {
            cbStatusFilter.SelectedIndex = 0;   // "All"
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
            UpdateFilterState();

            // Open the shared JSON file automatically, if it exists.
            string path = fileService.DefaultFilePath;
            if (fileService.FileExists(path))
            {
                try
                {
                    fileService.Open(path);
                    currentFile = path;
                    lblStatus.Text = "Loaded saved data.";
                }
                catch (BusinessRuleException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            RefreshAll();
            UpdateTitle();
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        // One place to give all three grids the same look.
        private static void StyleGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 80);
            grid.ColumnHeadersHeight = 32;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 250);
            grid.RowTemplate.Height = 28;
        }

        // ---------- Filtering and display ----------
        private void RefreshAll()
        {
            string keyword = tbSearch.Text.Trim();

            List<Trainee> trainees = traineeService.GetAllTrainees()
                .Where(t => Matches(keyword, t.Name, t.Position))
                .OrderBy(t => t.Name)
                .ToList();

            List<Training> trainings = trainingService.GetAllTrainings()
                .Where(t => Matches(keyword, t.Name))
                .OrderBy(t => t.Date)
                .ToList();

            IEnumerable<TrainingStatusView> statusQuery = statusService.GetAllStatuses()
                .Where(s => Matches(keyword, s.TraineeName, s.TrainingName));

            // Item 0 is "All"; items 1-3 line up with the enum values 1-3.
            if (cbStatusFilter.SelectedIndex > 0)
            {
                var wanted = (TrainingStatusType)cbStatusFilter.SelectedIndex;
                statusQuery = statusQuery.Where(s => s.Status == wanted);
            }
            List<TrainingStatusView> statuses = statusQuery
                .OrderBy(s => s.TraineeName)
                .ThenBy(s => s.TrainingName)
                .ToList();

            dgvTrainees.DataSource = trainees;
            dgvTrainings.DataSource = trainings;
            dgvStatus.DataSource = statuses;

            UpdateSummary();
        }

        private static bool Matches(string keyword, params string[] fields) =>
            keyword == "" || fields.Any(f => f.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        private void UpdateSummary()
        {
            int traineeCount = traineeService.GetAllTrainees().Count;
            int trainingCount = trainingService.GetAllTrainings().Count;
            StatusSummary summary = statusService.GetSummary();

            lblSummary.Text = $"Trainees: {traineeCount}   Trainings: {trainingCount}   Status records: {summary.Total}";
            pbCompletion.Value = summary.CompletionPercent;
            lblCompletion.Text = $"Completed: {summary.CompletionPercent}% ({summary.Completed} of {summary.Total})   " +
                                 $"In progress: {summary.InProgress}   Not started: {summary.NotStarted}";
            lblReadyCount.Text = $"{traineeCount + trainingCount + summary.Total} records";
        }

        private void dgvTrainings_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvTrainings.Columns.Contains("Date"))
                dgvTrainings.Columns["Date"]!.DefaultCellStyle.Format = "MM/dd/yyyy";
        }

        // Color the Status text: green = done, orange = working on it, gray = not started.
        private void dgvStatus_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvStatus.Columns[e.ColumnIndex].DataPropertyName != "StatusText") return;
            if (dgvStatus.Rows[e.RowIndex].DataBoundItem is not TrainingStatusView row) return;

            e.CellStyle!.ForeColor = row.Status switch
            {
                TrainingStatusType.Completed => Color.SeaGreen,
                TrainingStatusType.InProgress => Color.DarkOrange,
                _ => Color.Gray
            };
        }

        private void tbSearch_TextChanged(object sender, EventArgs e) => RefreshAll();

        private void cbStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => RefreshAll();

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFilterState();
            lblStatus.Text = "Ready";
        }

        // The "Show only" filter only makes sense on the Training Status tab.
        private void UpdateFilterState()
        {
            bool onStatusTab = tabMain.SelectedIndex == StatusTab;
            cbStatusFilter.Enabled = onStatusTab;
            lblStatusFilter.Enabled = onStatusTab;
        }

        // ---------- Dirty flag and title ----------
        private void SetDirty(bool value)
        {
            isDirty = value;
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            string name = currentFile == null ? "Untitled" : Path.GetFileName(currentFile);
            this.Text = $"Employee Training Tracker - {name}{(isDirty ? "*" : "")}";
        }

        private void AfterChange(string message)
        {
            SetDirty(true);
            RefreshAll();
            lblStatus.Text = message;
        }

        // ---------- Add / Edit / Delete (the buttons work on whichever tab is open) ----------
        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            switch (tabMain.SelectedIndex)
            {
                case TraineesTab: AddTrainee(); break;
                case TrainingsTab: AddTraining(); break;
                case StatusTab: AddStatus(); break;
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            switch (tabMain.SelectedIndex)
            {
                case TraineesTab: EditTrainee(); break;
                case TrainingsTab: EditTraining(); break;
                case StatusTab: EditStatus(); break;
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            switch (tabMain.SelectedIndex)
            {
                case TraineesTab: DeleteTrainee(); break;
                case TrainingsTab: DeleteTraining(); break;
                case StatusTab: DeleteStatus(); break;
            }
        }

        private void dgvTrainees_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditTrainee();
        }

        private void dgvTrainings_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditTraining();
        }

        private void dgvStatus_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditStatus();
        }

        // ----- Trainees -----
        private void AddTrainee()
        {
            using var form = new frmTrainee(traineeService);
            if (form.ShowDialog(this) == DialogResult.OK)
                AfterChange("Trainee added.");
        }

        private void EditTrainee()
        {
            if (dgvTrainees.CurrentRow?.DataBoundItem is not Trainee selected)
            {
                MessageBox.Show("Select a trainee to edit.");
                return;
            }
            using var form = new frmTrainee(traineeService, selected);
            if (form.ShowDialog(this) == DialogResult.OK)
                AfterChange("Trainee updated.");
        }

        private void DeleteTrainee()
        {
            if (dgvTrainees.CurrentRow?.DataBoundItem is not Trainee selected)
            {
                MessageBox.Show("Select a trainee to delete.");
                return;
            }
            DialogResult answer = MessageBox.Show(
                $"Delete \"{selected.Name}\"?\nTheir training status records will be deleted too.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;
            try
            {
                traineeService.DeleteTrainee(selected.Id);
                AfterChange("Trainee deleted.");
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ----- Trainings -----
        private void AddTraining()
        {
            using var form = new frmTraining(trainingService);
            if (form.ShowDialog(this) == DialogResult.OK)
                AfterChange("Training added.");
        }

        private void EditTraining()
        {
            if (dgvTrainings.CurrentRow?.DataBoundItem is not Training selected)
            {
                MessageBox.Show("Select a training to edit.");
                return;
            }
            using var form = new frmTraining(trainingService, selected);
            if (form.ShowDialog(this) == DialogResult.OK)
                AfterChange("Training updated.");
        }

        private void DeleteTraining()
        {
            if (dgvTrainings.CurrentRow?.DataBoundItem is not Training selected)
            {
                MessageBox.Show("Select a training to delete.");
                return;
            }
            DialogResult answer = MessageBox.Show(
                $"Delete \"{selected.Name}\"?\nStatus records for this training will be deleted too.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;
            try
            {
                trainingService.DeleteTraining(selected.Id);
                AfterChange("Training deleted.");
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ----- Training status -----
        private void AddStatus()
        {
            if (traineeService.GetAllTrainees().Count == 0 || trainingService.GetAllTrainings().Count == 0)
            {
                MessageBox.Show("Add at least one trainee and one training first.",
                    "Nothing to assign", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var form = new frmTrainingStatus(traineeService, trainingService, statusService);
            if (form.ShowDialog(this) == DialogResult.OK)
                AfterChange("Training status added.");
        }

        private void EditStatus()
        {
            if (dgvStatus.CurrentRow?.DataBoundItem is not TrainingStatusView selected)
            {
                MessageBox.Show("Select a status record to edit.");
                return;
            }
            using var form = new frmTrainingStatus(traineeService, trainingService, statusService, selected);
            if (form.ShowDialog(this) == DialogResult.OK)
                AfterChange("Training status updated.");
        }

        private void DeleteStatus()
        {
            if (dgvStatus.CurrentRow?.DataBoundItem is not TrainingStatusView selected)
            {
                MessageBox.Show("Select a status record to delete.");
                return;
            }
            DialogResult answer = MessageBox.Show(
                $"Delete the status of \"{selected.TraineeName}\" in \"{selected.TrainingName}\"?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;
            try
            {
                statusService.DeleteStatus(selected.Id);
                AfterChange("Training status deleted.");
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------- Save / Open / New ----------
        private bool SaveFile(bool saveAs = false)
        {
            string? path = currentFile;

            if (path == null || saveAs)
            {
                using SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                dialog.FileName = "trainingtracker.json";
                if (dialog.ShowDialog(this) != DialogResult.OK) return false;
                path = dialog.FileName;
            }

            try
            {
                fileService.Save(path);
                currentFile = path;
                SetDirty(false);
                lblStatus.Text = "File saved.";
                return true;
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ConfirmUnsavedChanges()
        {
            if (!isDirty) return true;

            DialogResult answer = MessageBox.Show(
                "You have unsaved changes. Save them first?", "Unsaved Changes",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel) return false;
            if (answer == DialogResult.Yes) return SaveFile();
            return true;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmUnsavedChanges()) return;
            fileService.Clear();
            currentFile = null;
            SetDirty(false);
            RefreshAll();
            lblStatus.Text = "New file.";
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmUnsavedChanges()) return;

            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                fileService.Open(dialog.FileName);
                currentFile = dialog.FileName;
                SetDirty(false);
                RefreshAll();
                lblStatus.Text = "File opened.";
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e) => SaveFile();

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) => SaveFile(saveAs: true);

        private void exitToolStripMenuItem_Click(object sender, EventArgs e) => this.Close();

        private void frmMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!ConfirmUnsavedChanges()) e.Cancel = true;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Employee Training Tracker v1.0\nDeveloper: Your Name",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
