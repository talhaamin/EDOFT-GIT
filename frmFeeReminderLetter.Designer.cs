namespace EdoftExpress
{
    partial class frmFeeReminderLetter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFeeReminderLetter));
            this.tbcReminderLetter = new System.Windows.Forms.TabControl();
            this.tbpAddLetter = new System.Windows.Forms.TabPage();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.tlbAdd = new System.Windows.Forms.ToolStrip();
            this.btnSaveA = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnNew = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnFont = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnIssue = new System.Windows.Forms.ToolStripButton();
            this.cmbTitle = new System.Windows.Forms.ComboBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.rtxtBody = new System.Windows.Forms.RichTextBox();
            this.txtLetter = new System.Windows.Forms.TextBox();
            this.lblLetterName = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.btnAddBranch = new System.Windows.Forms.Button();
            this.pic = new System.Windows.Forms.PictureBox();
            this.lblAddNewLetter = new System.Windows.Forms.Label();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.errp = new System.Windows.Forms.ErrorProvider(this.components);
            this.tbcReminderLetter.SuspendLayout();
            this.tbpAddLetter.SuspendLayout();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.tlbAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errp)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold);
            this.btnMainBar.Size = new System.Drawing.Size(316, 94);
            this.btnMainBar.Text = "Fee Reminder Letter";
            // 
            // tbcReminderLetter
            // 
            this.tbcReminderLetter.Controls.Add(this.tbpAddLetter);
            this.tbcReminderLetter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcReminderLetter.Location = new System.Drawing.Point(0, 94);
            this.tbcReminderLetter.Name = "tbcReminderLetter";
            this.tbcReminderLetter.SelectedIndex = 0;
            this.tbcReminderLetter.Size = new System.Drawing.Size(899, 464);
            this.tbcReminderLetter.TabIndex = 6;
            // 
            // tbpAddLetter
            // 
            this.tbpAddLetter.AutoScroll = true;
            this.tbpAddLetter.BackColor = System.Drawing.Color.White;
            this.tbpAddLetter.Controls.Add(this.splitContainer3);
            this.tbpAddLetter.Location = new System.Drawing.Point(4, 22);
            this.tbpAddLetter.Name = "tbpAddLetter";
            this.tbpAddLetter.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAddLetter.Size = new System.Drawing.Size(891, 438);
            this.tbpAddLetter.TabIndex = 2;
            this.tbpAddLetter.Text = "Reminder Letter";
            this.tbpAddLetter.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(3, 3);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.tlbAdd);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.AutoScroll = true;
            this.splitContainer3.Panel2.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.splitContainer3.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.splitContainer3.Panel2.Controls.Add(this.cmbTitle);
            this.splitContainer3.Panel2.Controls.Add(this.lblTitle);
            this.splitContainer3.Panel2.Controls.Add(this.rtxtBody);
            this.splitContainer3.Panel2.Controls.Add(this.txtLetter);
            this.splitContainer3.Panel2.Controls.Add(this.lblLetterName);
            this.splitContainer3.Panel2.Controls.Add(this.label12);
            this.splitContainer3.Panel2.Controls.Add(this.cmbInstitute);
            this.splitContainer3.Panel2.Controls.Add(this.label14);
            this.splitContainer3.Panel2.Controls.Add(this.label15);
            this.splitContainer3.Panel2.Controls.Add(this.btnAddInstitute);
            this.splitContainer3.Panel2.Controls.Add(this.cmbBranch);
            this.splitContainer3.Panel2.Controls.Add(this.btnAddBranch);
            this.splitContainer3.Panel2.Controls.Add(this.pic);
            this.splitContainer3.Panel2.Controls.Add(this.lblAddNewLetter);
            this.splitContainer3.Size = new System.Drawing.Size(885, 432);
            this.splitContainer3.SplitterDistance = 25;
            this.splitContainer3.SplitterWidth = 1;
            this.splitContainer3.TabIndex = 0;
            // 
            // tlbAdd
            // 
            this.tlbAdd.BackgroundImage = global::EdoftExpress.Properties.Resources.btn3;
            this.tlbAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbAdd.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSaveA,
            this.btnSaveNew,
            this.btnNew,
            this.btnDelete,
            this.toolStripSeparator1,
            this.btnFont,
            this.toolStripSeparator2,
            this.btnIssue});
            this.tlbAdd.Location = new System.Drawing.Point(0, 0);
            this.tlbAdd.Name = "tlbAdd";
            this.tlbAdd.Size = new System.Drawing.Size(885, 25);
            this.tlbAdd.TabIndex = 143;
            // 
            // btnSaveA
            // 
            this.btnSaveA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveA.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveA.Image")));
            this.btnSaveA.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveA.Name = "btnSaveA";
            this.btnSaveA.Size = new System.Drawing.Size(35, 22);
            this.btnSaveA.Text = "&Save";
            this.btnSaveA.Click += new System.EventHandler(this.btnSaveA_Click);
            // 
            // btnSaveNew
            // 
            this.btnSaveNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveNew.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveNew.Image")));
            this.btnSaveNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveNew.Name = "btnSaveNew";
            this.btnSaveNew.Size = new System.Drawing.Size(74, 22);
            this.btnSaveNew.Text = "Save As New";
            this.btnSaveNew.Click += new System.EventHandler(this.btnSaveNew_Click);
            // 
            // btnNew
            // 
            this.btnNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnNew.Image = ((System.Drawing.Image)(resources.GetObject("btnNew.Image")));
            this.btnNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(32, 22);
            this.btnNew.Text = "&New";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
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
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // btnFont
            // 
            this.btnFont.Name = "btnFont";
            this.btnFont.Size = new System.Drawing.Size(56, 22);
            this.btnFont.Text = "&Font Style";
            this.btnFont.Click += new System.EventHandler(this.btnFont_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnIssue
            // 
            this.btnIssue.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnIssue.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssue.Image = ((System.Drawing.Image)(resources.GetObject("btnIssue.Image")));
            this.btnIssue.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(42, 22);
            this.btnIssue.Text = "&Issue";
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // cmbTitle
            // 
            this.cmbTitle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTitle.FormattingEnabled = true;
            this.cmbTitle.Location = new System.Drawing.Point(145, 86);
            this.cmbTitle.Name = "cmbTitle";
            this.cmbTitle.Size = new System.Drawing.Size(190, 21);
            this.cmbTitle.TabIndex = 4;
            this.cmbTitle.SelectionChangeCommitted += new System.EventHandler(this.cmbTitle_SelectionChangeCommitted);
            this.cmbTitle.SelectedIndexChanged += new System.EventHandler(this.cmbTitle_SelectedIndexChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Location = new System.Drawing.Point(17, 84);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(27, 13);
            this.lblTitle.TabIndex = 193;
            this.lblTitle.Text = "Title";
            // 
            // rtxtBody
            // 
            this.rtxtBody.Location = new System.Drawing.Point(145, 133);
            this.rtxtBody.Name = "rtxtBody";
            this.rtxtBody.Size = new System.Drawing.Size(503, 268);
            this.rtxtBody.TabIndex = 6;
            this.rtxtBody.Text = "";
            // 
            // txtLetter
            // 
            this.txtLetter.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLetter.Location = new System.Drawing.Point(145, 110);
            this.txtLetter.MaxLength = 20;
            this.txtLetter.Name = "txtLetter";
            this.txtLetter.Size = new System.Drawing.Size(190, 20);
            this.txtLetter.TabIndex = 5;
            this.txtLetter.Validating += new System.ComponentModel.CancelEventHandler(this.txtLetter_Validating);
            // 
            // lblLetterName
            // 
            this.lblLetterName.AutoSize = true;
            this.lblLetterName.BackColor = System.Drawing.Color.Transparent;
            this.lblLetterName.Location = new System.Drawing.Point(17, 109);
            this.lblLetterName.Name = "lblLetterName";
            this.lblLetterName.Size = new System.Drawing.Size(31, 13);
            this.lblLetterName.TabIndex = 190;
            this.lblLetterName.Text = "Title*";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Location = new System.Drawing.Point(17, 129);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(61, 13);
            this.label12.TabIndex = 182;
            this.label12.Text = "Letter Body";
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(145, 38);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(190, 21);
            this.cmbInstitute.TabIndex = 0;
            this.cmbInstitute.Validating += new System.ComponentModel.CancelEventHandler(this.cmbInstitute_Validating);
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(17, 62);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(48, 13);
            this.label14.TabIndex = 177;
            this.label14.Text = "Branch *";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Location = new System.Drawing.Point(17, 38);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(51, 13);
            this.label15.TabIndex = 178;
            this.label15.Text = "Institute *";
            // 
            // btnAddInstitute
            // 
            this.btnAddInstitute.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddInstitute.BackgroundImage")));
            this.btnAddInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddInstitute.Location = new System.Drawing.Point(337, 38);
            this.btnAddInstitute.Name = "btnAddInstitute";
            this.btnAddInstitute.Size = new System.Drawing.Size(25, 21);
            this.btnAddInstitute.TabIndex = 1;
            this.btnAddInstitute.UseVisualStyleBackColor = true;
            this.btnAddInstitute.Click += new System.EventHandler(this.btnAddInstitute_Click);
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(145, 62);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(190, 21);
            this.cmbBranch.TabIndex = 2;
            this.cmbBranch.Validating += new System.ComponentModel.CancelEventHandler(this.cmbBranch_Validating);
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            // 
            // btnAddBranch
            // 
            this.btnAddBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddBranch.BackgroundImage")));
            this.btnAddBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddBranch.Location = new System.Drawing.Point(337, 62);
            this.btnAddBranch.Name = "btnAddBranch";
            this.btnAddBranch.Size = new System.Drawing.Size(25, 21);
            this.btnAddBranch.TabIndex = 3;
            this.btnAddBranch.UseVisualStyleBackColor = true;
            this.btnAddBranch.Click += new System.EventHandler(this.btnAddBranch_Click);
            // 
            // pic
            // 
            this.pic.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic.Location = new System.Drawing.Point(161, 14);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(597, 1);
            this.pic.TabIndex = 140;
            this.pic.TabStop = false;
            // 
            // lblAddNewLetter
            // 
            this.lblAddNewLetter.AutoSize = true;
            this.lblAddNewLetter.BackColor = System.Drawing.Color.Transparent;
            this.lblAddNewLetter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblAddNewLetter.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblAddNewLetter.Location = new System.Drawing.Point(5, 5);
            this.lblAddNewLetter.Name = "lblAddNewLetter";
            this.lblAddNewLetter.Size = new System.Drawing.Size(153, 16);
            this.lblAddNewLetter.TabIndex = 139;
            this.lblAddNewLetter.Text = " Fee Reminder Letter";
            // 
            // fontDialog1
            // 
            this.fontDialog1.ShowColor = true;
            // 
            // errp
            // 
            this.errp.ContainerControl = this;
            // 
            // frmFeeReminderLetter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 558);
            this.Controls.Add(this.tbcReminderLetter);
            this.Name = "frmFeeReminderLetter";
            this.Load += new System.EventHandler(this.frmFeeReminderLetter_Load);
            this.Controls.SetChildIndex(this.tbcReminderLetter, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.tbcReminderLetter.ResumeLayout(false);
            this.tbpAddLetter.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            this.splitContainer3.Panel2.PerformLayout();
            this.splitContainer3.ResumeLayout(false);
            this.tlbAdd.ResumeLayout(false);
            this.tlbAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcReminderLetter;
        private System.Windows.Forms.TabPage tbpAddLetter;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.ToolStrip tlbAdd;
        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.TextBox txtLetter;
        private System.Windows.Forms.Label lblLetterName;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbInstitute;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnAddInstitute;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Button btnAddBranch;
        private System.Windows.Forms.RichTextBox rtxtBody;
        private System.Windows.Forms.ToolStripButton btnSaveA;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel btnFont;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ToolStripButton btnSaveNew;
        private System.Windows.Forms.ToolStripButton btnNew;
        private System.Windows.Forms.ToolStripButton btnDelete;
        private System.Windows.Forms.ComboBox cmbTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnIssue;
        private System.Windows.Forms.ErrorProvider errp;
        public System.Windows.Forms.Label lblAddNewLetter;
    }
}
