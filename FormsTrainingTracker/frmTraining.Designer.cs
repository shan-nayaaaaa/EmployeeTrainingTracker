namespace FormsTrainingTracker
{
    partial class frmTraining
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
            lblName = new Label();
            tbName = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 26);
            lblName.Name = "lblName";
            lblName.TabIndex = 0;
            lblName.Text = "Training name:";
            // 
            // tbName
            // 
            tbName.Location = new Point(120, 22);
            tbName.MaxLength = 100;
            tbName.Name = "tbName";
            tbName.Size = new Size(240, 23);
            tbName.TabIndex = 1;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(20, 66);
            lblDate.Name = "lblDate";
            lblDate.TabIndex = 2;
            lblDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.CustomFormat = "MM/dd/yyyy";
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Location = new Point(120, 62);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 23);
            dtpDate.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(175, 112);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 30);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(275, 112);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 30);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmTraining
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(384, 162);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(tbName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmTraining";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Training";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox tbName;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
