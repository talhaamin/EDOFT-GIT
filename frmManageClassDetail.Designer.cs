namespace EdoftExpress
{
    partial class frmManageClassDetail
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageClassDetail));
            this.tbcInstitute = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.txtSections = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtStudentPerSection = new System.Windows.Forms.TextBox();
            this.lblStudentAvg = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtStudents = new System.Windows.Forms.TextBox();
            this.lblStudent = new System.Windows.Forms.Label();
            this.lblSections = new System.Windows.Forms.Label();
            this.btnAddBranch = new System.Windows.Forms.Button();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHClass = new System.Windows.Forms.Label();
            this.txtClass = new System.Windows.Forms.TextBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblTotalSection = new System.Windows.Forms.Label();
            this.tlbClass = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tlpClass = new System.Windows.Forms.ToolTip(this.components);
            this.tbcInstitute.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tlbClass.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.TabIndex = 0;
            // 
            // tbcInstitute
            // 
            this.tbcInstitute.Controls.Add(this.tbpGeneral);
            this.tbcInstitute.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcInstitute.HotTrack = true;
            this.tbcInstitute.Location = new System.Drawing.Point(0, 94);
            this.tbcInstitute.Name = "tbcInstitute";
            this.tbcInstitute.SelectedIndex = 0;
            this.tbcInstitute.Size = new System.Drawing.Size(899, 460);
            this.tbcInstitute.TabIndex = 13;
            this.tbcInstitute.TabStop = false;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpGeneral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpGeneral.Controls.Add(this.txtSections);
            this.tbpGeneral.Controls.Add(this.txtId);
            this.tbpGeneral.Controls.Add(this.txtStudentPerSection);
            this.tbpGeneral.Controls.Add(this.lblStudentAvg);
            this.tbpGeneral.Controls.Add(this.txtDescription);
            this.tbpGeneral.Controls.Add(this.lblDescription);
            this.tbpGeneral.Controls.Add(this.txtStudents);
            this.tbpGeneral.Controls.Add(this.lblStudent);
            this.tbpGeneral.Controls.Add(this.lblSections);
            this.tbpGeneral.Controls.Add(this.btnAddBranch);
            this.tbpGeneral.Controls.Add(this.btnAddInstitute);
            this.tbpGeneral.Controls.Add(this.cmbInstitute);
            this.tbpGeneral.Controls.Add(this.lblInstitute);
            this.tbpGeneral.Controls.Add(this.cmbBranch);
            this.tbpGeneral.Controls.Add(this.lblBranch);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHClass);
            this.tbpGeneral.Controls.Add(this.txtClass);
            this.tbpGeneral.Controls.Add(this.lblClass);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGeneral.Size = new System.Drawing.Size(891, 434);
            this.tbpGeneral.TabIndex = 0;
            this.tbpGeneral.Text = "General";
            // 
            // txtSections
            // 
            this.txtSections.Location = new System.Drawing.Point(156, 114);
            this.txtSections.MaxLength = 3;
            this.txtSections.Name = "txtSections";
            this.txtSections.Size = new System.Drawing.Size(241, 20);
            this.txtSections.TabIndex = 5;
            this.txtSections.Text = "0";
            this.txtSections.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtSections.Validating += new System.ComponentModel.CancelEventHandler(this.Integer_Validating);
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(719, 6);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 22;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // txtStudentPerSection
            // 
            this.txtStudentPerSection.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtStudentPerSection.Location = new System.Drawing.Point(156, 158);
            this.txtStudentPerSection.MaxLength = 5;
            this.txtStudentPerSection.Name = "txtStudentPerSection";
            this.txtStudentPerSection.ReadOnly = true;
            this.txtStudentPerSection.Size = new System.Drawing.Size(241, 20);
            this.txtStudentPerSection.TabIndex = 7;
            this.txtStudentPerSection.Text = "0";
            this.txtStudentPerSection.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtStudentPerSection.Validating += new System.ComponentModel.CancelEventHandler(this.Integer_Validating);
            // 
            // lblStudentAvg
            // 
            this.lblStudentAvg.AutoSize = true;
            this.lblStudentAvg.BackColor = System.Drawing.Color.Transparent;
            this.lblStudentAvg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblStudentAvg.ForeColor = System.Drawing.Color.Black;
            this.lblStudentAvg.Location = new System.Drawing.Point(16, 158);
            this.lblStudentAvg.Name = "lblStudentAvg";
            this.lblStudentAvg.Size = new System.Drawing.Size(138, 13);
            this.lblStudentAvg.TabIndex = 20;
            this.lblStudentAvg.Text = "No. of Students per Section";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(156, 180);
            this.txtDescription.MaxLength = 195;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(241, 69);
            this.txtDescription.TabIndex = 8;
            this.txtDescription.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblDescription.ForeColor = System.Drawing.Color.Black;
            this.lblDescription.Location = new System.Drawing.Point(16, 180);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(60, 13);
            this.lblDescription.TabIndex = 18;
            this.lblDescription.Text = "Description";
            // 
            // txtStudents
            // 
            this.txtStudents.Location = new System.Drawing.Point(156, 136);
            this.txtStudents.MaxLength = 5;
            this.txtStudents.Name = "txtStudents";
            this.txtStudents.Size = new System.Drawing.Size(241, 20);
            this.txtStudents.TabIndex = 6;
            this.txtStudents.Text = "0";
            this.txtStudents.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtStudents.Validating += new System.ComponentModel.CancelEventHandler(this.Integer_Validating);
            // 
            // lblStudent
            // 
            this.lblStudent.AutoSize = true;
            this.lblStudent.BackColor = System.Drawing.Color.Transparent;
            this.lblStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblStudent.ForeColor = System.Drawing.Color.Black;
            this.lblStudent.Location = new System.Drawing.Point(16, 136);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(108, 13);
            this.lblStudent.TabIndex = 16;
            this.lblStudent.Text = "Total No. of Students";
            // 
            // lblSections
            // 
            this.lblSections.AutoSize = true;
            this.lblSections.BackColor = System.Drawing.Color.Transparent;
            this.lblSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblSections.ForeColor = System.Drawing.Color.Black;
            this.lblSections.Location = new System.Drawing.Point(16, 114);
            this.lblSections.Name = "lblSections";
            this.lblSections.Size = new System.Drawing.Size(107, 13);
            this.lblSections.TabIndex = 14;
            this.lblSections.Text = "Total No. of Sections";
            // 
            // btnAddBranch
            // 
            this.btnAddBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddBranch.BackgroundImage")));
            this.btnAddBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddBranch.Location = new System.Drawing.Point(372, 69);
            this.btnAddBranch.Name = "btnAddBranch";
            this.btnAddBranch.Size = new System.Drawing.Size(25, 21);
            this.btnAddBranch.TabIndex = 3;
            this.tlpClass.SetToolTip(this.btnAddBranch, "Add Branch.");
            this.btnAddBranch.UseVisualStyleBackColor = true;
            this.btnAddBranch.Click += new System.EventHandler(this.btnAddBranch_Click);
            // 
            // btnAddInstitute
            // 
            this.btnAddInstitute.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddInstitute.BackgroundImage")));
            this.btnAddInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddInstitute.Location = new System.Drawing.Point(372, 46);
            this.btnAddInstitute.Name = "btnAddInstitute";
            this.btnAddInstitute.Size = new System.Drawing.Size(25, 21);
            this.btnAddInstitute.TabIndex = 1;
            this.tlpClass.SetToolTip(this.btnAddInstitute, "Add Institute.");
            this.btnAddInstitute.UseVisualStyleBackColor = true;
            this.btnAddInstitute.Click += new System.EventHandler(this.btnAddInstitute_Click);
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(156, 46);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(214, 21);
            this.cmbInstitute.TabIndex = 0;
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Location = new System.Drawing.Point(16, 46);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(51, 13);
            this.lblInstitute.TabIndex = 13;
            this.lblInstitute.Text = "Institute *";
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(156, 69);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(214, 21);
            this.cmbBranch.TabIndex = 2;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            this.lblBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.Black;
            this.lblBranch.Location = new System.Drawing.Point(16, 69);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(48, 13);
            this.lblBranch.TabIndex = 10;
            this.lblBranch.Text = "Branch *";
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(43, 28);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(776, 1);
            this.picLine.TabIndex = 8;
            this.picLine.TabStop = false;
            // 
            // lblHClass
            // 
            this.lblHClass.AutoSize = true;
            this.lblHClass.BackColor = System.Drawing.Color.Transparent;
            this.lblHClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHClass.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHClass.Location = new System.Drawing.Point(0, 18);
            this.lblHClass.Name = "lblHClass";
            this.lblHClass.Size = new System.Drawing.Size(47, 16);
            this.lblHClass.TabIndex = 7;
            this.lblHClass.Text = "Class";
            // 
            // txtClass
            // 
            this.txtClass.Location = new System.Drawing.Point(156, 92);
            this.txtClass.MaxLength = 45;
            this.txtClass.Name = "txtClass";
            this.txtClass.Size = new System.Drawing.Size(241, 20);
            this.txtClass.TabIndex = 4;
            this.txtClass.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtClass.Validating += new System.ComponentModel.CancelEventHandler(this.txtClass_Validating);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblClass.ForeColor = System.Drawing.Color.Black;
            this.lblClass.Location = new System.Drawing.Point(16, 92);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(39, 13);
            this.lblClass.TabIndex = 4;
            this.lblClass.Text = "Class *";
            // 
            // lblTotalSection
            // 
            this.lblTotalSection.AutoSize = true;
            this.lblTotalSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblTotalSection.ForeColor = System.Drawing.Color.Black;
            this.lblTotalSection.Location = new System.Drawing.Point(16, 121);
            this.lblTotalSection.Name = "lblTotalSection";
            this.lblTotalSection.Size = new System.Drawing.Size(107, 13);
            this.lblTotalSection.TabIndex = 14;
            this.lblTotalSection.Text = "Total No. of Sections";
            // 
            // tlbClass
            // 
            this.tlbClass.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbClass.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbClass.Location = new System.Drawing.Point(0, 94);
            this.tlbClass.Name = "tlbClass";
            this.tlbClass.Size = new System.Drawing.Size(899, 25);
            this.tlbClass.TabIndex = 15;
            // 
            // btnSave
            // 
            this.btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(35, 22);
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // btnSaveandNew
            // 
            this.btnSaveandNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveandNew.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveandNew.Image")));
            this.btnSaveandNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveandNew.Name = "btnSaveandNew";
            this.btnSaveandNew.Size = new System.Drawing.Size(80, 22);
            this.btnSaveandNew.Text = "Save and Ne&w";
            this.btnSaveandNew.Click += new System.EventHandler(this.btnSaveandNew_Click);
            // 
            // btnSaveNew
            // 
            this.btnSaveNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveNew.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveNew.Image")));
            this.btnSaveNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveNew.Name = "btnSaveNew";
            this.btnSaveNew.Size = new System.Drawing.Size(74, 22);
            this.btnSaveNew.Text = "Save As &New";
            this.btnSaveNew.Click += new System.EventHandler(this.btnSaveNew_Click);
            // 
            // btnSaveClose
            // 
            this.btnSaveClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveClose.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveClose.Image")));
            this.btnSaveClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveClose.Name = "btnSaveClose";
            this.btnSaveClose.Size = new System.Drawing.Size(85, 22);
            this.btnSaveClose.Text = "&Save and &Close";
            this.btnSaveClose.ToolTipText = "Save and Close";
            this.btnSaveClose.Click += new System.EventHandler(this.btnSaveClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDelete.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.Image")));
            this.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(42, 22);
            this.btnDelete.Text = "&Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(37, 22);
            this.btnClose.Text = "C&lose";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // frmManageClassDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbClass);
            this.Controls.Add(this.tbcInstitute);
            this.Name = "frmManageClassDetail";
            this.Text = " Class Manage";
            this.Load += new System.EventHandler(this.frmManageClassDetail_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageClassDetail_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageClassDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcInstitute, 0);
            this.Controls.SetChildIndex(this.tlbClass, 0);
            this.tbcInstitute.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tlbClass.ResumeLayout(false);
            this.tlbClass.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcInstitute;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHClass;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblSections;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtStudents;
        private System.Windows.Forms.Label lblStudent;

        private System.Windows.Forms.Label lblTotalSection;

    





        private System.Windows.Forms.TextBox txtStudentPerSection;
        private System.Windows.Forms.Label lblStudentAvg;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtSections;
        private System.Windows.Forms.ToolStrip tlbClass;
        public System.Windows.Forms.ToolStripButton btnSave;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.ToolTip tlpClass;
        public System.Windows.Forms.ComboBox cmbBranch;
        public System.Windows.Forms.ComboBox cmbInstitute;
        public System.Windows.Forms.Button btnAddBranch;
        public System.Windows.Forms.Button btnAddInstitute;
        public System.Windows.Forms.ToolStripButton btnSaveandNew;
    }
}
