namespace EdoftExpress
{
    partial class frmManageStdDailyAttendanceGrid
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageStdDailyAttendanceGrid));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.picBar = new System.Windows.Forms.PictureBox();
            this.btnMainBar = new System.Windows.Forms.Button();
            this.tbcMain = new System.Windows.Forms.TabControl();
            this.tbpStudent = new System.Windows.Forms.TabPage();
            this.splt = new System.Windows.Forms.SplitContainer();
            this.lblRecord = new System.Windows.Forms.Label();
            this.dtpkDate = new System.Windows.Forms.DateTimePicker();
            this.tlpStdAttendance = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.picLineParticular = new System.Windows.Forms.PictureBox();
            this.lblHParticulars = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblSchool = new System.Windows.Forms.Label();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.grdMain = new System.Windows.Forms.DataGridView();
            this.tbpTeacher = new System.Windows.Forms.TabPage();
            this.StdId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RollNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StdName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FatherName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColStatus = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.picBar)).BeginInit();
            this.tbcMain.SuspendLayout();
            this.tbpStudent.SuspendLayout();
            this.splt.Panel1.SuspendLayout();
            this.splt.Panel2.SuspendLayout();
            this.splt.SuspendLayout();
            this.tlpStdAttendance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLineParticular)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).BeginInit();
            this.SuspendLayout();
            // 
            // picBar
            // 
            this.picBar.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBase;
            this.picBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBar.Location = new System.Drawing.Point(0, 0);
            this.picBar.Name = "picBar";
            this.picBar.Size = new System.Drawing.Size(899, 78);
            this.picBar.TabIndex = 0;
            this.picBar.TabStop = false;
            // 
            // btnMainBar
            // 
            this.btnMainBar.BackColor = System.Drawing.Color.Transparent;
            this.btnMainBar.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBarsmall;
            this.btnMainBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainBar.ForeColor = System.Drawing.Color.Black;
            this.btnMainBar.Location = new System.Drawing.Point(0, 0);
            this.btnMainBar.Name = "btnMainBar";
            this.btnMainBar.Size = new System.Drawing.Size(655, 78);
            this.btnMainBar.TabIndex = 7;
            this.btnMainBar.Text = "Daily Attendance";
            this.btnMainBar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainBar.UseVisualStyleBackColor = false;
            // 
            // tbcMain
            // 
            this.tbcMain.Controls.Add(this.tbpStudent);
            this.tbcMain.Controls.Add(this.tbpTeacher);
            this.tbcMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcMain.Location = new System.Drawing.Point(0, 78);
            this.tbcMain.Name = "tbcMain";
            this.tbcMain.SelectedIndex = 0;
            this.tbcMain.Size = new System.Drawing.Size(899, 476);
            this.tbcMain.TabIndex = 8;
            // 
            // tbpStudent
            // 
            this.tbpStudent.BackColor = System.Drawing.Color.White;
            this.tbpStudent.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.tbpStudent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpStudent.Controls.Add(this.splt);
            this.tbpStudent.Location = new System.Drawing.Point(4, 22);
            this.tbpStudent.Name = "tbpStudent";
            this.tbpStudent.Padding = new System.Windows.Forms.Padding(3);
            this.tbpStudent.Size = new System.Drawing.Size(891, 450);
            this.tbpStudent.TabIndex = 0;
            this.tbpStudent.Text = "Student";
            // 
            // splt
            // 
            this.splt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splt.Location = new System.Drawing.Point(3, 3);
            this.splt.Name = "splt";
            this.splt.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splt.Panel1
            // 
            this.splt.Panel1.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.splt.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.splt.Panel1.Controls.Add(this.lblRecord);
            this.splt.Panel1.Controls.Add(this.dtpkDate);
            this.splt.Panel1.Controls.Add(this.tlpStdAttendance);
            this.splt.Panel1.Controls.Add(this.picLineParticular);
            this.splt.Panel1.Controls.Add(this.lblHParticulars);
            this.splt.Panel1.Controls.Add(this.cmbClass);
            this.splt.Panel1.Controls.Add(this.lblClass);
            this.splt.Panel1.Controls.Add(this.cmbBranch);
            this.splt.Panel1.Controls.Add(this.lblBranch);
            this.splt.Panel1.Controls.Add(this.lblSchool);
            this.splt.Panel1.Controls.Add(this.cmbInstitute);
            // 
            // splt.Panel2
            // 
            this.splt.Panel2.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.splt.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.splt.Panel2.Controls.Add(this.grdMain);
            this.splt.Size = new System.Drawing.Size(885, 444);
            this.splt.SplitterDistance = 131;
            this.splt.SplitterWidth = 1;
            this.splt.TabIndex = 0;
            // 
            // lblRecord
            // 
            this.lblRecord.AutoSize = true;
            this.lblRecord.BackColor = System.Drawing.Color.Transparent;
            this.lblRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.Location = new System.Drawing.Point(346, 107);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(0, 13);
            this.lblRecord.TabIndex = 29;
            // 
            // dtpkDate
            // 
            this.dtpkDate.CalendarMonthBackground = System.Drawing.SystemColors.InactiveCaptionText;
            this.dtpkDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(150)))), ((int)(((byte)(202)))));
            this.dtpkDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpkDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkDate.Location = new System.Drawing.Point(57, 1);
            this.dtpkDate.Name = "dtpkDate";
            this.dtpkDate.Size = new System.Drawing.Size(141, 20);
            this.dtpkDate.TabIndex = 26;
            this.dtpkDate.ValueChanged += new System.EventHandler(this.dtpkDate_ValueChanged);
            // 
            // tlpStdAttendance
            // 
            this.tlpStdAttendance.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.toolStripSeparator1});
            this.tlpStdAttendance.Location = new System.Drawing.Point(0, 0);
            this.tlpStdAttendance.Name = "tlpStdAttendance";
            this.tlpStdAttendance.Size = new System.Drawing.Size(885, 25);
            this.tlpStdAttendance.TabIndex = 28;
            this.tlpStdAttendance.Text = "toolStrip1";
            // 
            // btnSave
            // 
            this.btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(35, 22);
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // picLineParticular
            // 
            this.picLineParticular.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLineParticular.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLineParticular.Location = new System.Drawing.Point(161, 40);
            this.picLineParticular.Name = "picLineParticular";
            this.picLineParticular.Size = new System.Drawing.Size(500, 1);
            this.picLineParticular.TabIndex = 25;
            this.picLineParticular.TabStop = false;
            // 
            // lblHParticulars
            // 
            this.lblHParticulars.AutoSize = true;
            this.lblHParticulars.BackColor = System.Drawing.Color.Transparent;
            this.lblHParticulars.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHParticulars.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHParticulars.Location = new System.Drawing.Point(5, 31);
            this.lblHParticulars.Name = "lblHParticulars";
            this.lblHParticulars.Size = new System.Drawing.Size(158, 16);
            this.lblHParticulars.TabIndex = 24;
            this.lblHParticulars.Text = "Students\'s Particulars";
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(111, 104);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(182, 21);
            this.cmbClass.TabIndex = 23;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.cmbClass_SelectionChangeCommitted);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Location = new System.Drawing.Point(31, 104);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(32, 13);
            this.lblClass.TabIndex = 22;
            this.lblClass.Text = "Class";
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(111, 80);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(182, 21);
            this.cmbBranch.TabIndex = 21;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            this.lblBranch.Location = new System.Drawing.Point(31, 80);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(41, 13);
            this.lblBranch.TabIndex = 20;
            this.lblBranch.Text = "Branch";
            // 
            // lblSchool
            // 
            this.lblSchool.AutoSize = true;
            this.lblSchool.BackColor = System.Drawing.Color.Transparent;
            this.lblSchool.Location = new System.Drawing.Point(31, 56);
            this.lblSchool.Name = "lblSchool";
            this.lblSchool.Size = new System.Drawing.Size(40, 13);
            this.lblSchool.TabIndex = 19;
            this.lblSchool.Text = "School";
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(111, 56);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(182, 21);
            this.cmbInstitute.TabIndex = 18;
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            // 
            // grdMain
            // 
            this.grdMain.AllowUserToAddRows = false;
            this.grdMain.AllowUserToDeleteRows = false;
            this.grdMain.AllowUserToResizeColumns = false;
            this.grdMain.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdMain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdMain.BackgroundColor = System.Drawing.SystemColors.InactiveCaptionText;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grdMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdMain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.StdId,
            this.RollNo,
            this.StdName,
            this.FatherName,
            this.ColStatus,
            this.colRemarks});
            this.grdMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdMain.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.grdMain.Location = new System.Drawing.Point(0, 0);
            this.grdMain.MultiSelect = false;
            this.grdMain.Name = "grdMain";
            this.grdMain.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdMain.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.grdMain.RowHeadersVisible = false;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdMain.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.grdMain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdMain.Size = new System.Drawing.Size(885, 312);
            this.grdMain.TabIndex = 4;
            this.grdMain.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grdMain_CellPainting);
            this.grdMain.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grdMain_DataError);
            // 
            // tbpTeacher
            // 
            this.tbpTeacher.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.tbpTeacher.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpTeacher.Location = new System.Drawing.Point(4, 22);
            this.tbpTeacher.Name = "tbpTeacher";
            this.tbpTeacher.Padding = new System.Windows.Forms.Padding(3);
            this.tbpTeacher.Size = new System.Drawing.Size(891, 450);
            this.tbpTeacher.TabIndex = 1;
            this.tbpTeacher.Text = "Teacher";
            this.tbpTeacher.UseVisualStyleBackColor = true;
            // 
            // StdId
            // 
            this.StdId.HeaderText = "Id";
            this.StdId.Name = "StdId";
            this.StdId.Visible = false;
            // 
            // RollNo
            // 
            this.RollNo.HeaderText = "Roll No.";
            this.RollNo.Name = "RollNo";
            this.RollNo.ReadOnly = true;
            // 
            // StdName
            // 
            this.StdName.HeaderText = "Student";
            this.StdName.Name = "StdName";
            this.StdName.ReadOnly = true;
            this.StdName.Width = 200;
            // 
            // FatherName
            // 
            this.FatherName.HeaderText = "Father";
            this.FatherName.Name = "FatherName";
            this.FatherName.ReadOnly = true;
            this.FatherName.Width = 200;
            // 
            // ColStatus
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.NullValue = "Checked";
            this.ColStatus.DefaultCellStyle = dataGridViewCellStyle3;
            this.ColStatus.FalseValue = "Absent";
            this.ColStatus.HeaderText = "Status";
            this.ColStatus.IndeterminateValue = "";
            this.ColStatus.Name = "ColStatus";
            this.ColStatus.TrueValue = "Checked";
            this.ColStatus.Width = 50;
            // 
            // colRemarks
            // 
            this.colRemarks.HeaderText = "Remarks";
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.Width = 300;
            // 
            // frmManageStdDailyAttendanceGrid
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tbcMain);
            this.Controls.Add(this.btnMainBar);
            this.Controls.Add(this.picBar);
            this.Name = "frmManageStdDailyAttendanceGrid";
            this.Text = "Manage Student Attendance ";
            this.Load += new System.EventHandler(this.frmManageStdDailyAttendanceGrid_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picBar)).EndInit();
            this.tbcMain.ResumeLayout(false);
            this.tbpStudent.ResumeLayout(false);
            this.splt.Panel1.ResumeLayout(false);
            this.splt.Panel1.PerformLayout();
            this.splt.Panel2.ResumeLayout(false);
            this.splt.ResumeLayout(false);
            this.tlpStdAttendance.ResumeLayout(false);
            this.tlpStdAttendance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLineParticular)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdMain)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picBar;
        public System.Windows.Forms.Button btnMainBar;
        private System.Windows.Forms.TabControl tbcMain;
        private System.Windows.Forms.TabPage tbpStudent;
        private System.Windows.Forms.TabPage tbpTeacher;
        private System.Windows.Forms.SplitContainer splt;
        private System.Windows.Forms.PictureBox picLineParticular;
        private System.Windows.Forms.Label lblHParticulars;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblSchool;
        private System.Windows.Forms.ComboBox cmbInstitute;
        public System.Windows.Forms.DataGridView grdMain;
        private System.Windows.Forms.DateTimePicker dtpkDate;
        private System.Windows.Forms.ToolStrip tlpStdAttendance;
        private System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.DataGridViewTextBoxColumn StdId;
        private System.Windows.Forms.DataGridViewTextBoxColumn RollNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn StdName;
        private System.Windows.Forms.DataGridViewTextBoxColumn FatherName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks;
    }
}
