namespace EdoftExpress
{
    partial class frmManageFeesTypeDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageFeesTypeDetail));
            this.tbcFees = new System.Windows.Forms.TabControl();
            this.tbpFeesType = new System.Windows.Forms.TabPage();
            this.txtLateFees = new System.Windows.Forms.TextBox();
            this.lblLateFees = new System.Windows.Forms.Label();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.btnAddBranch = new System.Windows.Forms.Button();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.btnAddClass = new System.Windows.Forms.Button();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.Class = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbtnFixedAmount = new System.Windows.Forms.RadioButton();
            this.rdbtVariableAmount = new System.Windows.Forms.RadioButton();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.btnAddFeesClassified = new System.Windows.Forms.Button();
            this.cmbFeesClassified = new System.Windows.Forms.ComboBox();
            this.lblClassified = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHFeesType = new System.Windows.Forms.Label();
            this.txtFeesType = new System.Windows.Forms.TextBox();
            this.lblFeesType = new System.Windows.Forms.Label();
            this.tlbInstitute = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.tbcFees.SuspendLayout();
            this.tbpFeesType.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tlbInstitute.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcFees
            // 
            this.tbcFees.Controls.Add(this.tbpFeesType);
            this.tbcFees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcFees.Location = new System.Drawing.Point(0, 94);
            this.tbcFees.Name = "tbcFees";
            this.tbcFees.SelectedIndex = 0;
            this.tbcFees.Size = new System.Drawing.Size(899, 460);
            this.tbcFees.TabIndex = 4;
            this.tbcFees.TabStop = false;
            // 
            // tbpFeesType
            // 
            this.tbpFeesType.BackColor = System.Drawing.Color.White;
            this.tbpFeesType.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpFeesType.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpFeesType.Controls.Add(this.txtLateFees);
            this.tbpFeesType.Controls.Add(this.lblLateFees);
            this.tbpFeesType.Controls.Add(this.btnAddInstitute);
            this.tbpFeesType.Controls.Add(this.cmbInstitute);
            this.tbpFeesType.Controls.Add(this.lblInstitute);
            this.tbpFeesType.Controls.Add(this.btnAddBranch);
            this.tbpFeesType.Controls.Add(this.cmbBranch);
            this.tbpFeesType.Controls.Add(this.lblBranch);
            this.tbpFeesType.Controls.Add(this.btnAddClass);
            this.tbpFeesType.Controls.Add(this.cmbClass);
            this.tbpFeesType.Controls.Add(this.Class);
            this.tbpFeesType.Controls.Add(this.groupBox1);
            this.tbpFeesType.Controls.Add(this.txtAmount);
            this.tbpFeesType.Controls.Add(this.lblAmount);
            this.tbpFeesType.Controls.Add(this.btnAddFeesClassified);
            this.tbpFeesType.Controls.Add(this.cmbFeesClassified);
            this.tbpFeesType.Controls.Add(this.lblClassified);
            this.tbpFeesType.Controls.Add(this.txtId);
            this.tbpFeesType.Controls.Add(this.picLine);
            this.tbpFeesType.Controls.Add(this.lblHFeesType);
            this.tbpFeesType.Controls.Add(this.txtFeesType);
            this.tbpFeesType.Controls.Add(this.lblFeesType);
            this.tbpFeesType.Location = new System.Drawing.Point(4, 22);
            this.tbpFeesType.Name = "tbpFeesType";
            this.tbpFeesType.Padding = new System.Windows.Forms.Padding(3);
            this.tbpFeesType.Size = new System.Drawing.Size(891, 434);
            this.tbpFeesType.TabIndex = 3;
            this.tbpFeesType.Text = "Fees Type";
            // 
            // txtLateFees
            // 
            this.txtLateFees.Location = new System.Drawing.Point(156, 221);
            this.txtLateFees.Name = "txtLateFees";
            this.txtLateFees.Size = new System.Drawing.Size(241, 20);
            this.txtLateFees.TabIndex = 41;
            this.txtLateFees.Text = "0";
            // 
            // lblLateFees
            // 
            this.lblLateFees.AutoSize = true;
            this.lblLateFees.BackColor = System.Drawing.Color.Transparent;
            this.lblLateFees.Location = new System.Drawing.Point(16, 226);
            this.lblLateFees.Name = "lblLateFees";
            this.lblLateFees.Size = new System.Drawing.Size(117, 13);
            this.lblLateFees.TabIndex = 42;
            this.lblLateFees.Text = "Penality after Due Date";
            // 
            // btnAddInstitute
            // 
            this.btnAddInstitute.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddInstitute.BackgroundImage")));
            this.btnAddInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddInstitute.Location = new System.Drawing.Point(372, 48);
            this.btnAddInstitute.Name = "btnAddInstitute";
            this.btnAddInstitute.Size = new System.Drawing.Size(25, 21);
            this.btnAddInstitute.TabIndex = 40;
            this.btnAddInstitute.UseVisualStyleBackColor = true;
            this.btnAddInstitute.Click += new System.EventHandler(this.btnAddInstitute_Click);
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(156, 48);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(214, 21);
            this.cmbInstitute.TabIndex = 38;
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Location = new System.Drawing.Point(16, 52);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(44, 13);
            this.lblInstitute.TabIndex = 39;
            this.lblInstitute.Text = "Institute";
            // 
            // btnAddBranch
            // 
            this.btnAddBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddBranch.BackgroundImage")));
            this.btnAddBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddBranch.Location = new System.Drawing.Point(372, 72);
            this.btnAddBranch.Name = "btnAddBranch";
            this.btnAddBranch.Size = new System.Drawing.Size(25, 21);
            this.btnAddBranch.TabIndex = 37;
            this.btnAddBranch.UseVisualStyleBackColor = true;
            this.btnAddBranch.Click += new System.EventHandler(this.btnAddBranch_Click);
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(156, 72);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(214, 21);
            this.cmbBranch.TabIndex = 35;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            this.lblBranch.Location = new System.Drawing.Point(16, 77);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(41, 13);
            this.lblBranch.TabIndex = 36;
            this.lblBranch.Text = "Branch";
            // 
            // btnAddClass
            // 
            this.btnAddClass.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddClass.BackgroundImage")));
            this.btnAddClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClass.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddClass.Location = new System.Drawing.Point(372, 96);
            this.btnAddClass.Name = "btnAddClass";
            this.btnAddClass.Size = new System.Drawing.Size(25, 21);
            this.btnAddClass.TabIndex = 34;
            this.btnAddClass.UseVisualStyleBackColor = true;
            this.btnAddClass.Click += new System.EventHandler(this.btnAddClass_Click);
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(156, 96);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(214, 21);
            this.cmbClass.TabIndex = 32;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.cmbClass_SelectionChangeCommitted);
            // 
            // Class
            // 
            this.Class.AutoSize = true;
            this.Class.BackColor = System.Drawing.Color.Transparent;
            this.Class.Location = new System.Drawing.Point(16, 100);
            this.Class.Name = "Class";
            this.Class.Size = new System.Drawing.Size(50, 13);
            this.Class.TabIndex = 33;
            this.Class.Text = "For Class";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbtnFixedAmount);
            this.groupBox1.Controls.Add(this.rdbtVariableAmount);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Location = new System.Drawing.Point(156, 187);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(241, 28);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            // 
            // rdbtnFixedAmount
            // 
            this.rdbtnFixedAmount.AutoSize = true;
            this.rdbtnFixedAmount.Checked = true;
            this.rdbtnFixedAmount.Location = new System.Drawing.Point(6, 10);
            this.rdbtnFixedAmount.Name = "rdbtnFixedAmount";
            this.rdbtnFixedAmount.Size = new System.Drawing.Size(89, 17);
            this.rdbtnFixedAmount.TabIndex = 27;
            this.rdbtnFixedAmount.TabStop = true;
            this.rdbtnFixedAmount.Text = "Fixed Amount";
            this.rdbtnFixedAmount.UseVisualStyleBackColor = true;
            // 
            // rdbtVariableAmount
            // 
            this.rdbtVariableAmount.AutoSize = true;
            this.rdbtVariableAmount.Location = new System.Drawing.Point(101, 10);
            this.rdbtVariableAmount.Name = "rdbtVariableAmount";
            this.rdbtVariableAmount.Size = new System.Drawing.Size(102, 17);
            this.rdbtVariableAmount.TabIndex = 28;
            this.rdbtVariableAmount.Text = "Variable Amount";
            this.rdbtVariableAmount.UseVisualStyleBackColor = true;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(156, 167);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(241, 20);
            this.txtAmount.TabIndex = 2;
            this.txtAmount.Text = "0";
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.BackColor = System.Drawing.Color.Transparent;
            this.lblAmount.Location = new System.Drawing.Point(16, 172);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(43, 13);
            this.lblAmount.TabIndex = 30;
            this.lblAmount.Text = "Amount";
            // 
            // btnAddFeesClassified
            // 
            this.btnAddFeesClassified.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddFeesClassified.BackgroundImage")));
            this.btnAddFeesClassified.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddFeesClassified.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFeesClassified.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddFeesClassified.Location = new System.Drawing.Point(372, 143);
            this.btnAddFeesClassified.Name = "btnAddFeesClassified";
            this.btnAddFeesClassified.Size = new System.Drawing.Size(25, 21);
            this.btnAddFeesClassified.TabIndex = 26;
            this.btnAddFeesClassified.UseVisualStyleBackColor = true;
            this.btnAddFeesClassified.Click += new System.EventHandler(this.btnAddFeesClassified_Click);
            // 
            // cmbFeesClassified
            // 
            this.cmbFeesClassified.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFeesClassified.FormattingEnabled = true;
            this.cmbFeesClassified.Location = new System.Drawing.Point(156, 143);
            this.cmbFeesClassified.Name = "cmbFeesClassified";
            this.cmbFeesClassified.Size = new System.Drawing.Size(214, 21);
            this.cmbFeesClassified.TabIndex = 1;
            // 
            // lblClassified
            // 
            this.lblClassified.AutoSize = true;
            this.lblClassified.BackColor = System.Drawing.Color.Transparent;
            this.lblClassified.Location = new System.Drawing.Point(16, 148);
            this.lblClassified.Name = "lblClassified";
            this.lblClassified.Size = new System.Drawing.Size(51, 13);
            this.lblClassified.TabIndex = 24;
            this.lblClassified.Text = "Classified";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(710, 6);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 22;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(79, 27);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(731, 1);
            this.picLine.TabIndex = 15;
            this.picLine.TabStop = false;
            // 
            // lblHFeesType
            // 
            this.lblHFeesType.AutoSize = true;
            this.lblHFeesType.BackColor = System.Drawing.Color.Transparent;
            this.lblHFeesType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHFeesType.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHFeesType.Location = new System.Drawing.Point(0, 18);
            this.lblHFeesType.Name = "lblHFeesType";
            this.lblHFeesType.Size = new System.Drawing.Size(83, 16);
            this.lblHFeesType.TabIndex = 14;
            this.lblHFeesType.Text = "Fees Type";
            // 
            // txtFeesType
            // 
            this.txtFeesType.Location = new System.Drawing.Point(156, 120);
            this.txtFeesType.Name = "txtFeesType";
            this.txtFeesType.Size = new System.Drawing.Size(241, 20);
            this.txtFeesType.TabIndex = 0;
            this.txtFeesType.TextChanged += new System.EventHandler(this.txtFeesType_TextChanged);
            // 
            // lblFeesType
            // 
            this.lblFeesType.AutoSize = true;
            this.lblFeesType.BackColor = System.Drawing.Color.Transparent;
            this.lblFeesType.Location = new System.Drawing.Point(16, 124);
            this.lblFeesType.Name = "lblFeesType";
            this.lblFeesType.Size = new System.Drawing.Size(64, 13);
            this.lblFeesType.TabIndex = 12;
            this.lblFeesType.Text = "Fees Type *";
            // 
            // tlbInstitute
            // 
            this.tlbInstitute.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbInstitute.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbInstitute.Location = new System.Drawing.Point(0, 94);
            this.tlbInstitute.Name = "tlbInstitute";
            this.tlbInstitute.Size = new System.Drawing.Size(899, 25);
            this.tlbInstitute.TabIndex = 14;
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
            // frmManageFeesTypeDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbInstitute);
            this.Controls.Add(this.tbcFees);
            this.Name = "frmManageFeesTypeDetail";
            this.Text = "Manage Fees Type";
            this.Load += new System.EventHandler(this.frmManageFeesTypeDetail_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageFeesTypeDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcFees, 0);
            this.Controls.SetChildIndex(this.tlbInstitute, 0);
            this.tbcFees.ResumeLayout(false);
            this.tbpFeesType.ResumeLayout(false);
            this.tbpFeesType.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tlbInstitute.ResumeLayout(false);
            this.tlbInstitute.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcFees;
        private System.Windows.Forms.TabPage tbpFeesType;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHFeesType;
        private System.Windows.Forms.TextBox txtFeesType;
        private System.Windows.Forms.Label lblFeesType;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.ToolStrip tlbInstitute;
        public System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnSaveandNew;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.Label lblClassified;
        private System.Windows.Forms.Button btnAddFeesClassified;
        private System.Windows.Forms.ComboBox cmbFeesClassified;
        private System.Windows.Forms.RadioButton rdbtVariableAmount;
        private System.Windows.Forms.RadioButton rdbtnFixedAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnAddClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label Class;
        private System.Windows.Forms.Button btnAddInstitute;
        private System.Windows.Forms.ComboBox cmbInstitute;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Button btnAddBranch;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.TextBox txtLateFees;
        private System.Windows.Forms.Label lblLateFees;
    }
}
