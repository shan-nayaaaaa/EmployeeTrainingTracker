namespace FormsTrainingTracker
{
    partial class frmTrainee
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
            lblPosition = new Label();
            cbPosition = new ComboBox();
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
            lblName.Text = "Name:";
            // 
            // tbName
            // 
            tbName.Location = new Point(110, 22);
            tbName.MaxLength = 80;
            tbName.Name = "tbName";
            tbName.Size = new Size(250, 23);
            tbName.TabIndex = 1;
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Location = new Point(20, 66);
            lblPosition.Name = "lblPosition";
            lblPosition.TabIndex = 2;
            lblPosition.Text = "Position:";
            // 
            // cbPosition
            // 
            cbPosition.FormattingEnabled = true;
            cbPosition.Location = new Point(110, 62);
            cbPosition.MaxLength = 80;
            cbPosition.Name = "cbPosition";
            cbPosition.Size = new Size(250, 23);
            cbPosition.TabIndex = 3;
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
            // frmTrainee
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(384, 162);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cbPosition);
            Controls.Add(lblPosition);
            Controls.Add(tbName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmTrainee";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Trainee";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox tbName;
        private Label lblPosition;
        private ComboBox cbPosition;
        private Button btnSave;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
