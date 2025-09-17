namespace EdoftExpress
{
    partial class frmPopupReportsInstitute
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPopupReportsInstitute));
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.penInstitute = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.btnDisplay = new System.Windows.Forms.Button();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblFeesType = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbFeesType = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.penInstitute.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(37, 64);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(121, 21);
            this.cmbInstitute.TabIndex = 0;
            this.cmbInstitute.Visible = false;
            this.cmbInstitute.SelectedIndexChanged += new System.EventHandler(this.cmbInstitute_SelectedIndexChanged);
            // 
            // penInstitute
            // 
            this.penInstitute.Controls.Add(this.pictureBox1);
            this.penInstitute.Controls.Add(this.lblBranch);
            this.penInstitute.Controls.Add(this.btnDisplay);
            this.penInstitute.Controls.Add(this.cmbBranch);
            this.penInstitute.Controls.Add(this.lblFeesType);
            this.penInstitute.Controls.Add(this.lblInstitute);
            this.penInstitute.Controls.Add(this.cmbFeesType);
            this.penInstitute.Controls.Add(this.cmbInstitute);
            this.penInstitute.Dock = System.Windows.Forms.DockStyle.Fill;
            this.penInstitute.Location = new System.Drawing.Point(0, 0);
            this.penInstitute.Name = "penInstitute";
            this.penInstitute.Size = new System.Drawing.Size(346, 354);
            this.penInstitute.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(346, 32);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(72, 96);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(41, 13);
            this.lblBranch.TabIndex = 7;
            this.lblBranch.Text = "Branch";
            this.lblBranch.Visible = false;
            // 
            // btnDisplay
            // 
            this.btnDisplay.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDisplay.Location = new System.Drawing.Point(57, 151);
            this.btnDisplay.Name = "btnDisplay";
            this.btnDisplay.Size = new System.Drawing.Size(75, 23);
            this.btnDisplay.TabIndex = 7;
            this.btnDisplay.Text = "Display";
            this.btnDisplay.UseVisualStyleBackColor = true;
            this.btnDisplay.Click += new System.EventHandler(this.Show_Click);
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(37, 114);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(121, 21);
            this.cmbBranch.TabIndex = 7;
            this.cmbBranch.Visible = false;
            this.cmbBranch.SelectedIndexChanged += new System.EventHandler(this.cmbBranch_SelectedIndexChanged);
            // 
            // lblFeesType
            // 
            this.lblFeesType.AutoSize = true;
            this.lblFeesType.Location = new System.Drawing.Point(216, 46);
            this.lblFeesType.Name = "lblFeesType";
            this.lblFeesType.Size = new System.Drawing.Size(57, 13);
            this.lblFeesType.TabIndex = 3;
            this.lblFeesType.Text = "Fees Type";
            this.lblFeesType.Visible = false;
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.Location = new System.Drawing.Point(72, 46);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(44, 13);
            this.lblInstitute.TabIndex = 3;
            this.lblInstitute.Text = "Institute";
            this.lblInstitute.Visible = false;
            // 
            // cmbFeesType
            // 
            this.cmbFeesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFeesType.FormattingEnabled = true;
            this.cmbFeesType.Location = new System.Drawing.Point(181, 64);
            this.cmbFeesType.Name = "cmbFeesType";
            this.cmbFeesType.Size = new System.Drawing.Size(121, 21);
            this.cmbFeesType.TabIndex = 0;
            this.cmbFeesType.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.comboBox2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(45, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(183, 77);
            this.panel1.TabIndex = 2;
            this.panel1.Visible = false;
            // 
            // comboBox2
            // 
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(37, 41);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 21);
            this.comboBox2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(80, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "User";
            // 
            // frmPopupReportsInstitute
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(346, 354);
            this.Controls.Add(this.penInstitute);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPopupReportsInstitute";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report";
            this.Load += new System.EventHandler(this.frmPopupReports_Load);
            this.penInstitute.ResumeLayout(false);
            this.penInstitute.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox2;
        public System.Windows.Forms.ComboBox cmbInstitute;
        public System.Windows.Forms.ComboBox cmbBranch;
        public System.Windows.Forms.Panel penInstitute;
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Label lblInstitute;
        public System.Windows.Forms.Label lblBranch;
        public System.Windows.Forms.Button btnDisplay;
        public System.Windows.Forms.Label lblFeesType;
        public System.Windows.Forms.ComboBox cmbFeesType;
    }
}