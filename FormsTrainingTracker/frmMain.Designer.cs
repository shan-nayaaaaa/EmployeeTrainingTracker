namespace FormsTrainingTracker
{
    partial class frmMain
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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            recordsToolStripMenuItem = new ToolStripMenuItem();
            addToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tsbAdd = new ToolStripButton();
            tsbEdit = new ToolStripButton();
            tsbDelete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            tsbSave = new ToolStripButton();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblReadyCount = new ToolStripStatusLabel();
            lblClock = new ToolStripStatusLabel();
            pnlFilter = new Panel();
            cbStatusFilter = new ComboBox();
            lblStatusFilter = new Label();
            tbSearch = new TextBox();
            lblSearch = new Label();
            pnlSummary = new Panel();
            lblCompletion = new Label();
            pbCompletion = new ProgressBar();
            lblSummary = new Label();
            tabMain = new TabControl();
            tabTrainees = new TabPage();
            dgvTrainees = new DataGridView();
            tabTrainings = new TabPage();
            dgvTrainings = new DataGridView();
            tabStatus = new TabPage();
            dgvStatus = new DataGridView();
            tmrClock = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            pnlFilter.SuspendLayout();
            pnlSummary.SuspendLayout();
            tabMain.SuspendLayout();
            tabTrainees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrainees).BeginInit();
            tabTrainings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrainings).BeginInit();
            tabStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatus).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, recordsToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem, toolStripSeparator2, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newToolStripMenuItem.Text = "&New";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Text = "&Open...";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Text = "&Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Text = "Save &As...";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Text = "E&xit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // recordsToolStripMenuItem
            // 
            recordsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addToolStripMenuItem, editToolStripMenuItem, deleteToolStripMenuItem });
            recordsToolStripMenuItem.Name = "recordsToolStripMenuItem";
            recordsToolStripMenuItem.Text = "&Records";
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Text = "&Add";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Text = "&Edit";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.ShortcutKeys = Keys.Delete;
            deleteToolStripMenuItem.Text = "&Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Text = "&About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbAdd, tsbEdit, tsbDelete, toolStripSeparator1, tsbSave });
            toolStrip1.Location = new Point(0, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(900, 25);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsbAdd
            // 
            tsbAdd.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbAdd.Name = "tsbAdd";
            tsbAdd.Text = "Add";
            tsbAdd.Click += addToolStripMenuItem_Click;
            // 
            // tsbEdit
            // 
            tsbEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbEdit.Name = "tsbEdit";
            tsbEdit.Text = "Edit";
            tsbEdit.Click += editToolStripMenuItem_Click;
            // 
            // tsbDelete
            // 
            tsbDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbDelete.Name = "tsbDelete";
            tsbDelete.Text = "Delete";
            tsbDelete.Click += deleteToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // tsbSave
            // 
            tsbSave.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbSave.Name = "tsbSave";
            tsbSave.Text = "Save";
            tsbSave.Click += saveToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblReadyCount, lblClock });
            statusStrip1.Location = new Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(701, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblReadyCount
            // 
            lblReadyCount.Name = "lblReadyCount";
            lblReadyCount.Size = new Size(55, 17);
            lblReadyCount.Text = "0 records";
            // 
            // lblClock
            // 
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(129, 17);
            lblClock.Text = "00:00:00 AM";
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(cbStatusFilter);
            pnlFilter.Controls.Add(lblStatusFilter);
            pnlFilter.Controls.Add(tbSearch);
            pnlFilter.Controls.Add(lblSearch);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 49);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(900, 44);
            pnlFilter.TabIndex = 3;
            // 
            // cbStatusFilter
            // 
            cbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatusFilter.FormattingEnabled = true;
            cbStatusFilter.Items.AddRange(new object[] { "All", "Not Started", "In Progress", "Completed" });
            cbStatusFilter.Location = new Point(400, 10);
            cbStatusFilter.Name = "cbStatusFilter";
            cbStatusFilter.Size = new Size(150, 23);
            cbStatusFilter.TabIndex = 3;
            cbStatusFilter.SelectedIndexChanged += cbStatusFilter_SelectedIndexChanged;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new Point(330, 14);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(64, 15);
            lblStatusFilter.TabIndex = 2;
            lblStatusFilter.Text = "Show only:";
            // 
            // tbSearch
            // 
            tbSearch.Location = new Point(70, 10);
            tbSearch.Name = "tbSearch";
            tbSearch.PlaceholderText = "Type to search...";
            tbSearch.Size = new Size(230, 23);
            tbSearch.TabIndex = 1;
            tbSearch.TextChanged += tbSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // pnlSummary
            // 
            pnlSummary.Controls.Add(lblCompletion);
            pnlSummary.Controls.Add(pbCompletion);
            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Dock = DockStyle.Bottom;
            pnlSummary.Location = new Point(0, 522);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(900, 56);
            pnlSummary.TabIndex = 4;
            // 
            // lblCompletion
            // 
            lblCompletion.AutoSize = true;
            lblCompletion.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletion.Location = new Point(290, 31);
            lblCompletion.Name = "lblCompletion";
            lblCompletion.Size = new Size(110, 15);
            lblCompletion.TabIndex = 2;
            lblCompletion.Text = "Completed: 0% (0 of 0)";
            // 
            // pbCompletion
            // 
            pbCompletion.Location = new Point(12, 30);
            pbCompletion.Name = "pbCompletion";
            pbCompletion.Size = new Size(260, 18);
            pbCompletion.TabIndex = 1;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSummary.Location = new Point(12, 8);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(200, 15);
            lblSummary.TabIndex = 0;
            lblSummary.Text = "Trainees: 0   Trainings: 0   Status records: 0";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabTrainees);
            tabMain.Controls.Add(tabTrainings);
            tabMain.Controls.Add(tabStatus);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 93);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(900, 429);
            tabMain.TabIndex = 5;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            // 
            // tabTrainees
            // 
            tabTrainees.Controls.Add(dgvTrainees);
            tabTrainees.Name = "tabTrainees";
            tabTrainees.Padding = new Padding(3);
            tabTrainees.Text = "Trainees";
            tabTrainees.UseVisualStyleBackColor = true;
            // 
            // dgvTrainees
            // 
            dgvTrainees.Dock = DockStyle.Fill;
            dgvTrainees.Name = "dgvTrainees";
            dgvTrainees.TabIndex = 0;
            dgvTrainees.CellDoubleClick += dgvTrainees_CellDoubleClick;
            // 
            // tabTrainings
            // 
            tabTrainings.Controls.Add(dgvTrainings);
            tabTrainings.Name = "tabTrainings";
            tabTrainings.Padding = new Padding(3);
            tabTrainings.Text = "Trainings";
            tabTrainings.UseVisualStyleBackColor = true;
            // 
            // dgvTrainings
            // 
            dgvTrainings.Dock = DockStyle.Fill;
            dgvTrainings.Name = "dgvTrainings";
            dgvTrainings.TabIndex = 0;
            dgvTrainings.CellDoubleClick += dgvTrainings_CellDoubleClick;
            dgvTrainings.DataBindingComplete += dgvTrainings_DataBindingComplete;
            // 
            // tabStatus
            // 
            tabStatus.Controls.Add(dgvStatus);
            tabStatus.Name = "tabStatus";
            tabStatus.Padding = new Padding(3);
            tabStatus.Text = "Training Status";
            tabStatus.UseVisualStyleBackColor = true;
            // 
            // dgvStatus
            // 
            dgvStatus.Dock = DockStyle.Fill;
            dgvStatus.Name = "dgvStatus";
            dgvStatus.TabIndex = 0;
            dgvStatus.CellDoubleClick += dgvStatus_CellDoubleClick;
            dgvStatus.CellFormatting += dgvStatus_CellFormatting;
            // 
            // tmrClock
            // 
            tmrClock.Enabled = true;
            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(tabMain);
            Controls.Add(pnlSummary);
            Controls.Add(pnlFilter);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(760, 480);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee Training Tracker";
            FormClosing += frmMain_FormClosing;
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            tabMain.ResumeLayout(false);
            tabTrainees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTrainees).EndInit();
            tabTrainings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTrainings).EndInit();
            tabStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStatus).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem recordsToolStripMenuItem;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbAdd;
        private ToolStripButton tsbEdit;
        private ToolStripButton tsbDelete;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton tsbSave;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblReadyCount;
        private ToolStripStatusLabel lblClock;
        private Panel pnlFilter;
        private ComboBox cbStatusFilter;
        private Label lblStatusFilter;
        private TextBox tbSearch;
        private Label lblSearch;
        private Panel pnlSummary;
        private Label lblCompletion;
        private ProgressBar pbCompletion;
        private Label lblSummary;
        private TabControl tabMain;
        private TabPage tabTrainees;
        private DataGridView dgvTrainees;
        private TabPage tabTrainings;
        private DataGridView dgvTrainings;
        private TabPage tabStatus;
        private DataGridView dgvStatus;
        private System.Windows.Forms.Timer tmrClock;
    }
}
