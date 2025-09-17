namespace EdoftExpress
{
    partial class frmDashBoard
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashBoard));
            this.penIcons = new System.Windows.Forms.Panel();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnEmployee = new System.Windows.Forms.Button();
            this.btnTimetable = new System.Windows.Forms.Button();
            this.btnInstitute = new System.Windows.Forms.Button();
            this.btnFees = new System.Windows.Forms.Button();
            this.btnUser = new System.Windows.Forms.Button();
            this.btnResult = new System.Windows.Forms.Button();
            this.btnStudent = new System.Windows.Forms.Button();
            this.toolTipPanel = new System.Windows.Forms.ToolTip(this.components);
            this.penTab = new System.Windows.Forms.Panel();
            this.tbpcDashFees = new System.Windows.Forms.TabControl();
            this.tbpDefaulter = new System.Windows.Forms.TabPage();
            this.tbcStudent = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.grdDashFees = new System.Windows.Forms.DataGridView();
            this.panOutstandingUpper = new System.Windows.Forms.Panel();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.cmbSchool = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblSchool = new System.Windows.Forms.Label();
            this.dtpkToDate = new System.Windows.Forms.DateTimePicker();
            this.lblListBy = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.cmbOutStanding = new System.Windows.Forms.ComboBox();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.dtpkFromDate = new System.Windows.Forms.DateTimePicker();
            this.tbpMonthly = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDashboardGrid = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnDashFees = new System.Windows.Forms.Button();
            this.btnDashStudent = new System.Windows.Forms.Button();
            this.btnDashEmployee = new System.Windows.Forms.Button();
            this.btnDashTimeTable = new System.Windows.Forms.Button();
            this.btnDashReports = new System.Windows.Forms.Button();
            this.btnDashTeacher = new System.Windows.Forms.Button();
            this.panDash = new System.Windows.Forms.Panel();
            this.penIcons.SuspendLayout();
            this.penTab.SuspendLayout();
            this.tbpcDashFees.SuspendLayout();
            this.tbpDefaulter.SuspendLayout();
            this.tbcStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdDashFees)).BeginInit();
            this.panOutstandingUpper.SuspendLayout();
            this.panDash.SuspendLayout();
            this.SuspendLayout();
            // 
            // penIcons
            // 
            this.penIcons.BackColor = System.Drawing.Color.Transparent;
            this.penIcons.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.penIcons.Controls.Add(this.btnReports);
            this.penIcons.Controls.Add(this.btnEmployee);
            this.penIcons.Controls.Add(this.btnTimetable);
            this.penIcons.Controls.Add(this.btnInstitute);
            this.penIcons.Controls.Add(this.btnFees);
            this.penIcons.Controls.Add(this.btnUser);
            this.penIcons.Controls.Add(this.btnResult);
            this.penIcons.Controls.Add(this.btnStudent);
            this.penIcons.Location = new System.Drawing.Point(8, 34);
            this.penIcons.Name = "penIcons";
            this.penIcons.Size = new System.Drawing.Size(197, 199);
            this.penIcons.TabIndex = 11;
            // 
            // btnReports
            // 
            this.btnReports.BackgroundImage = global::EdoftExpress.Properties.Resources.picbreports;
            this.btnReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnReports.Enabled = false;
            this.btnReports.Location = new System.Drawing.Point(4, 132);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(60, 60);
            this.btnReports.TabIndex = 7;
            this.toolTipPanel.SetToolTip(this.btnReports, "Reports");
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnEmployee
            // 
            this.btnEmployee.BackgroundImage = global::EdoftExpress.Properties.Resources.picbtnemployee;
            this.btnEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEmployee.Enabled = false;
            this.btnEmployee.Location = new System.Drawing.Point(67, 5);
            this.btnEmployee.Name = "btnEmployee";
            this.btnEmployee.Size = new System.Drawing.Size(60, 60);
            this.btnEmployee.TabIndex = 2;
            this.toolTipPanel.SetToolTip(this.btnEmployee, "Employee");
            this.btnEmployee.UseVisualStyleBackColor = true;
            this.btnEmployee.Click += new System.EventHandler(this.btnEmployee_Click);
            // 
            // btnTimetable
            // 
            this.btnTimetable.BackgroundImage = global::EdoftExpress.Properties.Resources.picbtimetable;
            this.btnTimetable.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTimetable.Enabled = false;
            this.btnTimetable.Location = new System.Drawing.Point(69, 132);
            this.btnTimetable.Name = "btnTimetable";
            this.btnTimetable.Size = new System.Drawing.Size(60, 60);
            this.btnTimetable.TabIndex = 6;
            this.toolTipPanel.SetToolTip(this.btnTimetable, "Timetable");
            this.btnTimetable.UseVisualStyleBackColor = true;
            this.btnTimetable.Click += new System.EventHandler(this.btnTimetable_Click);
            // 
            // btnInstitute
            // 
            this.btnInstitute.BackgroundImage = global::EdoftExpress.Properties.Resources.picbtnInstitute;
            this.btnInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnInstitute.Location = new System.Drawing.Point(4, 68);
            this.btnInstitute.Name = "btnInstitute";
            this.btnInstitute.Size = new System.Drawing.Size(60, 60);
            this.btnInstitute.TabIndex = 0;
            this.toolTipPanel.SetToolTip(this.btnInstitute, "Institute");
            this.btnInstitute.UseVisualStyleBackColor = true;
            this.btnInstitute.Click += new System.EventHandler(this.btnInstitute_Click);
            // 
            // btnFees
            // 
            this.btnFees.BackgroundImage = global::EdoftExpress.Properties.Resources.picbtnfees;
            this.btnFees.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFees.Location = new System.Drawing.Point(131, 132);
            this.btnFees.Name = "btnFees";
            this.btnFees.Size = new System.Drawing.Size(60, 60);
            this.btnFees.TabIndex = 5;
            this.toolTipPanel.SetToolTip(this.btnFees, "Fees");
            this.btnFees.UseVisualStyleBackColor = true;
            this.btnFees.Click += new System.EventHandler(this.btnFees_Click);
            // 
            // btnUser
            // 
            this.btnUser.BackgroundImage = global::EdoftExpress.Properties.Resources.picbtnuser;
            this.btnUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnUser.Location = new System.Drawing.Point(3, 5);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(60, 60);
            this.btnUser.TabIndex = 1;
            this.btnUser.Tag = "";
            this.toolTipPanel.SetToolTip(this.btnUser, "User");
            this.btnUser.UseVisualStyleBackColor = true;
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // btnResult
            // 
            this.btnResult.BackgroundImage = global::EdoftExpress.Properties.Resources.picbtnresult;
            this.btnResult.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnResult.Enabled = false;
            this.btnResult.Location = new System.Drawing.Point(131, 68);
            this.btnResult.Name = "btnResult";
            this.btnResult.Size = new System.Drawing.Size(60, 60);
            this.btnResult.TabIndex = 4;
            this.toolTipPanel.SetToolTip(this.btnResult, "Result");
            this.btnResult.UseVisualStyleBackColor = true;
            this.btnResult.Click += new System.EventHandler(this.btnResult_Click);
            // 
            // btnStudent
            // 
            this.btnStudent.BackgroundImage = global::EdoftExpress.Properties.Resources.picbtnstudent;
            this.btnStudent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStudent.Location = new System.Drawing.Point(131, 5);
            this.btnStudent.Name = "btnStudent";
            this.btnStudent.Size = new System.Drawing.Size(60, 60);
            this.btnStudent.TabIndex = 3;
            this.toolTipPanel.SetToolTip(this.btnStudent, "Student");
            this.btnStudent.UseVisualStyleBackColor = true;
            this.btnStudent.Click += new System.EventHandler(this.btnStudent_Click);
            // 
            // penTab
            // 
            this.penTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.penTab.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.penTab.Controls.Add(this.tbpcDashFees);
            this.penTab.Location = new System.Drawing.Point(211, 46);
            this.penTab.Name = "penTab";
            this.penTab.Size = new System.Drawing.Size(596, 534);
            this.penTab.TabIndex = 17;
            this.toolTipPanel.SetToolTip(this.penTab, "User Manage");
            // 
            // tbpcDashFees
            // 
            this.tbpcDashFees.Controls.Add(this.tbpDefaulter);
            this.tbpcDashFees.Controls.Add(this.tbpMonthly);
            this.tbpcDashFees.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpcDashFees.Location = new System.Drawing.Point(0, 0);
            this.tbpcDashFees.Name = "tbpcDashFees";
            this.tbpcDashFees.SelectedIndex = 0;
            this.tbpcDashFees.Size = new System.Drawing.Size(596, 534);
            this.tbpcDashFees.TabIndex = 0;
            this.tbpcDashFees.Visible = false;
            // 
            // tbpDefaulter
            // 
            this.tbpDefaulter.BackColor = System.Drawing.Color.Maroon;
            this.tbpDefaulter.Controls.Add(this.tbcStudent);
            this.tbpDefaulter.Controls.Add(this.grdDashFees);
            this.tbpDefaulter.Controls.Add(this.panOutstandingUpper);
            this.tbpDefaulter.Location = new System.Drawing.Point(4, 23);
            this.tbpDefaulter.Margin = new System.Windows.Forms.Padding(0);
            this.tbpDefaulter.Name = "tbpDefaulter";
            this.tbpDefaulter.Size = new System.Drawing.Size(588, 507);
            this.tbpDefaulter.TabIndex = 1;
            this.tbpDefaulter.Text = "Outstanding List";
            this.tbpDefaulter.UseVisualStyleBackColor = true;
            // 
            // tbcStudent
            // 
            this.tbcStudent.Controls.Add(this.tabPage1);
            this.tbcStudent.Controls.Add(this.tabPage2);
            this.tbcStudent.Location = new System.Drawing.Point(-4, -23);
            this.tbcStudent.Name = "tbcStudent";
            this.tbcStudent.SelectedIndex = 0;
            this.tbcStudent.Size = new System.Drawing.Size(596, 534);
            this.tbcStudent.TabIndex = 63;
            this.tbcStudent.Visible = false;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.tabPage1.Location = new System.Drawing.Point(4, 23);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(588, 507);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 23);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(588, 507);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // grdDashFees
            // 
            this.grdDashFees.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdDashFees.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdDashFees.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.grdDashFees.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grdDashFees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdDashFees.Dock = System.Windows.Forms.DockStyle.Top;
            this.grdDashFees.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.grdDashFees.Location = new System.Drawing.Point(0, 72);
            this.grdDashFees.MultiSelect = false;
            this.grdDashFees.Name = "grdDashFees";
            this.grdDashFees.ReadOnly = true;
            this.grdDashFees.RowHeadersVisible = false;
            this.grdDashFees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdDashFees.Size = new System.Drawing.Size(588, 433);
            this.grdDashFees.TabIndex = 62;
            this.grdDashFees.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grdDashFees_CellPainting);
            // 
            // panOutstandingUpper
            // 
            this.panOutstandingUpper.BackColor = System.Drawing.Color.Transparent;
            this.panOutstandingUpper.BackgroundImage = global::EdoftExpress.Properties.Resources.btn3;
            this.panOutstandingUpper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panOutstandingUpper.Controls.Add(this.cmbBranch);
            this.panOutstandingUpper.Controls.Add(this.cmbSchool);
            this.panOutstandingUpper.Controls.Add(this.lblBranch);
            this.panOutstandingUpper.Controls.Add(this.lblSchool);
            this.panOutstandingUpper.Controls.Add(this.dtpkToDate);
            this.panOutstandingUpper.Controls.Add(this.lblListBy);
            this.panOutstandingUpper.Controls.Add(this.lblToDate);
            this.panOutstandingUpper.Controls.Add(this.cmbOutStanding);
            this.panOutstandingUpper.Controls.Add(this.lblFromDate);
            this.panOutstandingUpper.Controls.Add(this.dtpkFromDate);
            this.panOutstandingUpper.Dock = System.Windows.Forms.DockStyle.Top;
            this.panOutstandingUpper.Location = new System.Drawing.Point(0, 0);
            this.panOutstandingUpper.Name = "panOutstandingUpper";
            this.panOutstandingUpper.Size = new System.Drawing.Size(588, 72);
            this.panOutstandingUpper.TabIndex = 61;
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(242, 6);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(121, 22);
            this.cmbBranch.TabIndex = 9;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            // 
            // cmbSchool
            // 
            this.cmbSchool.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSchool.FormattingEnabled = true;
            this.cmbSchool.Location = new System.Drawing.Point(57, 6);
            this.cmbSchool.Name = "cmbSchool";
            this.cmbSchool.Size = new System.Drawing.Size(121, 22);
            this.cmbSchool.TabIndex = 8;
            this.cmbSchool.SelectionChangeCommitted += new System.EventHandler(this.cmbSchool_SelectionChangeCommitted);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(188, 8);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(48, 14);
            this.lblBranch.TabIndex = 7;
            this.lblBranch.Text = "Branch :";
            // 
            // lblSchool
            // 
            this.lblSchool.AutoSize = true;
            this.lblSchool.Location = new System.Drawing.Point(5, 9);
            this.lblSchool.Name = "lblSchool";
            this.lblSchool.Size = new System.Drawing.Size(46, 14);
            this.lblSchool.TabIndex = 5;
            this.lblSchool.Text = "School :";
            // 
            // dtpkToDate
            // 
            this.dtpkToDate.CalendarMonthBackground = System.Drawing.SystemColors.InactiveCaptionText;
            this.dtpkToDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(150)))), ((int)(((byte)(202)))));
            this.dtpkToDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpkToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkToDate.Location = new System.Drawing.Point(222, 45);
            this.dtpkToDate.Name = "dtpkToDate";
            this.dtpkToDate.Size = new System.Drawing.Size(90, 20);
            this.dtpkToDate.TabIndex = 3;
            // 
            // lblListBy
            // 
            this.lblListBy.AutoSize = true;
            this.lblListBy.Location = new System.Drawing.Point(326, 49);
            this.lblListBy.Name = "lblListBy";
            this.lblListBy.Size = new System.Drawing.Size(46, 14);
            this.lblListBy.TabIndex = 1;
            this.lblListBy.Text = "List By :";
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.ForeColor = System.Drawing.Color.Black;
            this.lblToDate.Location = new System.Drawing.Point(170, 49);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(47, 14);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "To Date:";
            // 
            // cmbOutStanding
            // 
            this.cmbOutStanding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutStanding.FormattingEnabled = true;
            this.cmbOutStanding.Items.AddRange(new object[] {
            "Student-wise",
            "Class-wise"});
            this.cmbOutStanding.Location = new System.Drawing.Point(374, 45);
            this.cmbOutStanding.Name = "cmbOutStanding";
            this.cmbOutStanding.Size = new System.Drawing.Size(121, 22);
            this.cmbOutStanding.TabIndex = 0;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.ForeColor = System.Drawing.Color.Black;
            this.lblFromDate.Location = new System.Drawing.Point(3, 49);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(59, 14);
            this.lblFromDate.TabIndex = 1;
            this.lblFromDate.Text = "From Date:";
            // 
            // dtpkFromDate
            // 
            this.dtpkFromDate.CalendarMonthBackground = System.Drawing.SystemColors.InactiveCaptionText;
            this.dtpkFromDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(150)))), ((int)(((byte)(202)))));
            this.dtpkFromDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpkFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkFromDate.Location = new System.Drawing.Point(63, 45);
            this.dtpkFromDate.Name = "dtpkFromDate";
            this.dtpkFromDate.Size = new System.Drawing.Size(90, 20);
            this.dtpkFromDate.TabIndex = 0;
            // 
            // tbpMonthly
            // 
            this.tbpMonthly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.tbpMonthly.Location = new System.Drawing.Point(4, 23);
            this.tbpMonthly.Name = "tbpMonthly";
            this.tbpMonthly.Padding = new System.Windows.Forms.Padding(3);
            this.tbpMonthly.Size = new System.Drawing.Size(588, 507);
            this.tbpMonthly.TabIndex = 0;
            this.tbpMonthly.Text = "Fee Collection";
            this.tbpMonthly.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Location = new System.Drawing.Point(3, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 25);
            this.label1.TabIndex = 15;
            this.label1.Text = "EDOFT Dashboard";
            // 
            // lblDashboardGrid
            // 
            this.lblDashboardGrid.AutoSize = true;
            this.lblDashboardGrid.BackColor = System.Drawing.Color.Transparent;
            this.lblDashboardGrid.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardGrid.ForeColor = System.Drawing.Color.White;
            this.lblDashboardGrid.Location = new System.Drawing.Point(631, -22);
            this.lblDashboardGrid.Name = "lblDashboardGrid";
            this.lblDashboardGrid.Size = new System.Drawing.Size(123, 16);
            this.lblDashboardGrid.TabIndex = 16;
            this.lblDashboardGrid.Text = "Teachers Schedule ";
            this.lblDashboardGrid.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 178);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 18;
            // 
            // btnDashFees
            // 
            this.btnDashFees.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;
            this.btnDashFees.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnDashFees.FlatAppearance.BorderSize = 0;
            this.btnDashFees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashFees.Location = new System.Drawing.Point(3, 3);
            this.btnDashFees.Name = "btnDashFees";
            this.btnDashFees.Size = new System.Drawing.Size(67, 31);
            this.btnDashFees.TabIndex = 0;
            this.btnDashFees.Tag = "0";
            this.btnDashFees.Text = "Fees";
            this.btnDashFees.UseVisualStyleBackColor = true;
            this.btnDashFees.MouseLeave += new System.EventHandler(this.btn1_MouseLeave);
            this.btnDashFees.Click += new System.EventHandler(this.btnDashFees_Click);
            this.btnDashFees.MouseEnter += new System.EventHandler(this.btn1_MouseEnter);
            // 
            // btnDashStudent
            // 
            this.btnDashStudent.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDashStudent.BackgroundImage")));
            this.btnDashStudent.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnDashStudent.Enabled = false;
            this.btnDashStudent.FlatAppearance.BorderSize = 0;
            this.btnDashStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashStudent.Location = new System.Drawing.Point(72, 3);
            this.btnDashStudent.Name = "btnDashStudent";
            this.btnDashStudent.Size = new System.Drawing.Size(67, 31);
            this.btnDashStudent.TabIndex = 1;
            this.btnDashStudent.Tag = "0";
            this.btnDashStudent.Text = "Student";
            this.btnDashStudent.UseVisualStyleBackColor = true;
            this.btnDashStudent.MouseLeave += new System.EventHandler(this.btn1_MouseLeave);
            this.btnDashStudent.Click += new System.EventHandler(this.btnDashStudent_Click);
            this.btnDashStudent.MouseEnter += new System.EventHandler(this.btn1_MouseEnter);
            // 
            // btnDashEmployee
            // 
            this.btnDashEmployee.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDashEmployee.BackgroundImage")));
            this.btnDashEmployee.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnDashEmployee.Enabled = false;
            this.btnDashEmployee.FlatAppearance.BorderSize = 0;
            this.btnDashEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashEmployee.Location = new System.Drawing.Point(210, 3);
            this.btnDashEmployee.Name = "btnDashEmployee";
            this.btnDashEmployee.Size = new System.Drawing.Size(67, 31);
            this.btnDashEmployee.TabIndex = 3;
            this.btnDashEmployee.Tag = "0";
            this.btnDashEmployee.Text = "Employee";
            this.btnDashEmployee.UseVisualStyleBackColor = true;
            this.btnDashEmployee.MouseLeave += new System.EventHandler(this.btn1_MouseLeave);
            this.btnDashEmployee.Click += new System.EventHandler(this.btnDashEmployee_Click);
            this.btnDashEmployee.MouseEnter += new System.EventHandler(this.btn1_MouseEnter);
            // 
            // btnDashTimeTable
            // 
            this.btnDashTimeTable.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDashTimeTable.BackgroundImage")));
            this.btnDashTimeTable.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnDashTimeTable.Enabled = false;
            this.btnDashTimeTable.FlatAppearance.BorderSize = 0;
            this.btnDashTimeTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashTimeTable.Location = new System.Drawing.Point(279, 3);
            this.btnDashTimeTable.Name = "btnDashTimeTable";
            this.btnDashTimeTable.Size = new System.Drawing.Size(67, 31);
            this.btnDashTimeTable.TabIndex = 4;
            this.btnDashTimeTable.Tag = "0";
            this.btnDashTimeTable.Text = "Timetable";
            this.btnDashTimeTable.UseVisualStyleBackColor = true;
            this.btnDashTimeTable.MouseLeave += new System.EventHandler(this.btn1_MouseLeave);
            this.btnDashTimeTable.Click += new System.EventHandler(this.btnDashTimetable_Click);
            this.btnDashTimeTable.MouseEnter += new System.EventHandler(this.btn1_MouseEnter);
            // 
            // btnDashReports
            // 
            this.btnDashReports.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDashReports.BackgroundImage")));
            this.btnDashReports.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnDashReports.Enabled = false;
            this.btnDashReports.FlatAppearance.BorderSize = 0;
            this.btnDashReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashReports.Location = new System.Drawing.Point(348, 3);
            this.btnDashReports.Name = "btnDashReports";
            this.btnDashReports.Size = new System.Drawing.Size(67, 31);
            this.btnDashReports.TabIndex = 5;
            this.btnDashReports.Tag = "0";
            this.btnDashReports.Text = "Reports";
            this.btnDashReports.UseVisualStyleBackColor = true;
            this.btnDashReports.MouseLeave += new System.EventHandler(this.btn1_MouseLeave);
            this.btnDashReports.Click += new System.EventHandler(this.btnDashReports_Click);
            this.btnDashReports.MouseEnter += new System.EventHandler(this.btn1_MouseEnter);
            // 
            // btnDashTeacher
            // 
            this.btnDashTeacher.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDashTeacher.BackgroundImage")));
            this.btnDashTeacher.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnDashTeacher.Enabled = false;
            this.btnDashTeacher.FlatAppearance.BorderSize = 0;
            this.btnDashTeacher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashTeacher.Location = new System.Drawing.Point(141, 3);
            this.btnDashTeacher.Name = "btnDashTeacher";
            this.btnDashTeacher.Size = new System.Drawing.Size(67, 31);
            this.btnDashTeacher.TabIndex = 2;
            this.btnDashTeacher.Tag = "0";
            this.btnDashTeacher.Text = "Teacher";
            this.btnDashTeacher.UseVisualStyleBackColor = true;
            this.btnDashTeacher.MouseLeave += new System.EventHandler(this.btn1_MouseLeave);
            this.btnDashTeacher.Click += new System.EventHandler(this.btnDashTeacher_Click);
            this.btnDashTeacher.MouseEnter += new System.EventHandler(this.btn1_MouseEnter);
            // 
            // panDash
            // 
            this.panDash.BackColor = System.Drawing.Color.Transparent;
            this.panDash.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.panDash.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panDash.Controls.Add(this.btnDashTeacher);
            this.panDash.Controls.Add(this.btnDashEmployee);
            this.panDash.Controls.Add(this.btnDashStudent);
            this.panDash.Controls.Add(this.btnDashReports);
            this.panDash.Controls.Add(this.btnDashTimeTable);
            this.panDash.Controls.Add(this.btnDashFees);
            this.panDash.Location = new System.Drawing.Point(211, 11);
            this.panDash.Name = "panDash";
            this.panDash.Size = new System.Drawing.Size(596, 36);
            this.panDash.TabIndex = 20;
            // 
            // frmDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(807, 623);
            this.ControlBox = false;
            this.Controls.Add(this.panDash);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.penTab);
            this.Controls.Add(this.lblDashboardGrid);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.penIcons);
            this.Name = "frmDashBoard";
            this.Text = "Dash Board";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDashBoard_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmDashBoard_FormClosing);
            this.penIcons.ResumeLayout(false);
            this.penTab.ResumeLayout(false);
            this.tbpcDashFees.ResumeLayout(false);
            this.tbpDefaulter.ResumeLayout(false);
            this.tbcStudent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdDashFees)).EndInit();
            this.panOutstandingUpper.ResumeLayout(false);
            this.panOutstandingUpper.PerformLayout();
            this.panDash.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel penIcons;
        private System.Windows.Forms.Button btnEmployee;
        private System.Windows.Forms.Button btnStudent;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Button btnResult;
        private System.Windows.Forms.Button btnFees;
        private System.Windows.Forms.Button btnInstitute;
        private System.Windows.Forms.Button btnTimetable;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.ToolTip toolTipPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDashboardGrid;
        private System.Windows.Forms.Panel penTab;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpkFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpkToDate;
        private System.Windows.Forms.Button btnDashFees;
        private System.Windows.Forms.Button btnDashStudent;
        private System.Windows.Forms.Button btnDashEmployee;
        private System.Windows.Forms.Button btnDashTimeTable;
        private System.Windows.Forms.Button btnDashReports;
        private System.Windows.Forms.Button btnDashTeacher;
        private System.Windows.Forms.Panel panDash;
        private System.Windows.Forms.TabControl tbpcDashFees;
        private System.Windows.Forms.TabPage tbpMonthly;
        private System.Windows.Forms.TabPage tbpDefaulter;
        private System.Windows.Forms.DataGridView grdDashFees;
        private System.Windows.Forms.Panel panOutstandingUpper;
        private System.Windows.Forms.Label lblListBy;
        private System.Windows.Forms.ComboBox cmbOutStanding;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblSchool;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.ComboBox cmbSchool;
        private System.Windows.Forms.TabControl tbcStudent;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;

    }
}