namespace EdoftExpress
{
    partial class frmFeesReports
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tbcFeeReports = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tbcFeeCollection = new System.Windows.Forms.TabControl();
            this.tbpDailyReport = new System.Windows.Forms.TabPage();
            this.chkcmbClass = new System.Windows.Forms.CheckBox();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.panDailyReport = new System.Windows.Forms.Panel();
            this.dtpkFromDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromdate = new System.Windows.Forms.Label();
            this.dtpkTodate = new System.Windows.Forms.DateTimePicker();
            this.lblTodate = new System.Windows.Forms.Label();
            this.chkFilter = new System.Windows.Forms.CheckBox();
            this.tbpMonthlyReport = new System.Windows.Forms.TabPage();
            this.tbpYearlyReport = new System.Windows.Forms.TabPage();
            this.tbpStdLedger = new System.Windows.Forms.TabPage();
            this.tbpOutstanding = new System.Windows.Forms.TabPage();
            this.rptVFeeReport = new Microsoft.Reporting.WinForms.ReportViewer();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblSchool = new System.Windows.Forms.Label();
            this.cmbSchool = new System.Windows.Forms.ComboBox();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tbcFeeReports.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tbcFeeCollection.SuspendLayout();
            this.tbpDailyReport.SuspendLayout();
            this.panDailyReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 94);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tbcFeeReports);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.rptVFeeReport);
            this.splitContainer1.Size = new System.Drawing.Size(899, 460);
            this.splitContainer1.SplitterDistance = 101;
            this.splitContainer1.TabIndex = 6;
            // 
            // tbcFeeReports
            // 
            this.tbcFeeReports.Controls.Add(this.tabPage1);
            this.tbcFeeReports.Controls.Add(this.tbpStdLedger);
            this.tbcFeeReports.Controls.Add(this.tbpOutstanding);
            this.tbcFeeReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcFeeReports.Location = new System.Drawing.Point(0, 0);
            this.tbcFeeReports.Name = "tbcFeeReports";
            this.tbcFeeReports.SelectedIndex = 0;
            this.tbcFeeReports.Size = new System.Drawing.Size(899, 101);
            this.tbcFeeReports.TabIndex = 0;
            this.tbcFeeReports.SelectedIndexChanged += new System.EventHandler(this.tbcFeeReports_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tbcFeeCollection);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(891, 75);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Fee Collection";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tbcFeeCollection
            // 
            this.tbcFeeCollection.Controls.Add(this.tbpDailyReport);
            this.tbcFeeCollection.Controls.Add(this.tbpMonthlyReport);
            this.tbcFeeCollection.Controls.Add(this.tbpYearlyReport);
            this.tbcFeeCollection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcFeeCollection.Location = new System.Drawing.Point(3, 3);
            this.tbcFeeCollection.Name = "tbcFeeCollection";
            this.tbcFeeCollection.SelectedIndex = 0;
            this.tbcFeeCollection.Size = new System.Drawing.Size(885, 69);
            this.tbcFeeCollection.TabIndex = 0;
            this.tbcFeeCollection.SelectedIndexChanged += new System.EventHandler(this.tbcFeeCollection_SelectedIndexChanged);
            // 
            // tbpDailyReport
            // 
            this.tbpDailyReport.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.tbpDailyReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpDailyReport.Controls.Add(this.chkcmbClass);
            this.tbpDailyReport.Controls.Add(this.cmbClass);
            this.tbpDailyReport.Controls.Add(this.lblClass);
            this.tbpDailyReport.Controls.Add(this.panDailyReport);
            this.tbpDailyReport.Controls.Add(this.chkFilter);
            this.tbpDailyReport.Location = new System.Drawing.Point(4, 22);
            this.tbpDailyReport.Name = "tbpDailyReport";
            this.tbpDailyReport.Padding = new System.Windows.Forms.Padding(3);
            this.tbpDailyReport.Size = new System.Drawing.Size(877, 43);
            this.tbpDailyReport.TabIndex = 0;
            this.tbpDailyReport.Text = "Daily Report";
            this.tbpDailyReport.UseVisualStyleBackColor = true;
            // 
            // chkcmbClass
            // 
            this.chkcmbClass.AutoSize = true;
            this.chkcmbClass.Location = new System.Drawing.Point(436, 4);
            this.chkcmbClass.Name = "chkcmbClass";
            this.chkcmbClass.Size = new System.Drawing.Size(48, 17);
            this.chkcmbClass.TabIndex = 10;
            this.chkcmbClass.Text = "Filter";
            this.chkcmbClass.UseVisualStyleBackColor = true;
            this.chkcmbClass.CheckStateChanged += new System.EventHandler(this.chkcmbClass_CheckStateChanged);
            // 
            // cmbClass
            // 
            this.cmbClass.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Enabled = false;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(573, 12);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(121, 21);
            this.cmbClass.TabIndex = 8;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.cmbClass_SelectionChangeCommitted);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Location = new System.Drawing.Point(505, 12);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(32, 13);
            this.lblClass.TabIndex = 9;
            this.lblClass.Text = "Class";
            // 
            // panDailyReport
            // 
            this.panDailyReport.Controls.Add(this.dtpkFromDate);
            this.panDailyReport.Controls.Add(this.lblFromdate);
            this.panDailyReport.Controls.Add(this.dtpkTodate);
            this.panDailyReport.Controls.Add(this.lblTodate);
            this.panDailyReport.Enabled = false;
            this.panDailyReport.Location = new System.Drawing.Point(58, 6);
            this.panDailyReport.Name = "panDailyReport";
            this.panDailyReport.Size = new System.Drawing.Size(369, 31);
            this.panDailyReport.TabIndex = 7;
            // 
            // dtpkFromDate
            // 
            this.dtpkFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkFromDate.Location = new System.Drawing.Point(75, 5);
            this.dtpkFromDate.Name = "dtpkFromDate";
            this.dtpkFromDate.Size = new System.Drawing.Size(88, 20);
            this.dtpkFromDate.TabIndex = 3;
            this.dtpkFromDate.ValueChanged += new System.EventHandler(this.dtpkFromDate_ValueChanged);
            // 
            // lblFromdate
            // 
            this.lblFromdate.AutoSize = true;
            this.lblFromdate.Location = new System.Drawing.Point(13, 5);
            this.lblFromdate.Name = "lblFromdate";
            this.lblFromdate.Size = new System.Drawing.Size(56, 13);
            this.lblFromdate.TabIndex = 2;
            this.lblFromdate.Text = "From Date";
            // 
            // dtpkTodate
            // 
            this.dtpkTodate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkTodate.Location = new System.Drawing.Point(245, 5);
            this.dtpkTodate.Name = "dtpkTodate";
            this.dtpkTodate.Size = new System.Drawing.Size(88, 20);
            this.dtpkTodate.TabIndex = 5;
            this.dtpkTodate.ValueChanged += new System.EventHandler(this.dtpkFromDate_ValueChanged);
            // 
            // lblTodate
            // 
            this.lblTodate.AutoSize = true;
            this.lblTodate.Location = new System.Drawing.Point(183, 5);
            this.lblTodate.Name = "lblTodate";
            this.lblTodate.Size = new System.Drawing.Size(46, 13);
            this.lblTodate.TabIndex = 4;
            this.lblTodate.Text = "To Date";
            // 
            // chkFilter
            // 
            this.chkFilter.AutoSize = true;
            this.chkFilter.Location = new System.Drawing.Point(4, 4);
            this.chkFilter.Name = "chkFilter";
            this.chkFilter.Size = new System.Drawing.Size(48, 17);
            this.chkFilter.TabIndex = 6;
            this.chkFilter.Text = "Filter";
            this.chkFilter.UseVisualStyleBackColor = true;
            this.chkFilter.CheckStateChanged += new System.EventHandler(this.chkFilter_CheckStateChanged);
            // 
            // tbpMonthlyReport
            // 
            this.tbpMonthlyReport.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.tbpMonthlyReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpMonthlyReport.Location = new System.Drawing.Point(4, 22);
            this.tbpMonthlyReport.Name = "tbpMonthlyReport";
            this.tbpMonthlyReport.Padding = new System.Windows.Forms.Padding(3);
            this.tbpMonthlyReport.Size = new System.Drawing.Size(877, 43);
            this.tbpMonthlyReport.TabIndex = 1;
            this.tbpMonthlyReport.Text = "Monthly Report";
            this.tbpMonthlyReport.UseVisualStyleBackColor = true;
            // 
            // tbpYearlyReport
            // 
            this.tbpYearlyReport.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.tbpYearlyReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpYearlyReport.Location = new System.Drawing.Point(4, 22);
            this.tbpYearlyReport.Name = "tbpYearlyReport";
            this.tbpYearlyReport.Size = new System.Drawing.Size(877, 43);
            this.tbpYearlyReport.TabIndex = 2;
            this.tbpYearlyReport.Text = "Yearly Report";
            this.tbpYearlyReport.UseVisualStyleBackColor = true;
            // 
            // tbpStdLedger
            // 
            this.tbpStdLedger.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.tbpStdLedger.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpStdLedger.Location = new System.Drawing.Point(4, 22);
            this.tbpStdLedger.Name = "tbpStdLedger";
            this.tbpStdLedger.Padding = new System.Windows.Forms.Padding(3);
            this.tbpStdLedger.Size = new System.Drawing.Size(891, 75);
            this.tbpStdLedger.TabIndex = 1;
            this.tbpStdLedger.Text = "Student Fee Ledger";
            this.tbpStdLedger.UseVisualStyleBackColor = true;
            // 
            // tbpOutstanding
            // 
            this.tbpOutstanding.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.tbpOutstanding.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpOutstanding.Location = new System.Drawing.Point(4, 22);
            this.tbpOutstanding.Name = "tbpOutstanding";
            this.tbpOutstanding.Size = new System.Drawing.Size(891, 75);
            this.tbpOutstanding.TabIndex = 2;
            this.tbpOutstanding.Text = "Outstanding List";
            this.tbpOutstanding.UseVisualStyleBackColor = true;
            // 
            // rptVFeeReport
            // 
            this.rptVFeeReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptVFeeReport.Location = new System.Drawing.Point(0, 0);
            this.rptVFeeReport.Name = "rptVFeeReport";
            this.rptVFeeReport.Size = new System.Drawing.Size(899, 355);
            this.rptVFeeReport.TabIndex = 0;
            // 
            // cmbBranch
            // 
            this.cmbBranch.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.Enabled = false;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(758, 36);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(129, 21);
            this.cmbBranch.TabIndex = 7;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lblBranch.Location = new System.Drawing.Point(690, 36);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(41, 13);
            this.lblBranch.TabIndex = 8;
            this.lblBranch.Text = "Branch";
            // 
            // lblSchool
            // 
            this.lblSchool.AutoSize = true;
            this.lblSchool.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.lblSchool.Location = new System.Drawing.Point(690, 12);
            this.lblSchool.Name = "lblSchool";
            this.lblSchool.Size = new System.Drawing.Size(40, 13);
            this.lblSchool.TabIndex = 10;
            this.lblSchool.Text = "School";
            // 
            // cmbSchool
            // 
            this.cmbSchool.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbSchool.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSchool.Enabled = false;
            this.cmbSchool.FormattingEnabled = true;
            this.cmbSchool.Location = new System.Drawing.Point(758, 12);
            this.cmbSchool.Name = "cmbSchool";
            this.cmbSchool.Size = new System.Drawing.Size(129, 21);
            this.cmbSchool.TabIndex = 9;
            // 
            // frmFeesReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.lblSchool);
            this.Controls.Add(this.cmbSchool);
            this.Controls.Add(this.lblBranch);
            this.Controls.Add(this.cmbBranch);
            this.Controls.Add(this.splitContainer1);
            this.Name = "frmFeesReports";
            this.Text = "Fees Reports";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmFeesReports_Load);
            this.Controls.SetChildIndex(this.splitContainer1, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.cmbBranch, 0);
            this.Controls.SetChildIndex(this.lblBranch, 0);
            this.Controls.SetChildIndex(this.cmbSchool, 0);
            this.Controls.SetChildIndex(this.lblSchool, 0);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            this.tbcFeeReports.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tbcFeeCollection.ResumeLayout(false);
            this.tbpDailyReport.ResumeLayout(false);
            this.tbpDailyReport.PerformLayout();
            this.panDailyReport.ResumeLayout(false);
            this.panDailyReport.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabControl tbcFeeReports;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tbpStdLedger;
        private System.Windows.Forms.TabPage tbpOutstanding;
        private System.Windows.Forms.TabControl tbcFeeCollection;
        private System.Windows.Forms.TabPage tbpDailyReport;
        private System.Windows.Forms.TabPage tbpMonthlyReport;
        private System.Windows.Forms.TabPage tbpYearlyReport;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblSchool;
        private System.Windows.Forms.ComboBox cmbSchool;
        private System.Windows.Forms.Label lblFromdate;
        private System.Windows.Forms.DateTimePicker dtpkFromDate;
        private System.Windows.Forms.DateTimePicker dtpkTodate;
        private System.Windows.Forms.Label lblTodate;
        private System.Windows.Forms.CheckBox chkFilter;
        private System.Windows.Forms.Panel panDailyReport;
        private System.Windows.Forms.CheckBox chkcmbClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblClass;
        public Microsoft.Reporting.WinForms.ReportViewer rptVFeeReport;
        public System.Windows.Forms.ComboBox cmbBranch;
    }
}
