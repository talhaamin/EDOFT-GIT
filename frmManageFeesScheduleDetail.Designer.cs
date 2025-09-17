namespace EdoftExpress
{
    partial class frmManageFeesScheduleDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageFeesScheduleDetail));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlbBranch = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.tbcFeesSchedule = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.btnAddFeesSchedule = new System.Windows.Forms.Button();
            this.btnAddFeesType = new System.Windows.Forms.Button();
            this.cmbFeesType = new System.Windows.Forms.ComboBox();
            this.lblFeesType = new System.Windows.Forms.Label();
            this.dtpkDueDate = new System.Windows.Forms.DateTimePicker();
            this.lblYear = new System.Windows.Forms.Label();
            this.numericUpDownYear = new System.Windows.Forms.NumericUpDown();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.lblMonth = new System.Windows.Forms.Label();
            this.btnAddClass = new System.Windows.Forms.Button();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.btnAddBranch = new System.Windows.Forms.Button();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHFeeSchedule = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.grdFeesScheduleDetail = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewLinkColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewLinkColumn();
            this.ColFeesScheduleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFeesScheduleDetailId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFeesTypeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlbBranch.SuspendLayout();
            this.tbcFeesSchedule.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdFeesScheduleDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.TabIndex = 1;
            // 
            // tlbBranch
            // 
            this.tlbBranch.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbBranch.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbBranch.Location = new System.Drawing.Point(0, 94);
            this.tlbBranch.Name = "tlbBranch";
            this.tlbBranch.Size = new System.Drawing.Size(899, 25);
            this.tlbBranch.TabIndex = 15;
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
            // tbcFeesSchedule
            // 
            this.tbcFeesSchedule.Controls.Add(this.tbpGeneral);
            this.tbcFeesSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcFeesSchedule.Location = new System.Drawing.Point(0, 119);
            this.tbcFeesSchedule.Name = "tbcFeesSchedule";
            this.tbcFeesSchedule.SelectedIndex = 0;
            this.tbcFeesSchedule.Size = new System.Drawing.Size(899, 435);
            this.tbcFeesSchedule.TabIndex = 0;
            this.tbcFeesSchedule.TabStop = false;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpGeneral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpGeneral.Controls.Add(this.btnAddFeesSchedule);
            this.tbpGeneral.Controls.Add(this.btnAddFeesType);
            this.tbpGeneral.Controls.Add(this.cmbFeesType);
            this.tbpGeneral.Controls.Add(this.lblFeesType);
            this.tbpGeneral.Controls.Add(this.dtpkDueDate);
            this.tbpGeneral.Controls.Add(this.lblYear);
            this.tbpGeneral.Controls.Add(this.numericUpDownYear);
            this.tbpGeneral.Controls.Add(this.cmbMonth);
            this.tbpGeneral.Controls.Add(this.lblMonth);
            this.tbpGeneral.Controls.Add(this.btnAddClass);
            this.tbpGeneral.Controls.Add(this.cmbClass);
            this.tbpGeneral.Controls.Add(this.lblClass);
            this.tbpGeneral.Controls.Add(this.btnAddBranch);
            this.tbpGeneral.Controls.Add(this.cmbBranch);
            this.tbpGeneral.Controls.Add(this.txtId);
            this.tbpGeneral.Controls.Add(this.lblDueDate);
            this.tbpGeneral.Controls.Add(this.btnAddInstitute);
            this.tbpGeneral.Controls.Add(this.cmbInstitute);
            this.tbpGeneral.Controls.Add(this.lblBranch);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHFeeSchedule);
            this.tbpGeneral.Controls.Add(this.lblInstitute);
            this.tbpGeneral.Controls.Add(this.grdFeesScheduleDetail);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Size = new System.Drawing.Size(891, 409);
            this.tbpGeneral.TabIndex = 0;
            this.tbpGeneral.Text = "General";
            // 
            // btnAddFeesSchedule
            // 
            this.btnAddFeesSchedule.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.btnAddFeesSchedule.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddFeesSchedule.Location = new System.Drawing.Point(740, 113);
            this.btnAddFeesSchedule.Name = "btnAddFeesSchedule";
            this.btnAddFeesSchedule.Size = new System.Drawing.Size(75, 23);
            this.btnAddFeesSchedule.TabIndex = 80;
            this.btnAddFeesSchedule.Text = "Add";
            this.btnAddFeesSchedule.UseVisualStyleBackColor = true;
            this.btnAddFeesSchedule.Click += new System.EventHandler(this.btnAddFeesSchedule_Click);
            // 
            // btnAddFeesType
            // 
            this.btnAddFeesType.BackgroundImage = global::EdoftExpress.Properties.Resources.DownArrow;
            this.btnAddFeesType.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddFeesType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFeesType.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddFeesType.Location = new System.Drawing.Point(370, 115);
            this.btnAddFeesType.Name = "btnAddFeesType";
            this.btnAddFeesType.Size = new System.Drawing.Size(25, 21);
            this.btnAddFeesType.TabIndex = 79;
            this.btnAddFeesType.TabStop = false;
            this.btnAddFeesType.UseVisualStyleBackColor = true;
            this.btnAddFeesType.Click += new System.EventHandler(this.btnAddFeesType_Click);
            // 
            // cmbFeesType
            // 
            this.cmbFeesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFeesType.FormattingEnabled = true;
            this.cmbFeesType.Location = new System.Drawing.Point(154, 115);
            this.cmbFeesType.Name = "cmbFeesType";
            this.cmbFeesType.Size = new System.Drawing.Size(214, 21);
            this.cmbFeesType.TabIndex = 3;
            this.cmbFeesType.SelectionChangeCommitted += new System.EventHandler(this.cmbFeesType_SelectionChangeCommitted);
            this.cmbFeesType.SelectedValueChanged += new System.EventHandler(this.cmbFeesType_SelectedValueChanged);
            this.cmbFeesType.TextChanged += new System.EventHandler(this.cmbInstitute_TextChanged);
            // 
            // lblFeesType
            // 
            this.lblFeesType.AutoSize = true;
            this.lblFeesType.BackColor = System.Drawing.Color.Transparent;
            this.lblFeesType.Location = new System.Drawing.Point(12, 115);
            this.lblFeesType.Name = "lblFeesType";
            this.lblFeesType.Size = new System.Drawing.Size(64, 13);
            this.lblFeesType.TabIndex = 78;
            this.lblFeesType.Text = "Fees Type *";
            // 
            // dtpkDueDate
            // 
            this.dtpkDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkDueDate.Location = new System.Drawing.Point(574, 90);
            this.dtpkDueDate.Name = "dtpkDueDate";
            this.dtpkDueDate.Size = new System.Drawing.Size(241, 20);
            this.dtpkDueDate.TabIndex = 6;
            this.dtpkDueDate.ValueChanged += new System.EventHandler(this.cmbInstitute_TextChanged);
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.BackColor = System.Drawing.Color.Transparent;
            this.lblYear.Location = new System.Drawing.Point(432, 43);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(29, 13);
            this.lblYear.TabIndex = 76;
            this.lblYear.Text = "Year";
            // 
            // numericUpDownYear
            // 
            this.numericUpDownYear.Location = new System.Drawing.Point(574, 43);
            this.numericUpDownYear.Maximum = new decimal(new int[] {
            2008,
            0,
            0,
            0});
            this.numericUpDownYear.Minimum = new decimal(new int[] {
            1995,
            0,
            0,
            0});
            this.numericUpDownYear.Name = "numericUpDownYear";
            this.numericUpDownYear.Size = new System.Drawing.Size(241, 20);
            this.numericUpDownYear.TabIndex = 4;
            this.numericUpDownYear.Value = new decimal(new int[] {
            2008,
            0,
            0,
            0});
            this.numericUpDownYear.ValueChanged += new System.EventHandler(this.cmbInstitute_TextChanged);
            // 
            // cmbMonth
            // 
            this.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April ",
            "May",
            "June",
            "Jully",
            "August",
            "September",
            "October",
            "November",
            "December"});
            this.cmbMonth.Location = new System.Drawing.Point(574, 66);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(241, 21);
            this.cmbMonth.TabIndex = 5;
            this.cmbMonth.SelectionChangeCommitted += new System.EventHandler(this.cmbMonth_SelectionChangeCommitted);
            this.cmbMonth.TextChanged += new System.EventHandler(this.cmbInstitute_TextChanged);
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.BackColor = System.Drawing.Color.Transparent;
            this.lblMonth.Location = new System.Drawing.Point(434, 66);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(37, 13);
            this.lblMonth.TabIndex = 75;
            this.lblMonth.Text = "Month";
            // 
            // btnAddClass
            // 
            this.btnAddClass.BackgroundImage = global::EdoftExpress.Properties.Resources.DownArrow;
            this.btnAddClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClass.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddClass.Location = new System.Drawing.Point(370, 91);
            this.btnAddClass.Name = "btnAddClass";
            this.btnAddClass.Size = new System.Drawing.Size(25, 21);
            this.btnAddClass.TabIndex = 71;
            this.btnAddClass.TabStop = false;
            this.btnAddClass.UseVisualStyleBackColor = true;
            this.btnAddClass.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(154, 91);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(214, 21);
            this.cmbClass.TabIndex = 2;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.cmbClass_SelectionChangeCommitted);
            this.cmbClass.SelectedValueChanged += new System.EventHandler(this.cmbClass_SelectedValueChanged);
            this.cmbClass.TextChanged += new System.EventHandler(this.cmbInstitute_TextChanged);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Location = new System.Drawing.Point(12, 91);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(39, 13);
            this.lblClass.TabIndex = 70;
            this.lblClass.Text = "Class *";
            // 
            // btnAddBranch
            // 
            this.btnAddBranch.BackgroundImage = global::EdoftExpress.Properties.Resources.DownArrow;
            this.btnAddBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddBranch.Location = new System.Drawing.Point(370, 67);
            this.btnAddBranch.Name = "btnAddBranch";
            this.btnAddBranch.Size = new System.Drawing.Size(25, 21);
            this.btnAddBranch.TabIndex = 68;
            this.btnAddBranch.TabStop = false;
            this.btnAddBranch.UseVisualStyleBackColor = true;
            this.btnAddBranch.Click += new System.EventHandler(this.btnAddBranch_Click);
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(154, 67);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(214, 21);
            this.cmbBranch.TabIndex = 1;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            this.cmbBranch.SelectedValueChanged += new System.EventHandler(this.cmbBranch_SelectedValueChanged);
            this.cmbBranch.TextChanged += new System.EventHandler(this.cmbInstitute_TextChanged);
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(686, 3);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 67;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.BackColor = System.Drawing.Color.Transparent;
            this.lblDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblDueDate.ForeColor = System.Drawing.Color.Black;
            this.lblDueDate.Location = new System.Drawing.Point(432, 90);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(53, 13);
            this.lblDueDate.TabIndex = 65;
            this.lblDueDate.Text = "Due Date";
            // 
            // btnAddInstitute
            // 
            this.btnAddInstitute.BackgroundImage = global::EdoftExpress.Properties.Resources.DownArrow;
            this.btnAddInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddInstitute.Location = new System.Drawing.Point(370, 43);
            this.btnAddInstitute.Name = "btnAddInstitute";
            this.btnAddInstitute.Size = new System.Drawing.Size(25, 21);
            this.btnAddInstitute.TabIndex = 40;
            this.btnAddInstitute.TabStop = false;
            this.btnAddInstitute.UseVisualStyleBackColor = true;
            this.btnAddInstitute.Click += new System.EventHandler(this.btnAddInstitute_Click);
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(154, 43);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(214, 21);
            this.cmbInstitute.TabIndex = 0;
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            this.cmbInstitute.SelectedValueChanged += new System.EventHandler(this.cmbInstitute_SelectedValueChanged);
            this.cmbInstitute.TextChanged += new System.EventHandler(this.cmbInstitute_TextChanged);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            this.lblBranch.Location = new System.Drawing.Point(12, 67);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(48, 13);
            this.lblBranch.TabIndex = 52;
            this.lblBranch.Text = "Branch *";
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(104, 24);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(711, 1);
            this.picLine.TabIndex = 50;
            this.picLine.TabStop = false;
            // 
            // lblHFeeSchedule
            // 
            this.lblHFeeSchedule.AutoSize = true;
            this.lblHFeeSchedule.BackColor = System.Drawing.Color.Transparent;
            this.lblHFeeSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHFeeSchedule.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHFeeSchedule.Location = new System.Drawing.Point(4, 14);
            this.lblHFeeSchedule.Name = "lblHFeeSchedule";
            this.lblHFeeSchedule.Size = new System.Drawing.Size(104, 16);
            this.lblHFeeSchedule.TabIndex = 48;
            this.lblHFeeSchedule.Text = "Fee Schedule";
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Location = new System.Drawing.Point(12, 43);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(48, 13);
            this.lblInstitute.TabIndex = 42;
            this.lblInstitute.Text = "Institute*";
            // 
            // grdFeesScheduleDetail
            // 
            this.grdFeesScheduleDetail.AllowUserToAddRows = false;
            this.grdFeesScheduleDetail.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdFeesScheduleDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdFeesScheduleDetail.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.grdFeesScheduleDetail.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdFeesScheduleDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grdFeesScheduleDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdFeesScheduleDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.ColFeesScheduleId,
            this.ColFeesScheduleDetailId,
            this.ColDueDate,
            this.ColFeesTypeId,
            this.ColDescription,
            this.ColMonth});
            this.grdFeesScheduleDetail.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.grdFeesScheduleDetail.Location = new System.Drawing.Point(81, 187);
            this.grdFeesScheduleDetail.MultiSelect = false;
            this.grdFeesScheduleDetail.Name = "grdFeesScheduleDetail";
            this.grdFeesScheduleDetail.ReadOnly = true;
            this.grdFeesScheduleDetail.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdFeesScheduleDetail.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.grdFeesScheduleDetail.RowHeadersVisible = false;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdFeesScheduleDetail.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.grdFeesScheduleDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdFeesScheduleDetail.Size = new System.Drawing.Size(736, 203);
            this.grdFeesScheduleDetail.TabIndex = 82;
            this.grdFeesScheduleDetail.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdFeesScheduleDetail_CellMouseClick);
            this.grdFeesScheduleDetail.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdFeesScheduleDetail_RowEnter_1);
            this.grdFeesScheduleDetail.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.grdFeesScheduleDetail_RowsAdded);
            this.grdFeesScheduleDetail.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grdFeesScheduleDetail_CellPainting);
            // 
            // Column1
            // 
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.NullValue = "Edit";
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.Column1.DefaultCellStyle = dataGridViewCellStyle3;
            this.Column1.HeaderText = "Edit";
            this.Column1.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.Column1.LinkColor = System.Drawing.Color.DeepSkyBlue;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column1.Text = "Edit";
            this.Column1.ToolTipText = "Edit";
            this.Column1.Width = 50;
            // 
            // Column2
            // 
            dataGridViewCellStyle4.NullValue = "Delete";
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.Column2.DefaultCellStyle = dataGridViewCellStyle4;
            this.Column2.HeaderText = "Delete";
            this.Column2.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.Column2.LinkColor = System.Drawing.Color.DeepSkyBlue;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column2.Text = "Delete";
            this.Column2.ToolTipText = "Delete";
            this.Column2.Width = 50;
            // 
            // ColFeesScheduleId
            // 
            this.ColFeesScheduleId.HeaderText = "FeesScheduleId";
            this.ColFeesScheduleId.Name = "ColFeesScheduleId";
            this.ColFeesScheduleId.ReadOnly = true;
            this.ColFeesScheduleId.Visible = false;
            // 
            // ColFeesScheduleDetailId
            // 
            this.ColFeesScheduleDetailId.HeaderText = "FeesScheduleDetailId";
            this.ColFeesScheduleDetailId.Name = "ColFeesScheduleDetailId";
            this.ColFeesScheduleDetailId.ReadOnly = true;
            this.ColFeesScheduleDetailId.Visible = false;
            // 
            // ColDueDate
            // 
            this.ColDueDate.HeaderText = "Due Date";
            this.ColDueDate.Name = "ColDueDate";
            this.ColDueDate.ReadOnly = true;
            this.ColDueDate.Width = 205;
            // 
            // ColFeesTypeId
            // 
            this.ColFeesTypeId.HeaderText = "FeesTypeId";
            this.ColFeesTypeId.Name = "ColFeesTypeId";
            this.ColFeesTypeId.ReadOnly = true;
            this.ColFeesTypeId.Visible = false;
            // 
            // ColDescription
            // 
            this.ColDescription.HeaderText = "Fees Type";
            this.ColDescription.Name = "ColDescription";
            this.ColDescription.ReadOnly = true;
            this.ColDescription.Width = 205;
            // 
            // ColMonth
            // 
            this.ColMonth.HeaderText = "Month";
            this.ColMonth.Name = "ColMonth";
            this.ColMonth.ReadOnly = true;
            this.ColMonth.Width = 205;
            // 
            // frmManageFeesScheduleDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tbcFeesSchedule);
            this.Controls.Add(this.tlbBranch);
            this.Name = "frmManageFeesScheduleDetail";
            this.Load += new System.EventHandler(this.frmManageFeesScheduleDetail_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageFeesScheduleDetail_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageFeesScheduleDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tlbBranch, 0);
            this.Controls.SetChildIndex(this.tbcFeesSchedule, 0);
            this.tlbBranch.ResumeLayout(false);
            this.tlbBranch.PerformLayout();
            this.tbcFeesSchedule.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdFeesScheduleDetail)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tlbBranch;
        public System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnSaveandNew;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.TabControl tbcFeesSchedule;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblDueDate;
        public System.Windows.Forms.Button btnAddInstitute;
        public System.Windows.Forms.ComboBox cmbInstitute;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHFeeSchedule;
        private System.Windows.Forms.Label lblInstitute;
        public System.Windows.Forms.Button btnAddClass;
        public System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblClass;
        public System.Windows.Forms.Button btnAddBranch;
        public System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numericUpDownYear;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.DateTimePicker dtpkDueDate;
        public System.Windows.Forms.Button btnAddFeesType;
        public System.Windows.Forms.ComboBox cmbFeesType;
        private System.Windows.Forms.Label lblFeesType;
        private System.Windows.Forms.Button btnAddFeesSchedule;
        protected System.Windows.Forms.DataGridView grdFeesScheduleDetail;
        private System.Windows.Forms.DataGridViewLinkColumn Column1;
        private System.Windows.Forms.DataGridViewLinkColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFeesScheduleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFeesScheduleDetailId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFeesTypeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMonth;
    }
}
