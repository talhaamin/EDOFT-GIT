namespace EdoftExpress
{
    partial class frmManagePaymentTypeDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManagePaymentTypeDetail));
            this.tbcFees = new System.Windows.Forms.TabControl();
            this.tbpPaymenttype = new System.Windows.Forms.TabPage();
            this.chkAddCustomData = new System.Windows.Forms.CheckBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblHPaymentType = new System.Windows.Forms.Label();
            this.txtPaymentType = new System.Windows.Forms.TextBox();
            this.lblPaymentType = new System.Windows.Forms.Label();
            this.tlbPaymentType = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.tbcFees.SuspendLayout();
            this.tbpPaymenttype.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.tlbPaymentType.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcFees
            // 
            this.tbcFees.Controls.Add(this.tbpPaymenttype);
            this.tbcFees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcFees.Location = new System.Drawing.Point(0, 94);
            this.tbcFees.Name = "tbcFees";
            this.tbcFees.SelectedIndex = 0;
            this.tbcFees.Size = new System.Drawing.Size(899, 460);
            this.tbcFees.TabIndex = 4;
            this.tbcFees.TabStop = false;
            // 
            // tbpPaymenttype
            // 
            this.tbpPaymenttype.BackColor = System.Drawing.Color.White;
            this.tbpPaymenttype.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpPaymenttype.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpPaymenttype.Controls.Add(this.chkAddCustomData);
            this.tbpPaymenttype.Controls.Add(this.txtId);
            this.tbpPaymenttype.Controls.Add(this.pictureBox2);
            this.tbpPaymenttype.Controls.Add(this.lblHPaymentType);
            this.tbpPaymenttype.Controls.Add(this.txtPaymentType);
            this.tbpPaymenttype.Controls.Add(this.lblPaymentType);
            this.tbpPaymenttype.Location = new System.Drawing.Point(4, 22);
            this.tbpPaymenttype.Name = "tbpPaymenttype";
            this.tbpPaymenttype.Padding = new System.Windows.Forms.Padding(3);
            this.tbpPaymenttype.Size = new System.Drawing.Size(891, 434);
            this.tbpPaymenttype.TabIndex = 2;
            this.tbpPaymenttype.Text = "Payment Type";
            // 
            // chkAddCustomData
            // 
            this.chkAddCustomData.AutoSize = true;
            this.chkAddCustomData.BackColor = System.Drawing.Color.Transparent;
            this.chkAddCustomData.Location = new System.Drawing.Point(156, 81);
            this.chkAddCustomData.Name = "chkAddCustomData";
            this.chkAddCustomData.Size = new System.Drawing.Size(109, 17);
            this.chkAddCustomData.TabIndex = 24;
            this.chkAddCustomData.Text = "Add Custom Data";
            this.chkAddCustomData.UseVisualStyleBackColor = false;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(719, 6);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 23;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(104, 28);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(715, 2);
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // lblHPaymentType
            // 
            this.lblHPaymentType.AutoSize = true;
            this.lblHPaymentType.BackColor = System.Drawing.Color.Transparent;
            this.lblHPaymentType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHPaymentType.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHPaymentType.Location = new System.Drawing.Point(0, 18);
            this.lblHPaymentType.Name = "lblHPaymentType";
            this.lblHPaymentType.Size = new System.Drawing.Size(108, 16);
            this.lblHPaymentType.TabIndex = 8;
            this.lblHPaymentType.Text = "Payment Type";
            // 
            // txtPaymentType
            // 
            this.txtPaymentType.Location = new System.Drawing.Point(156, 46);
            this.txtPaymentType.Name = "txtPaymentType";
            this.txtPaymentType.Size = new System.Drawing.Size(241, 20);
            this.txtPaymentType.TabIndex = 1;
            this.txtPaymentType.TextChanged += new System.EventHandler(this.txtPaymentType_TextChanged);
            // 
            // lblPaymentType
            // 
            this.lblPaymentType.AutoSize = true;
            this.lblPaymentType.BackColor = System.Drawing.Color.Transparent;
            this.lblPaymentType.Location = new System.Drawing.Point(16, 50);
            this.lblPaymentType.Name = "lblPaymentType";
            this.lblPaymentType.Size = new System.Drawing.Size(82, 13);
            this.lblPaymentType.TabIndex = 0;
            this.lblPaymentType.Text = "Payment Type *";
            // 
            // tlbPaymentType
            // 
            this.tlbPaymentType.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbPaymentType.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbPaymentType.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbPaymentType.Location = new System.Drawing.Point(0, 94);
            this.tlbPaymentType.Name = "tlbPaymentType";
            this.tlbPaymentType.Size = new System.Drawing.Size(899, 25);
            this.tlbPaymentType.TabIndex = 15;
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
            // frmManagePaymentTypeDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbPaymentType);
            this.Controls.Add(this.tbcFees);
            this.Name = "frmManagePaymentTypeDetail";
            this.Text = "Manage Payment Type";
            this.Load += new System.EventHandler(this.frmManagePaymentTypeDetail_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManagePaymentTypeDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcFees, 0);
            this.Controls.SetChildIndex(this.tlbPaymentType, 0);
            this.tbcFees.ResumeLayout(false);
            this.tbpPaymenttype.ResumeLayout(false);
            this.tbpPaymenttype.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.tlbPaymentType.ResumeLayout(false);
            this.tlbPaymentType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.TabControl tbcFees;
        private System.Windows.Forms.TabPage tbpPaymenttype;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblHPaymentType;
        private System.Windows.Forms.TextBox txtPaymentType;
        private System.Windows.Forms.Label lblPaymentType;
        private System.Windows.Forms.ToolStrip tlbPaymentType;
        public System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnSaveandNew;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.CheckBox chkAddCustomData;
    }
}
