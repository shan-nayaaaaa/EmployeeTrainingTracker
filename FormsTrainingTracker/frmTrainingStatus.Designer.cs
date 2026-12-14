namespace FormsTrainingTracker
{
    partial class frmTrainingStatus
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTrainee = new Label();
            cbTrainee = new ComboBox();
            lblTraining = new Label();
            cbTraining = new ComboBox();
            gbStatus = new GroupBox();
            rbCompleted = new RadioButton();
            rbInProgress = new RadioButton();
            rbNotStarted = new RadioButton();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            gbStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTrainee
            // 
            lblTrainee.AutoSize = true;
            lblTrainee.Location = new Point(20, 26);
            lblTrainee.Name = "lblTrainee";
            lblTrainee.TabIndex = 0;
            lblTrainee.Text = "Trainee:";
            // 
            // cbTrainee
            // 
            cbTrainee.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrainee.FormattingEnabled = true;
            cbTrainee.Location = new Point(110, 22);
            cbTrainee.Name = "cbTrainee";
            cbTrainee.Size = new Size(250, 23);
            cbTrainee.TabIndex = 1;
            // 
            // lblTraining
            // 
            lblTraining.AutoSize = true;
            lblTraining.Location = new Point(20, 66);
            lblTraining.Name = "lblTraining";
            lblTraining.TabIndex = 2;
            lblTraining.Text = "Training:";
            // 
            // cbTraining
            // 
            cbTraining.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTraining.FormattingEnabled = true;
            cbTraining.Location = new Point(110, 62);
            cbTraining.Name = "cbTraining";
            cbTraining.Size = new Size(250, 23);
            cbTraining.TabIndex = 3;
            // 
            // gbStatus
            // 
            gbStatus.Controls.Add(rbCompleted);
            gbStatus.Controls.Add(rbInProgress);
            gbStatus.Controls.Add(rbNotStarted);
            gbStatus.Location = new Point(20, 104);
            gbStatus.Name = "gbStatus";
            gbStatus.Size = new Size(340, 62);
            gbStatus.TabIndex = 4;
            gbStatus.TabStop = false;
            gbStatus.Text = "Status";
            // 
            // rbNotStarted
            // 
            rbNotStarted.AutoSize = true;
            rbNotStarted.Location = new Point(14, 26);
            rbNotStarted.Name = "rbNotStarted";
            rbNotStarted.TabIndex = 0;
            rbNotStarted.TabStop = true;
            rbNotStarted.Text = "Not Started";
            rbNotStarted.UseVisualStyleBackColor = true;
            // 
            // rbInProgress
            // 
            rbInProgress.AutoSize = true;
            rbInProgress.Location = new Point(122, 26);
            rbInProgress.Name = "rbInProgress";
            rbInProgress.TabIndex = 1;
            rbInProgress.Text = "In Progress";
            rbInProgress.UseVisualStyleBackColor = true;
            // 
            // rbCompleted
            // 
            rbCompleted.AutoSize = true;
            rbCompleted.Location = new Point(230, 26);
            rbCompleted.Name = "rbCompleted";
            rbCompleted.TabIndex = 2;
            rbCompleted.Text = "Completed";
            rbCompleted.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(175, 188);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 30);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(275, 188);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 30);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmTrainingStatus
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(384, 238);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(gbStatus);
            Controls.Add(cbTraining);
            Controls.Add(lblTraining);
            Controls.Add(cbTrainee);
            Controls.Add(lblTrainee);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmTrainingStatus";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Training Status";
            gbStatus.ResumeLayout(false);
            gbStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTrainee;
        private ComboBox cbTrainee;
        private Label lblTraining;
        private ComboBox cbTraining;
        private GroupBox gbStatus;
        private RadioButton rbCompleted;
        private RadioButton rbInProgress;
        private RadioButton rbNotStarted;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
