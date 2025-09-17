namespace EdoftExpress
{
    partial class frmStudentFeesDiscount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStudentFeesDiscount));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splt = new System.Windows.Forms.SplitContainer();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblDiscountDetail = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grdFeesDiscount = new System.Windows.Forms.DataGridView();
            this.Column5 = new System.Windows.Forms.DataGridViewLinkColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewLinkColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFeesTypeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPayableFees = new System.Windows.Forms.Label();
            this.txtPayableFees = new System.Windows.Forms.TextBox();
            this.btnAddDiscount = new System.Windows.Forms.Button();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.btnAddFeesType = new System.Windows.Forms.Button();
            this.cmbFeesType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtActualFees = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.label39 = new System.Windows.Forms.Label();
            this.grdStudent = new System.Windows.Forms.DataGridView();
            this.colRemove = new System.Windows.Forms.DataGridViewLinkColumn();
            this.colClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoll = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStudent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFather = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClassId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStdId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRollNo = new System.Windows.Forms.TextBox();
            this.txtGRNo = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblGRNO = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pic = new System.Windows.Forms.PictureBox();
            this.lblStudent = new System.Windows.Forms.Label();
            this.splt.Panel1.SuspendLayout();
            this.splt.Panel2.SuspendLayout();
            this.splt.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdFeesDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdStudent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.Size = new System.Drawing.Size(231, 94);
            this.btnMainBar.Text = "Fees Discount";
            // 
            // splt
            // 
            this.splt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splt.Location = new System.Drawing.Point(0, 94);
            this.splt.Name = "splt";
            this.splt.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splt.Panel1
            // 
            this.splt.Panel1.Controls.Add(this.toolStrip1);
            // 
            // splt.Panel2
            // 
            this.splt.Panel2.AutoScroll = true;
            this.splt.Panel2.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.splt.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.splt.Panel2.Controls.Add(this.cmbClass);
            this.splt.Panel2.Controls.Add(this.lblClass);
            this.splt.Panel2.Controls.Add(this.lblDiscountDetail);
            this.splt.Panel2.Controls.Add(this.pictureBox1);
            this.splt.Panel2.Controls.Add(this.grdFeesDiscount);
            this.splt.Panel2.Controls.Add(this.lblPayableFees);
            this.splt.Panel2.Controls.Add(this.txtPayableFees);
            this.splt.Panel2.Controls.Add(this.btnAddDiscount);
            this.splt.Panel2.Controls.Add(this.lblDiscount);
            this.splt.Panel2.Controls.Add(this.txtDiscount);
            this.splt.Panel2.Controls.Add(this.btnAddFeesType);
            this.splt.Panel2.Controls.Add(this.cmbFeesType);
            this.splt.Panel2.Controls.Add(this.label1);
            this.splt.Panel2.Controls.Add(this.txtActualFees);
            this.splt.Panel2.Controls.Add(this.label5);
            this.splt.Panel2.Controls.Add(this.cmbInstitute);
            this.splt.Panel2.Controls.Add(this.lblBranch);
            this.splt.Panel2.Controls.Add(this.lblInstitute);
            this.splt.Panel2.Controls.Add(this.cmbBranch);
            this.splt.Panel2.Controls.Add(this.label39);
            this.splt.Panel2.Controls.Add(this.grdStudent);
            this.splt.Panel2.Controls.Add(this.txtRollNo);
            this.splt.Panel2.Controls.Add(this.txtGRNo);
            this.splt.Panel2.Controls.Add(this.btnSearch);
            this.splt.Panel2.Controls.Add(this.lblGRNO);
            this.splt.Panel2.Controls.Add(this.label6);
            this.splt.Panel2.Controls.Add(this.pic);
            this.splt.Panel2.Controls.Add(this.lblStudent);
            this.splt.Size = new System.Drawing.Size(916, 552);
            this.splt.SplitterDistance = 25;
            this.splt.SplitterWidth = 1;
            this.splt.TabIndex = 234;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(916, 25);
            this.toolStrip1.TabIndex = 234;
            this.toolStrip1.Text = "toolStrip1";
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
            // cmbClass
            // 
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(185, 76);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(190, 21);
            this.cmbClass.TabIndex = 273;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Location = new System.Drawing.Point(57, 76);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(32, 13);
            this.lblClass.TabIndex = 274;
            this.lblClass.Text = "Class";
            // 
            // lblDiscountDetail
            // 
            this.lblDiscountDetail.AutoSize = true;
            this.lblDiscountDetail.BackColor = System.Drawing.Color.Transparent;
            this.lblDiscountDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountDetail.Location = new System.Drawing.Point(430, 319);
            this.lblDiscountDetail.Name = "lblDiscountDetail";
            this.lblDiscountDetail.Size = new System.Drawing.Size(94, 13);
            this.lblDiscountDetail.TabIndex = 272;
            this.lblDiscountDetail.Text = "Discount Detail";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(63, 305);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(748, 1);
            this.pictureBox1.TabIndex = 271;
            this.pictureBox1.TabStop = false;
            // 
            // grdFeesDiscount
            // 
            this.grdFeesDiscount.AllowUserToAddRows = false;
            this.grdFeesDiscount.AllowUserToDeleteRows = false;
            this.grdFeesDiscount.AllowUserToResizeColumns = false;
            this.grdFeesDiscount.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdFeesDiscount.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdFeesDiscount.BackgroundColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.grdFeesDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdFeesDiscount.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grdFeesDiscount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdFeesDiscount.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column5,
            this.Column6,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.colFeesTypeId});
            this.grdFeesDiscount.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.grdFeesDiscount.Location = new System.Drawing.Point(430, 335);
            this.grdFeesDiscount.MultiSelect = false;
            this.grdFeesDiscount.Name = "grdFeesDiscount";
            this.grdFeesDiscount.ReadOnly = true;
            this.grdFeesDiscount.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdFeesDiscount.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.grdFeesDiscount.RowHeadersVisible = false;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdFeesDiscount.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.grdFeesDiscount.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdFeesDiscount.Size = new System.Drawing.Size(460, 107);
            this.grdFeesDiscount.TabIndex = 270;
            this.grdFeesDiscount.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grdStudent_CellPainting);
            this.grdFeesDiscount.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdFeesDiscount_CellContentClick);
            // 
            // Column5
            // 
            dataGridViewCellStyle3.NullValue = "Edit";
            this.Column5.DefaultCellStyle = dataGridViewCellStyle3;
            this.Column5.HeaderText = "Edit";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column5.Width = 40;
            // 
            // Column6
            // 
            dataGridViewCellStyle4.NullValue = "Delete";
            this.Column6.DefaultCellStyle = dataGridViewCellStyle4;
            this.Column6.HeaderText = "Delete";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column6.Width = 45;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Fees Type";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 95;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Actual Amount";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Discount";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 80;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "PayableAmount";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 80;
            // 
            // colFeesTypeId
            // 
            this.colFeesTypeId.HeaderText = "FeesTypeId";
            this.colFeesTypeId.Name = "colFeesTypeId";
            this.colFeesTypeId.ReadOnly = true;
            this.colFeesTypeId.Visible = false;
            // 
            // lblPayableFees
            // 
            this.lblPayableFees.AutoSize = true;
            this.lblPayableFees.BackColor = System.Drawing.Color.Transparent;
            this.lblPayableFees.Location = new System.Drawing.Point(57, 379);
            this.lblPayableFees.Name = "lblPayableFees";
            this.lblPayableFees.Size = new System.Drawing.Size(71, 13);
            this.lblPayableFees.TabIndex = 269;
            this.lblPayableFees.Text = "Payable Fees";
            // 
            // txtPayableFees
            // 
            this.txtPayableFees.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtPayableFees.Location = new System.Drawing.Point(185, 379);
            this.txtPayableFees.MaxLength = 40;
            this.txtPayableFees.Name = "txtPayableFees";
            this.txtPayableFees.ReadOnly = true;
            this.txtPayableFees.Size = new System.Drawing.Size(190, 20);
            this.txtPayableFees.TabIndex = 268;
            this.txtPayableFees.Tag = "RelativeReqField";
            // 
            // btnAddDiscount
            // 
            this.btnAddDiscount.BackgroundImage = global::EdoftExpress.Properties.Resources.btn3;
            this.btnAddDiscount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddDiscount.Enabled = false;
            this.btnAddDiscount.FlatAppearance.BorderSize = 0;
            this.btnAddDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDiscount.Location = new System.Drawing.Point(300, 403);
            this.btnAddDiscount.Name = "btnAddDiscount";
            this.btnAddDiscount.Size = new System.Drawing.Size(75, 23);
            this.btnAddDiscount.TabIndex = 266;
            this.btnAddDiscount.Text = "Add";
            this.btnAddDiscount.UseVisualStyleBackColor = true;
            this.btnAddDiscount.Click += new System.EventHandler(this.btnAddDiscount_Click);
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.BackColor = System.Drawing.Color.Transparent;
            this.lblDiscount.Location = new System.Drawing.Point(57, 357);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(49, 13);
            this.lblDiscount.TabIndex = 267;
            this.lblDiscount.Text = "Discount";
            // 
            // txtDiscount
            // 
            this.txtDiscount.Enabled = false;
            this.txtDiscount.Location = new System.Drawing.Point(185, 357);
            this.txtDiscount.MaxLength = 40;
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(190, 20);
            this.txtDiscount.TabIndex = 265;
            this.txtDiscount.Tag = "RelativeReqField";
            this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);
            // 
            // btnAddFeesType
            // 
            this.btnAddFeesType.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddFeesType.BackgroundImage")));
            this.btnAddFeesType.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddFeesType.Enabled = false;
            this.btnAddFeesType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFeesType.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddFeesType.Location = new System.Drawing.Point(381, 311);
            this.btnAddFeesType.Name = "btnAddFeesType";
            this.btnAddFeesType.Size = new System.Drawing.Size(25, 21);
            this.btnAddFeesType.TabIndex = 264;
            this.btnAddFeesType.UseVisualStyleBackColor = true;
            // 
            // cmbFeesType
            // 
            this.cmbFeesType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFeesType.FormattingEnabled = true;
            this.cmbFeesType.Location = new System.Drawing.Point(185, 312);
            this.cmbFeesType.Name = "cmbFeesType";
            this.cmbFeesType.Size = new System.Drawing.Size(190, 21);
            this.cmbFeesType.TabIndex = 260;
            this.cmbFeesType.SelectedIndexChanged += new System.EventHandler(this.cmbFeesType_SelectedValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(57, 312);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 263;
            this.label1.Text = "Fees Type";
            // 
            // txtActualFees
            // 
            this.txtActualFees.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.txtActualFees.Location = new System.Drawing.Point(185, 335);
            this.txtActualFees.MaxLength = 40;
            this.txtActualFees.Name = "txtActualFees";
            this.txtActualFees.ReadOnly = true;
            this.txtActualFees.Size = new System.Drawing.Size(190, 20);
            this.txtActualFees.TabIndex = 261;
            this.txtActualFees.Tag = "RelativeReqField";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(57, 335);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 13);
            this.label5.TabIndex = 262;
            this.label5.Text = "Actual Fees";
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(185, 30);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(190, 21);
            this.cmbInstitute.TabIndex = 256;
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            this.lblBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblBranch.ForeColor = System.Drawing.Color.Black;
            this.lblBranch.Location = new System.Drawing.Point(57, 53);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(41, 13);
            this.lblBranch.TabIndex = 257;
            this.lblBranch.Text = "Branch";
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Location = new System.Drawing.Point(57, 30);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(44, 13);
            this.lblInstitute.TabIndex = 258;
            this.lblInstitute.Text = "Institute";
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(185, 53);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(190, 21);
            this.cmbBranch.TabIndex = 259;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.btnSearch_Click);
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.BackColor = System.Drawing.Color.Transparent;
            this.label39.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.Location = new System.Drawing.Point(430, 31);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(91, 13);
            this.label39.TabIndex = 255;
            this.label39.Text = "Select Student";
            // 
            // grdStudent
            // 
            this.grdStudent.AllowUserToAddRows = false;
            this.grdStudent.AllowUserToDeleteRows = false;
            this.grdStudent.AllowUserToResizeColumns = false;
            this.grdStudent.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdStudent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.grdStudent.BackgroundColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.grdStudent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdStudent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.grdStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdStudent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRemove,
            this.colClass,
            this.colRoll,
            this.colStudent,
            this.colFather,
            this.colClassId,
            this.colStdId});
            this.grdStudent.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.grdStudent.Location = new System.Drawing.Point(433, 47);
            this.grdStudent.Name = "grdStudent";
            this.grdStudent.ReadOnly = true;
            this.grdStudent.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdStudent.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.grdStudent.RowHeadersVisible = false;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdStudent.RowsDefaultCellStyle = dataGridViewCellStyle11;
            this.grdStudent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdStudent.Size = new System.Drawing.Size(400, 233);
            this.grdStudent.TabIndex = 254;
            this.grdStudent.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdStudent_RowEnter);
            this.grdStudent.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grdStudent_CellPainting);
            this.grdStudent.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grdStudent_DataError);
            this.grdStudent.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdStudent_CellContentClick);
            // 
            // colRemove
            // 
            dataGridViewCellStyle9.NullValue = "Remove";
            this.colRemove.DefaultCellStyle = dataGridViewCellStyle9;
            this.colRemove.HeaderText = "Remove";
            this.colRemove.Name = "colRemove";
            this.colRemove.ReadOnly = true;
            this.colRemove.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colRemove.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colRemove.Width = 60;
            // 
            // colClass
            // 
            this.colClass.HeaderText = "Class";
            this.colClass.Name = "colClass";
            this.colClass.ReadOnly = true;
            this.colClass.Width = 50;
            // 
            // colRoll
            // 
            this.colRoll.HeaderText = "Roll No.";
            this.colRoll.Name = "colRoll";
            this.colRoll.ReadOnly = true;
            this.colRoll.Width = 70;
            // 
            // colStudent
            // 
            this.colStudent.HeaderText = "Student";
            this.colStudent.Name = "colStudent";
            this.colStudent.ReadOnly = true;
            // 
            // colFather
            // 
            this.colFather.HeaderText = "Father";
            this.colFather.Name = "colFather";
            this.colFather.ReadOnly = true;
            // 
            // colClassId
            // 
            this.colClassId.HeaderText = "ClassId";
            this.colClassId.Name = "colClassId";
            this.colClassId.ReadOnly = true;
            this.colClassId.Visible = false;
            this.colClassId.Width = 10;
            // 
            // colStdId
            // 
            this.colStdId.HeaderText = "StdId";
            this.colStdId.Name = "colStdId";
            this.colStdId.ReadOnly = true;
            this.colStdId.Visible = false;
            // 
            // txtRollNo
            // 
            this.txtRollNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRollNo.Location = new System.Drawing.Point(185, 99);
            this.txtRollNo.MaxLength = 20;
            this.txtRollNo.Name = "txtRollNo";
            this.txtRollNo.Size = new System.Drawing.Size(190, 20);
            this.txtRollNo.TabIndex = 252;
            this.txtRollNo.TextChanged += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtGRNo
            // 
            this.txtGRNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGRNo.Location = new System.Drawing.Point(185, 121);
            this.txtGRNo.MaxLength = 20;
            this.txtGRNo.Name = "txtGRNo";
            this.txtGRNo.Size = new System.Drawing.Size(190, 20);
            this.txtGRNo.TabIndex = 238;
            this.txtGRNo.TextChanged += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackgroundImage = global::EdoftExpress.Properties.Resources.btn3;
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(300, 145);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 243;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblGRNO
            // 
            this.lblGRNO.AutoSize = true;
            this.lblGRNO.BackColor = System.Drawing.Color.Transparent;
            this.lblGRNO.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGRNO.Location = new System.Drawing.Point(57, 121);
            this.lblGRNO.Name = "lblGRNO";
            this.lblGRNO.Size = new System.Drawing.Size(38, 14);
            this.lblGRNO.TabIndex = 251;
            this.lblGRNO.Text = "GR.No";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(57, 99);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 14);
            this.label6.TabIndex = 253;
            this.label6.Text = "Roll No";
            // 
            // pic
            // 
            this.pic.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic.Location = new System.Drawing.Point(185, 20);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(645, 1);
            this.pic.TabIndex = 234;
            this.pic.TabStop = false;
            // 
            // lblStudent
            // 
            this.lblStudent.AutoSize = true;
            this.lblStudent.BackColor = System.Drawing.Color.Transparent;
            this.lblStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStudent.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblStudent.Location = new System.Drawing.Point(19, 11);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(167, 16);
            this.lblStudent.TabIndex = 233;
            this.lblStudent.Text = "Student  Fees Discount";
            // 
            // frmStudentFeesDiscount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(916, 646);
            this.Controls.Add(this.splt);
            this.Name = "frmStudentFeesDiscount";
            this.Load += new System.EventHandler(this.frmStudentFeesDiscount_Load);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.splt, 0);
            this.splt.Panel1.ResumeLayout(false);
            this.splt.Panel1.PerformLayout();
            this.splt.Panel2.ResumeLayout(false);
            this.splt.Panel2.PerformLayout();
            this.splt.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdFeesDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdStudent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splt;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.Label lblDiscountDetail;
        private System.Windows.Forms.PictureBox pictureBox1;
        protected System.Windows.Forms.DataGridView grdFeesDiscount;
        private System.Windows.Forms.Label lblPayableFees;
        private System.Windows.Forms.TextBox txtPayableFees;
        private System.Windows.Forms.Button btnAddDiscount;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Button btnAddFeesType;
        private System.Windows.Forms.ComboBox cmbFeesType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtActualFees;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbInstitute;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label label39;
        public System.Windows.Forms.DataGridView grdStudent;
        private System.Windows.Forms.TextBox txtRollNo;
        private System.Windows.Forms.TextBox txtGRNo;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblGRNO;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pic;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.DataGridViewLinkColumn colRemove;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoll;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFather;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClassId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStdId;
        private System.Windows.Forms.DataGridViewLinkColumn Column5;
        private System.Windows.Forms.DataGridViewLinkColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFeesTypeId;



    }
}
