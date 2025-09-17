namespace EdoftExpress
{
    partial class frmManageSectionDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageSectionDetail));
            this.tbcInstitute = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtStdents = new System.Windows.Forms.TextBox();
            this.lblStudents = new System.Windows.Forms.Label();
            this.btnClass = new System.Windows.Forms.Button();
            this.btnBranch = new System.Windows.Forms.Button();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.txtSection = new System.Windows.Forms.TextBox();
            this.lblSection = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHSection = new System.Windows.Forms.Label();
            this.tlbSection = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tlpSection = new System.Windows.Forms.ToolTip(this.components);
            this.tbcInstitute.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tlbSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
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
            this.tbcInstitute.TabIndex = 14;
            this.tbcInstitute.TabStop = false;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpGeneral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpGeneral.Controls.Add(this.txtId);
            this.tbpGeneral.Controls.Add(this.txtDescription);
            this.tbpGeneral.Controls.Add(this.lblDescription);
            this.tbpGeneral.Controls.Add(this.txtStdents);
            this.tbpGeneral.Controls.Add(this.lblStudents);
            this.tbpGeneral.Controls.Add(this.btnClass);
            this.tbpGeneral.Controls.Add(this.btnBranch);
            this.tbpGeneral.Controls.Add(this.btnAddInstitute);
            this.tbpGeneral.Controls.Add(this.cmbInstitute);
            this.tbpGeneral.Controls.Add(this.lblInstitute);
            this.tbpGeneral.Controls.Add(this.cmbBranch);
            this.tbpGeneral.Controls.Add(this.lblBranch);
            this.tbpGeneral.Controls.Add(this.cmbClass);
            this.tbpGeneral.Controls.Add(this.lblClass);
            this.tbpGeneral.Controls.Add(this.txtSection);
            this.tbpGeneral.Controls.Add(this.lblSection);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHSection);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGeneral.Size = new System.Drawing.Size(891, 434);
            this.tbpGeneral.TabIndex = 0;
            this.tbpGeneral.Text = "General";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(719, 2);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 37;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(156, 159);
            this.txtDescription.MaxLength = 995;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(241, 69);
            this.txtDescription.TabIndex = 8;
            this.txtDescription.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Location = new System.Drawing.Point(16, 163);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(60, 13);
            this.lblDescription.TabIndex = 21;
            this.lblDescription.Text = "Description";
            // 
            // txtStdents
            // 
            this.txtStdents.Location = new System.Drawing.Point(156, 137);
            this.txtStdents.MaxLength = 5;
            this.txtStdents.Name = "txtStdents";
            this.txtStdents.Size = new System.Drawing.Size(241, 20);
            this.txtStdents.TabIndex = 7;
            this.txtStdents.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtStdents.Validating += new System.ComponentModel.CancelEventHandler(this.txtStdents_Validating);
            // 
            // lblStudents
            // 
            this.lblStudents.AutoSize = true;
            this.lblStudents.BackColor = System.Drawing.Color.Transparent;
            this.lblStudents.Location = new System.Drawing.Point(16, 141);
            this.lblStudents.Name = "lblStudents";
            this.lblStudents.Size = new System.Drawing.Size(108, 13);
            this.lblStudents.TabIndex = 19;
            this.lblStudents.Text = "Total No. of Students";
            // 
            // btnClass
            // 
            this.btnClass.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClass.BackgroundImage")));
            this.btnClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClass.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnClass.Location = new System.Drawing.Point(372, 92);
            this.btnClass.Name = "btnClass";
            this.btnClass.Size = new System.Drawing.Size(25, 21);
            this.btnClass.TabIndex = 5;
            this.tlpSection.SetToolTip(this.btnClass, "Add Class.");
            this.btnClass.UseVisualStyleBackColor = true;
            this.btnClass.Click += new System.EventHandler(this.btnClass_Click);
            // 
            // btnBranch
            // 
            this.btnBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBranch.BackgroundImage")));
            this.btnBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnBranch.Location = new System.Drawing.Point(372, 69);
            this.btnBranch.Name = "btnBranch";
            this.btnBranch.Size = new System.Drawing.Size(25, 21);
            this.btnBranch.TabIndex = 3;
            this.tlpSection.SetToolTip(this.btnBranch, "Add Branch.");
            this.btnBranch.UseVisualStyleBackColor = true;
            this.btnBranch.Click += new System.EventHandler(this.btnBranch_Click);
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
            this.tlpSection.SetToolTip(this.btnAddInstitute, "Add Institute.");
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
            this.lblInstitute.Location = new System.Drawing.Point(16, 50);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(51, 13);
            this.lblInstitute.TabIndex = 18;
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
            this.lblBranch.Location = new System.Drawing.Point(16, 73);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(48, 13);
            this.lblBranch.TabIndex = 16;
            this.lblBranch.Text = "Branch *";
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(156, 92);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(214, 21);
            this.cmbClass.TabIndex = 4;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.cmbClass_SelectionChangeCommitted);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Location = new System.Drawing.Point(16, 96);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(39, 13);
            this.lblClass.TabIndex = 12;
            this.lblClass.Text = "Class *";
            // 
            // txtSection
            // 
            this.txtSection.Location = new System.Drawing.Point(156, 115);
            this.txtSection.MaxLength = 20;
            this.txtSection.Name = "txtSection";
            this.txtSection.Size = new System.Drawing.Size(241, 20);
            this.txtSection.TabIndex = 6;
            this.txtSection.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtSection.Validating += new System.ComponentModel.CancelEventHandler(this.txtSection_Validating);
            // 
            // lblSection
            // 
            this.lblSection.AutoSize = true;
            this.lblSection.BackColor = System.Drawing.Color.Transparent;
            this.lblSection.Location = new System.Drawing.Point(16, 119);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(50, 13);
            this.lblSection.TabIndex = 2;
            this.lblSection.Text = "Section *";
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(59, 28);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(760, 1);
            this.picLine.TabIndex = 1;
            this.picLine.TabStop = false;
            // 
            // lblHSection
            // 
            this.lblHSection.AutoSize = true;
            this.lblHSection.BackColor = System.Drawing.Color.Transparent;
            this.lblHSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHSection.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHSection.Location = new System.Drawing.Point(0, 18);
            this.lblHSection.Name = "lblHSection";
            this.lblHSection.Size = new System.Drawing.Size(60, 16);
            this.lblHSection.TabIndex = 0;
            this.lblHSection.Text = "Section";
            // 
            // tlbSection
            // 
            this.tlbSection.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbSection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbSection.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbSection.Location = new System.Drawing.Point(0, 94);
            this.tlbSection.Name = "tlbSection";
            this.tlbSection.Size = new System.Drawing.Size(899, 25);
            this.tlbSection.TabIndex = 17;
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
            // frmManageSectionDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbSection);
            this.Controls.Add(this.tbcInstitute);
            this.Name = "frmManageSectionDetail";
            this.Text = "Section Manage";
            this.Load += new System.EventHandler(this.frmManageSectionDetail_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageSectionDetail_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageSectionDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcInstitute, 0);
            this.Controls.SetChildIndex(this.tlbSection, 0);
            this.tbcInstitute.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tlbSection.ResumeLayout(false);
            this.tlbSection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcInstitute;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.TextBox txtSection;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHSection;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.TextBox txtStdents;
        private System.Windows.Forms.Label lblStudents;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.ToolStrip tlbSection;
        public System.Windows.Forms.ToolStripButton btnSave;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.ToolTip tlpSection;
        public System.Windows.Forms.ComboBox cmbClass;
        public System.Windows.Forms.ComboBox cmbBranch;
        public System.Windows.Forms.ComboBox cmbInstitute;
        public System.Windows.Forms.Button btnClass;
        public System.Windows.Forms.Button btnBranch;
        public System.Windows.Forms.Button btnAddInstitute;
        public System.Windows.Forms.ToolStripButton btnSaveandNew;
    }
}
