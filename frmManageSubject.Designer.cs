namespace EdoftExpress
{
    partial class frmManageSubject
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageSubject));
            this.tbcSubject = new System.Windows.Forms.TabControl();
            this.tbpSubject = new System.Windows.Forms.TabPage();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtSubjectCode = new System.Windows.Forms.TextBox();
            this.lblSubjectCode = new System.Windows.Forms.Label();
            this.btnClass = new System.Windows.Forms.Button();
            this.btnBranch = new System.Windows.Forms.Button();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.txtSubject = new System.Windows.Forms.TextBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHSubject = new System.Windows.Forms.Label();
            this.tlbSubject = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.tbcSubject.SuspendLayout();
            this.tbpSubject.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tlbSubject.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcSubject
            // 
            this.tbcSubject.Controls.Add(this.tbpSubject);
            this.tbcSubject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcSubject.Location = new System.Drawing.Point(0, 94);
            this.tbcSubject.Name = "tbcSubject";
            this.tbcSubject.SelectedIndex = 0;
            this.tbcSubject.Size = new System.Drawing.Size(899, 460);
            this.tbcSubject.TabIndex = 6;
            // 
            // tbpSubject
            // 
            this.tbpSubject.BackColor = System.Drawing.Color.White;
            this.tbpSubject.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpSubject.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpSubject.Controls.Add(this.txtId);
            this.tbpSubject.Controls.Add(this.txtDescription);
            this.tbpSubject.Controls.Add(this.lblDescription);
            this.tbpSubject.Controls.Add(this.txtSubjectCode);
            this.tbpSubject.Controls.Add(this.lblSubjectCode);
            this.tbpSubject.Controls.Add(this.btnClass);
            this.tbpSubject.Controls.Add(this.btnBranch);
            this.tbpSubject.Controls.Add(this.btnAddInstitute);
            this.tbpSubject.Controls.Add(this.cmbInstitute);
            this.tbpSubject.Controls.Add(this.lblInstitute);
            this.tbpSubject.Controls.Add(this.cmbBranch);
            this.tbpSubject.Controls.Add(this.lblBranch);
            this.tbpSubject.Controls.Add(this.cmbClass);
            this.tbpSubject.Controls.Add(this.lblClass);
            this.tbpSubject.Controls.Add(this.txtSubject);
            this.tbpSubject.Controls.Add(this.lblSubject);
            this.tbpSubject.Controls.Add(this.picLine);
            this.tbpSubject.Controls.Add(this.lblHSubject);
            this.tbpSubject.Location = new System.Drawing.Point(4, 22);
            this.tbpSubject.Name = "tbpSubject";
            this.tbpSubject.Padding = new System.Windows.Forms.Padding(3);
            this.tbpSubject.Size = new System.Drawing.Size(891, 434);
            this.tbpSubject.TabIndex = 0;
            this.tbpSubject.Text = "tabPage1";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(723, 3);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 55;
            this.txtId.TabStop = false;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(160, 160);
            this.txtDescription.MaxLength = 995;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(241, 69);
            this.txtDescription.TabIndex = 5;
            this.txtDescription.TextChanged += new System.EventHandler(this.txtSubject_TextChanged);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Location = new System.Drawing.Point(20, 164);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(60, 13);
            this.lblDescription.TabIndex = 54;
            this.lblDescription.Text = "Description";
            // 
            // txtSubjectCode
            // 
            this.txtSubjectCode.Location = new System.Drawing.Point(160, 138);
            this.txtSubjectCode.MaxLength = 5;
            this.txtSubjectCode.Name = "txtSubjectCode";
            this.txtSubjectCode.Size = new System.Drawing.Size(241, 20);
            this.txtSubjectCode.TabIndex = 4;
            this.txtSubjectCode.TextChanged += new System.EventHandler(this.txtSubject_TextChanged);
            // 
            // lblSubjectCode
            // 
            this.lblSubjectCode.AutoSize = true;
            this.lblSubjectCode.BackColor = System.Drawing.Color.Transparent;
            this.lblSubjectCode.Location = new System.Drawing.Point(20, 142);
            this.lblSubjectCode.Name = "lblSubjectCode";
            this.lblSubjectCode.Size = new System.Drawing.Size(71, 13);
            this.lblSubjectCode.TabIndex = 53;
            this.lblSubjectCode.Text = "Subject Code";
            // 
            // btnClass
            // 
            this.btnClass.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClass.BackgroundImage")));
            this.btnClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClass.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnClass.Location = new System.Drawing.Point(376, 93);
            this.btnClass.Name = "btnClass";
            this.btnClass.Size = new System.Drawing.Size(25, 21);
            this.btnClass.TabIndex = 46;
            this.btnClass.TabStop = false;
            this.btnClass.UseVisualStyleBackColor = true;
            this.btnClass.Click += new System.EventHandler(this.btnClass_Click);
            // 
            // btnBranch
            // 
            this.btnBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBranch.BackgroundImage")));
            this.btnBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnBranch.Location = new System.Drawing.Point(376, 70);
            this.btnBranch.Name = "btnBranch";
            this.btnBranch.Size = new System.Drawing.Size(25, 21);
            this.btnBranch.TabIndex = 44;
            this.btnBranch.TabStop = false;
            this.btnBranch.UseVisualStyleBackColor = true;
            this.btnBranch.Click += new System.EventHandler(this.btnBranch_Click);
            // 
            // btnAddInstitute
            // 
            this.btnAddInstitute.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddInstitute.BackgroundImage")));
            this.btnAddInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddInstitute.Location = new System.Drawing.Point(376, 47);
            this.btnAddInstitute.Name = "btnAddInstitute";
            this.btnAddInstitute.Size = new System.Drawing.Size(25, 21);
            this.btnAddInstitute.TabIndex = 41;
            this.btnAddInstitute.TabStop = false;
            this.btnAddInstitute.UseVisualStyleBackColor = true;
            this.btnAddInstitute.Click += new System.EventHandler(this.btnAddInstitute_Click);
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(160, 47);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(214, 21);
            this.cmbInstitute.TabIndex = 0;
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Location = new System.Drawing.Point(20, 51);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(51, 13);
            this.lblInstitute.TabIndex = 52;
            this.lblInstitute.Text = "Institute *";
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(160, 70);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(214, 21);
            this.cmbBranch.TabIndex = 1;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            this.lblBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.Black;
            this.lblBranch.Location = new System.Drawing.Point(20, 74);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(48, 13);
            this.lblBranch.TabIndex = 51;
            this.lblBranch.Text = "Branch *";
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(160, 93);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(214, 21);
            this.cmbClass.TabIndex = 2;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.cmbClass_SelectionChangeCommitted);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Location = new System.Drawing.Point(20, 97);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(39, 13);
            this.lblClass.TabIndex = 50;
            this.lblClass.Text = "Class *";
            // 
            // txtSubject
            // 
            this.txtSubject.Location = new System.Drawing.Point(160, 116);
            this.txtSubject.MaxLength = 20;
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(241, 20);
            this.txtSubject.TabIndex = 3;
            this.txtSubject.TextChanged += new System.EventHandler(this.txtSubject_TextChanged);
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.BackColor = System.Drawing.Color.Transparent;
            this.lblSubject.Location = new System.Drawing.Point(20, 120);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(50, 13);
            this.lblSubject.TabIndex = 43;
            this.lblSubject.Text = "Subject *";
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(63, 29);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(760, 1);
            this.picLine.TabIndex = 40;
            this.picLine.TabStop = false;
            // 
            // lblHSubject
            // 
            this.lblHSubject.AutoSize = true;
            this.lblHSubject.BackColor = System.Drawing.Color.Transparent;
            this.lblHSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHSubject.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHSubject.Location = new System.Drawing.Point(4, 19);
            this.lblHSubject.Name = "lblHSubject";
            this.lblHSubject.Size = new System.Drawing.Size(60, 16);
            this.lblHSubject.TabIndex = 38;
            this.lblHSubject.Text = "Subject";
            // 
            // tlbSubject
            // 
            this.tlbSubject.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbSubject.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbSubject.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbSubject.Location = new System.Drawing.Point(0, 94);
            this.tlbSubject.Name = "tlbSubject";
            this.tlbSubject.Size = new System.Drawing.Size(899, 25);
            this.tlbSubject.TabIndex = 18;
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
            // frmManageSubject
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbSubject);
            this.Controls.Add(this.tbcSubject);
            this.Name = "frmManageSubject";
            this.Text = "Manage Subject";
            this.Load += new System.EventHandler(this.frmManageSubject_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageSubject_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageSubject_FormClosing);
            this.Controls.SetChildIndex(this.tbcSubject, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tlbSubject, 0);
            this.tbcSubject.ResumeLayout(false);
            this.tbpSubject.ResumeLayout(false);
            this.tbpSubject.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tlbSubject.ResumeLayout(false);
            this.tlbSubject.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcSubject;
        private System.Windows.Forms.TabPage tbpSubject;
        private System.Windows.Forms.ToolStrip tlbSubject;
        public System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnSaveandNew;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtSubjectCode;
        private System.Windows.Forms.Label lblSubjectCode;
        private System.Windows.Forms.Button btnClass;
        private System.Windows.Forms.Button btnBranch;
        private System.Windows.Forms.Button btnAddInstitute;
        private System.Windows.Forms.ComboBox cmbInstitute;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHSubject;
        private System.Windows.Forms.ToolStripButton btnDelete;



    }
}
