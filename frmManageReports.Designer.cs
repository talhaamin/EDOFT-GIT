namespace EdoftExpress
{
    partial class frmManageReports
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
            this.rvw = new Microsoft.Reporting.WinForms.ReportViewer();
            this.button1 = new System.Windows.Forms.Button();
            this.cmb1 = new System.Windows.Forms.ComboBox();
            this.cmb2 = new System.Windows.Forms.ComboBox();
            this.picToolBar = new System.Windows.Forms.PictureBox();
            this.picBaseBar = new System.Windows.Forms.PictureBox();
            this.DateRange = new System.Windows.Forms.Label();
            this.cmbDateRange = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpkFromDate = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpkToDate = new System.Windows.Forms.DateTimePicker();
            this.btnMainBar = new System.Windows.Forms.Button();
            this.btnSample = new System.Windows.Forms.Button();
            this.employeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picToolBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaseBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // rvw
            // 
            this.rvw.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.rvw.Location = new System.Drawing.Point(0, 124);
            this.rvw.Name = "rvw";
            this.rvw.Size = new System.Drawing.Size(899, 500);
            this.rvw.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(826, 97);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(53, 21);
            this.button1.TabIndex = 5;
            this.button1.Text = "Display";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmb1
            // 
            this.cmb1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb1.FormattingEnabled = true;
            this.cmb1.Items.AddRange(new object[] {
            "Institute",
            "User",
            "Employee",
            "Student",
            "Fees"});
            this.cmb1.Location = new System.Drawing.Point(575, 97);
            this.cmb1.Name = "cmb1";
            this.cmb1.Size = new System.Drawing.Size(121, 21);
            this.cmb1.TabIndex = 3;
            this.cmb1.SelectedIndexChanged += new System.EventHandler(this.cmb1_SelectedIndexChanged);
            // 
            // cmb2
            // 
            this.cmb2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb2.FormattingEnabled = true;
            this.cmb2.Location = new System.Drawing.Point(700, 97);
            this.cmb2.Name = "cmb2";
            this.cmb2.Size = new System.Drawing.Size(121, 21);
            this.cmb2.TabIndex = 4;
            // 
            // picToolBar
            // 
            this.picToolBar.BackgroundImage = global::EdoftExpress.Properties.Resources.ToolBar;
            this.picToolBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picToolBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.picToolBar.Location = new System.Drawing.Point(0, 91);
            this.picToolBar.Name = "picToolBar";
            this.picToolBar.Size = new System.Drawing.Size(899, 32);
            this.picToolBar.TabIndex = 6;
            this.picToolBar.TabStop = false;
            // 
            // picBaseBar
            // 
            this.picBaseBar.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBase;
            this.picBaseBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picBaseBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBaseBar.Location = new System.Drawing.Point(0, 0);
            this.picBaseBar.Name = "picBaseBar";
            this.picBaseBar.Size = new System.Drawing.Size(899, 91);
            this.picBaseBar.TabIndex = 0;
            this.picBaseBar.TabStop = false;
            // 
            // DateRange
            // 
            this.DateRange.AutoSize = true;
            this.DateRange.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.DateRange.Location = new System.Drawing.Point(7, 101);
            this.DateRange.Name = "DateRange";
            this.DateRange.Size = new System.Drawing.Size(71, 13);
            this.DateRange.TabIndex = 7;
            this.DateRange.Text = "Date Range :";
            // 
            // cmbDateRange
            // 
            this.cmbDateRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDateRange.FormattingEnabled = true;
            this.cmbDateRange.Location = new System.Drawing.Point(80, 97);
            this.cmbDateRange.Name = "cmbDateRange";
            this.cmbDateRange.Size = new System.Drawing.Size(121, 21);
            this.cmbDateRange.TabIndex = 0;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lblFrom.Location = new System.Drawing.Point(204, 101);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(36, 13);
            this.lblFrom.TabIndex = 9;
            this.lblFrom.Text = "From :";
            // 
            // dtpkFromDate
            // 
            this.dtpkFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkFromDate.Location = new System.Drawing.Point(243, 97);
            this.dtpkFromDate.Name = "dtpkFromDate";
            this.dtpkFromDate.Size = new System.Drawing.Size(83, 20);
            this.dtpkFromDate.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lblTo.Location = new System.Drawing.Point(328, 101);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(26, 13);
            this.lblTo.TabIndex = 11;
            this.lblTo.Text = "To :";
            // 
            // dtpkToDate
            // 
            this.dtpkToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkToDate.Location = new System.Drawing.Point(355, 97);
            this.dtpkToDate.Name = "dtpkToDate";
            this.dtpkToDate.Size = new System.Drawing.Size(83, 20);
            this.dtpkToDate.TabIndex = 2;
            // 
            // btnMainBar
            // 
            this.btnMainBar.BackColor = System.Drawing.Color.Transparent;
            this.btnMainBar.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBarsmall;
            this.btnMainBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainBar.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainBar.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnMainBar.Location = new System.Drawing.Point(2, 0);
            this.btnMainBar.Name = "btnMainBar";
            this.btnMainBar.Size = new System.Drawing.Size(209, 91);
            this.btnMainBar.TabIndex = 12;
            this.btnMainBar.TabStop = false;
            this.btnMainBar.Text = "Reports";
            this.btnMainBar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainBar.UseVisualStyleBackColor = false;
            // 
            // btnSample
            // 
            this.btnSample.Location = new System.Drawing.Point(744, 124);
            this.btnSample.Name = "btnSample";
            this.btnSample.Size = new System.Drawing.Size(155, 23);
            this.btnSample.TabIndex = 13;
            this.btnSample.Text = "Display Fees Reciept (Sample)";
            this.btnSample.UseVisualStyleBackColor = true;
            this.btnSample.Click += new System.EventHandler(this.button2_Click);
            // 
            // employeeBindingSource
            // 
            this.employeeBindingSource.DataSource = typeof(DataLayer.Employee);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(520, 95);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(49, 23);
            this.button2.TabIndex = 14;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // frmManageReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.ControlBox = false;
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnSample);
            this.Controls.Add(this.btnMainBar);
            this.Controls.Add(this.dtpkToDate);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpkFromDate);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.cmbDateRange);
            this.Controls.Add(this.DateRange);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmb2);
            this.Controls.Add(this.cmb1);
            this.Controls.Add(this.picToolBar);
            this.Controls.Add(this.rvw);
            this.Controls.Add(this.picBaseBar);
            this.Name = "frmManageReports";
            this.Text = "frmManageReports";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmManageReports_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picToolBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBaseBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picBaseBar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.BindingSource employeeBindingSource;
        private System.Windows.Forms.PictureBox picToolBar;
        private System.Windows.Forms.Label DateRange;
        private System.Windows.Forms.ComboBox cmbDateRange;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpkFromDate;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpkToDate;
        public System.Windows.Forms.Button btnMainBar;
        public System.Windows.Forms.ComboBox cmb1;
        public System.Windows.Forms.ComboBox cmb2;
        public Microsoft.Reporting.WinForms.ReportViewer rvw;
        private System.Windows.Forms.Button btnSample;
        private System.Windows.Forms.Button button2;
    }
}