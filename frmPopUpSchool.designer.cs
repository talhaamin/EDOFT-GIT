namespace EdoftExpress
{
    partial class frmPopUpSchool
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPopUpSchool));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDoneSchoolInitial = new System.Windows.Forms.Button();
            this.grpInstituteParticular = new System.Windows.Forms.GroupBox();
            this.btnAddSession = new System.Windows.Forms.Button();
            this.btnAddBranch = new System.Windows.Forms.Button();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.cmbSession = new System.Windows.Forms.ComboBox();
            this.cmbShift = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tlpSchoolPopUp = new System.Windows.Forms.ToolTip(this.components);
            this.grpInstituteParticular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.BackgroundImage = global::EdoftExpress.Properties.Resources.Back1;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.Location = new System.Drawing.Point(530, 123);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(30, 30);
            this.btnCancel.TabIndex = 57;
            this.tlpSchoolPopUp.SetToolTip(this.btnCancel, "Cancel.");
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
            // 
            // btnDoneSchoolInitial
            // 
            this.btnDoneSchoolInitial.BackgroundImage = global::EdoftExpress.Properties.Resources.Forward;
            this.btnDoneSchoolInitial.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDoneSchoolInitial.Location = new System.Drawing.Point(564, 123);
            this.btnDoneSchoolInitial.Name = "btnDoneSchoolInitial";
            this.btnDoneSchoolInitial.Size = new System.Drawing.Size(30, 30);
            this.btnDoneSchoolInitial.TabIndex = 37;
            this.tlpSchoolPopUp.SetToolTip(this.btnDoneSchoolInitial, "Forward.");
            this.btnDoneSchoolInitial.UseVisualStyleBackColor = true;
            this.btnDoneSchoolInitial.Click += new System.EventHandler(this.btnDoneSchoolInitial_Click);
            // 
            // grpInstituteParticular
            // 
            this.grpInstituteParticular.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow2;
            this.grpInstituteParticular.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.grpInstituteParticular.Controls.Add(this.btnAddSession);
            this.grpInstituteParticular.Controls.Add(this.btnAddBranch);
            this.grpInstituteParticular.Controls.Add(this.btnAddInstitute);
            this.grpInstituteParticular.Controls.Add(this.cmbInstitute);
            this.grpInstituteParticular.Controls.Add(this.cmbBranch);
            this.grpInstituteParticular.Controls.Add(this.label14);
            this.grpInstituteParticular.Controls.Add(this.label16);
            this.grpInstituteParticular.Controls.Add(this.cmbSession);
            this.grpInstituteParticular.Controls.Add(this.cmbShift);
            this.grpInstituteParticular.Controls.Add(this.label17);
            this.grpInstituteParticular.Controls.Add(this.label19);
            this.grpInstituteParticular.Location = new System.Drawing.Point(11, 34);
            this.grpInstituteParticular.Name = "grpInstituteParticular";
            this.grpInstituteParticular.Size = new System.Drawing.Size(583, 83);
            this.grpInstituteParticular.TabIndex = 56;
            this.grpInstituteParticular.TabStop = false;
            this.grpInstituteParticular.Text = "Institute Particular";
            // 
            // btnAddSession
            // 
            this.btnAddSession.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddSession.BackgroundImage")));
            this.btnAddSession.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddSession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSession.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddSession.Location = new System.Drawing.Point(552, 22);
            this.btnAddSession.Name = "btnAddSession";
            this.btnAddSession.Size = new System.Drawing.Size(25, 21);
            this.btnAddSession.TabIndex = 20;
            this.btnAddSession.UseVisualStyleBackColor = true;
            // 
            // btnAddBranch
            // 
            this.btnAddBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddBranch.BackgroundImage")));
            this.btnAddBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddBranch.Location = new System.Drawing.Point(251, 46);
            this.btnAddBranch.Name = "btnAddBranch";
            this.btnAddBranch.Size = new System.Drawing.Size(25, 21);
            this.btnAddBranch.TabIndex = 19;
            this.btnAddBranch.UseVisualStyleBackColor = true;
            this.btnAddBranch.Click += new System.EventHandler(this.btnAddBranch_Click);
            // 
            // btnAddInstitute
            // 
            this.btnAddInstitute.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddInstitute.BackgroundImage")));
            this.btnAddInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddInstitute.Location = new System.Drawing.Point(251, 22);
            this.btnAddInstitute.Name = "btnAddInstitute";
            this.btnAddInstitute.Size = new System.Drawing.Size(25, 21);
            this.btnAddInstitute.TabIndex = 18;
            this.btnAddInstitute.UseVisualStyleBackColor = true;
            this.btnAddInstitute.Click += new System.EventHandler(this.btnAddInstitute_Click);
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(78, 22);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(167, 21);
            this.cmbInstitute.TabIndex = 0;
            this.cmbInstitute.SelectedValueChanged += new System.EventHandler(this.cmbInstitute_SelectedValueChanged);
            // 
            // cmbBranch
            // 
            this.cmbBranch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(78, 46);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(167, 21);
            this.cmbBranch.TabIndex = 1;
            this.cmbBranch.SelectedValueChanged += new System.EventHandler(this.cmbBranch_SelectedValueChanged);
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Location = new System.Drawing.Point(19, 46);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(41, 13);
            this.label14.TabIndex = 15;
            this.label14.Text = "Branch";
            // 
            // label16
            // 
            this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Location = new System.Drawing.Point(323, 46);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(28, 13);
            this.label16.TabIndex = 11;
            this.label16.Text = "Shift";
            // 
            // cmbSession
            // 
            this.cmbSession.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSession.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSession.FormattingEnabled = true;
            this.cmbSession.Location = new System.Drawing.Point(382, 22);
            this.cmbSession.Name = "cmbSession";
            this.cmbSession.Size = new System.Drawing.Size(167, 21);
            this.cmbSession.TabIndex = 2;
            // 
            // cmbShift
            // 
            this.cmbShift.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShift.FormattingEnabled = true;
            this.cmbShift.Items.AddRange(new object[] {
            "1st",
            "2nd",
            "3rd",
            "4th"});
            this.cmbShift.Location = new System.Drawing.Point(382, 46);
            this.cmbShift.Name = "cmbShift";
            this.cmbShift.Size = new System.Drawing.Size(167, 21);
            this.cmbShift.TabIndex = 3;
            // 
            // label17
            // 
            this.label17.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Location = new System.Drawing.Point(323, 22);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(44, 13);
            this.label17.TabIndex = 17;
            this.label17.Text = "Session";
            // 
            // label19
            // 
            this.label19.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Location = new System.Drawing.Point(19, 22);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(44, 13);
            this.label19.TabIndex = 13;
            this.label19.Text = "Institute";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::EdoftExpress.Properties.Resources.tabBar;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(604, 2);
            this.pictureBox2.TabIndex = 41;
            this.pictureBox2.TabStop = false;
            // 
            // frmPopUpSchool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(604, 159);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDoneSchoolInitial);
            this.Controls.Add(this.grpInstituteParticular);
            this.Controls.Add(this.pictureBox2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPopUpSchool";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edoft Manage Timetable";
            this.Load += new System.EventHandler(this.frmPopUpSchool_Load);
            this.grpInstituteParticular.ResumeLayout(false);
            this.grpInstituteParticular.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.GroupBox grpInstituteParticular;
        public System.Windows.Forms.ComboBox cmbInstitute;
        public System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        public System.Windows.Forms.ComboBox cmbSession;
        public System.Windows.Forms.ComboBox cmbShift;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btnDoneSchoolInitial;
        private System.Windows.Forms.Button btnAddSession;
        private System.Windows.Forms.Button btnAddBranch;
        private System.Windows.Forms.Button btnAddInstitute;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ToolTip tlpSchoolPopUp;
       
    }
}