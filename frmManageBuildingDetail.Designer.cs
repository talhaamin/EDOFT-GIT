namespace EdoftExpress
{
    partial class frmManageBuildingDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageBuildingDetail));
            this.tbcBuilding = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblBuilding = new System.Windows.Forms.Label();
            this.txtBuildingName = new System.Windows.Forms.TextBox();
            this.lblActiveExitPoint = new System.Windows.Forms.Label();
            this.txtActiveExit = new System.Windows.Forms.TextBox();
            this.txtAreaYard = new System.Windows.Forms.TextBox();
            this.lblareaYard = new System.Windows.Forms.Label();
            this.lblAreaFeet = new System.Windows.Forms.Label();
            this.txtAreaFeet = new System.Windows.Forms.TextBox();
            this.lblExitPoint = new System.Windows.Forms.Label();
            this.txtExitPoint = new System.Windows.Forms.TextBox();
            this.txtLibraries = new System.Windows.Forms.TextBox();
            this.lblLibraries = new System.Windows.Forms.Label();
            this.lblServantRoom = new System.Windows.Forms.Label();
            this.txtServantRoom = new System.Windows.Forms.TextBox();
            this.txtLabs = new System.Windows.Forms.TextBox();
            this.lblLabs = new System.Windows.Forms.Label();
            this.lblClassRooms = new System.Windows.Forms.Label();
            this.txtClassRoom = new System.Windows.Forms.TextBox();
            this.txtStaffRooms = new System.Windows.Forms.TextBox();
            this.lblStaffRooms = new System.Windows.Forms.Label();
            this.btnAddBranch = new System.Windows.Forms.Button();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblRooms = new System.Windows.Forms.Label();
            this.txtTotalRooms = new System.Windows.Forms.TextBox();
            this.txtFloors = new System.Windows.Forms.TextBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHBuilding = new System.Windows.Forms.Label();
            this.tlbBuilding = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tlpBuilding = new System.Windows.Forms.ToolTip(this.components);
            this.tbcBuilding.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tlbBuilding.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcBuilding
            // 
            this.tbcBuilding.Controls.Add(this.tbpGeneral);
            this.tbcBuilding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcBuilding.Location = new System.Drawing.Point(0, 94);
            this.tbcBuilding.Name = "tbcBuilding";
            this.tbcBuilding.SelectedIndex = 0;
            this.tbcBuilding.Size = new System.Drawing.Size(899, 460);
            this.tbcBuilding.TabIndex = 7;
            this.tbcBuilding.TabStop = false;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpGeneral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpGeneral.Controls.Add(this.txtId);
            this.tbpGeneral.Controls.Add(this.lblDescription);
            this.tbpGeneral.Controls.Add(this.txtDescription);
            this.tbpGeneral.Controls.Add(this.lblBuilding);
            this.tbpGeneral.Controls.Add(this.txtBuildingName);
            this.tbpGeneral.Controls.Add(this.lblActiveExitPoint);
            this.tbpGeneral.Controls.Add(this.txtActiveExit);
            this.tbpGeneral.Controls.Add(this.txtAreaYard);
            this.tbpGeneral.Controls.Add(this.lblareaYard);
            this.tbpGeneral.Controls.Add(this.lblAreaFeet);
            this.tbpGeneral.Controls.Add(this.txtAreaFeet);
            this.tbpGeneral.Controls.Add(this.lblExitPoint);
            this.tbpGeneral.Controls.Add(this.txtExitPoint);
            this.tbpGeneral.Controls.Add(this.txtLibraries);
            this.tbpGeneral.Controls.Add(this.lblLibraries);
            this.tbpGeneral.Controls.Add(this.lblServantRoom);
            this.tbpGeneral.Controls.Add(this.txtServantRoom);
            this.tbpGeneral.Controls.Add(this.txtLabs);
            this.tbpGeneral.Controls.Add(this.lblLabs);
            this.tbpGeneral.Controls.Add(this.lblClassRooms);
            this.tbpGeneral.Controls.Add(this.txtClassRoom);
            this.tbpGeneral.Controls.Add(this.txtStaffRooms);
            this.tbpGeneral.Controls.Add(this.lblStaffRooms);
            this.tbpGeneral.Controls.Add(this.btnAddBranch);
            this.tbpGeneral.Controls.Add(this.btnAddInstitute);
            this.tbpGeneral.Controls.Add(this.cmbInstitute);
            this.tbpGeneral.Controls.Add(this.lblInstitute);
            this.tbpGeneral.Controls.Add(this.cmbBranch);
            this.tbpGeneral.Controls.Add(this.lblRooms);
            this.tbpGeneral.Controls.Add(this.txtTotalRooms);
            this.tbpGeneral.Controls.Add(this.txtFloors);
            this.tbpGeneral.Controls.Add(this.lblFloor);
            this.tbpGeneral.Controls.Add(this.lblBranch);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHBuilding);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGeneral.Size = new System.Drawing.Size(891, 434);
            this.tbpGeneral.TabIndex = 0;
            this.tbpGeneral.Text = "General";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(719, 6);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 36;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Location = new System.Drawing.Point(16, 363);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(60, 13);
            this.lblDescription.TabIndex = 35;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(156, 356);
            this.txtDescription.MaxLength = 995;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(241, 84);
            this.txtDescription.TabIndex = 16;
            this.txtDescription.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            // 
            // lblBuilding
            // 
            this.lblBuilding.AutoSize = true;
            this.lblBuilding.BackColor = System.Drawing.Color.Transparent;
            this.lblBuilding.Location = new System.Drawing.Point(16, 96);
            this.lblBuilding.Name = "lblBuilding";
            this.lblBuilding.Size = new System.Drawing.Size(82, 13);
            this.lblBuilding.TabIndex = 33;
            this.lblBuilding.Text = "Building Name *";
            // 
            // txtBuildingName
            // 
            this.txtBuildingName.Location = new System.Drawing.Point(156, 92);
            this.txtBuildingName.MaxLength = 48;
            this.txtBuildingName.Name = "txtBuildingName";
            this.txtBuildingName.Size = new System.Drawing.Size(241, 20);
            this.txtBuildingName.TabIndex = 4;
            this.txtBuildingName.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtBuildingName.Validating += new System.ComponentModel.CancelEventHandler(this.textString_Validating);
            // 
            // lblActiveExitPoint
            // 
            this.lblActiveExitPoint.AutoSize = true;
            this.lblActiveExitPoint.BackColor = System.Drawing.Color.Transparent;
            this.lblActiveExitPoint.Location = new System.Drawing.Point(16, 294);
            this.lblActiveExitPoint.Name = "lblActiveExitPoint";
            this.lblActiveExitPoint.Size = new System.Drawing.Size(138, 13);
            this.lblActiveExitPoint.TabIndex = 31;
            this.lblActiveExitPoint.Text = "Total No. of Active Exit Po..";
            // 
            // txtActiveExit
            // 
            this.txtActiveExit.Location = new System.Drawing.Point(156, 290);
            this.txtActiveExit.MaxLength = 3;
            this.txtActiveExit.Name = "txtActiveExit";
            this.txtActiveExit.Size = new System.Drawing.Size(241, 20);
            this.txtActiveExit.TabIndex = 13;
            this.txtActiveExit.Tag = "Integer";
            this.txtActiveExit.Text = "0";
            this.txtActiveExit.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtActiveExit.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // txtAreaYard
            // 
            this.txtAreaYard.Location = new System.Drawing.Point(156, 334);
            this.txtAreaYard.MaxLength = 10;
            this.txtAreaYard.Name = "txtAreaYard";
            this.txtAreaYard.Size = new System.Drawing.Size(241, 20);
            this.txtAreaYard.TabIndex = 15;
            this.txtAreaYard.Tag = "Decimal";
            this.txtAreaYard.Text = "0.00";
            this.txtAreaYard.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtAreaYard.Validating += new System.ComponentModel.CancelEventHandler(this.txtDecimal_Validating);
            // 
            // lblareaYard
            // 
            this.lblareaYard.AutoSize = true;
            this.lblareaYard.BackColor = System.Drawing.Color.Transparent;
            this.lblareaYard.Location = new System.Drawing.Point(16, 338);
            this.lblareaYard.Name = "lblareaYard";
            this.lblareaYard.Size = new System.Drawing.Size(114, 13);
            this.lblareaYard.TabIndex = 28;
            this.lblareaYard.Text = "Total Area in Sq. Yard ";
            // 
            // lblAreaFeet
            // 
            this.lblAreaFeet.AutoSize = true;
            this.lblAreaFeet.BackColor = System.Drawing.Color.Transparent;
            this.lblAreaFeet.Location = new System.Drawing.Point(16, 316);
            this.lblAreaFeet.Name = "lblAreaFeet";
            this.lblAreaFeet.Size = new System.Drawing.Size(110, 13);
            this.lblAreaFeet.TabIndex = 25;
            this.lblAreaFeet.Text = "Total Area in Sq. Feet";
            // 
            // txtAreaFeet
            // 
            this.txtAreaFeet.Location = new System.Drawing.Point(156, 312);
            this.txtAreaFeet.MaxLength = 10;
            this.txtAreaFeet.Name = "txtAreaFeet";
            this.txtAreaFeet.Size = new System.Drawing.Size(241, 20);
            this.txtAreaFeet.TabIndex = 14;
            this.txtAreaFeet.Tag = "Decimal";
            this.txtAreaFeet.Text = "0.00";
            this.txtAreaFeet.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtAreaFeet.Validating += new System.ComponentModel.CancelEventHandler(this.txtDecimal_Validating);
            // 
            // lblExitPoint
            // 
            this.lblExitPoint.AutoSize = true;
            this.lblExitPoint.BackColor = System.Drawing.Color.Transparent;
            this.lblExitPoint.Location = new System.Drawing.Point(16, 272);
            this.lblExitPoint.Name = "lblExitPoint";
            this.lblExitPoint.Size = new System.Drawing.Size(115, 13);
            this.lblExitPoint.TabIndex = 23;
            this.lblExitPoint.Text = "Total No. of Exit Points";
            // 
            // txtExitPoint
            // 
            this.txtExitPoint.Location = new System.Drawing.Point(156, 268);
            this.txtExitPoint.MaxLength = 3;
            this.txtExitPoint.Name = "txtExitPoint";
            this.txtExitPoint.Size = new System.Drawing.Size(241, 20);
            this.txtExitPoint.TabIndex = 12;
            this.txtExitPoint.Tag = "Integer";
            this.txtExitPoint.Text = "0";
            this.txtExitPoint.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtExitPoint.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // txtLibraries
            // 
            this.txtLibraries.Location = new System.Drawing.Point(156, 246);
            this.txtLibraries.MaxLength = 3;
            this.txtLibraries.Name = "txtLibraries";
            this.txtLibraries.Size = new System.Drawing.Size(241, 20);
            this.txtLibraries.TabIndex = 11;
            this.txtLibraries.Tag = "Integer";
            this.txtLibraries.Text = "0";
            this.txtLibraries.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtLibraries.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // lblLibraries
            // 
            this.lblLibraries.AutoSize = true;
            this.lblLibraries.BackColor = System.Drawing.Color.Transparent;
            this.lblLibraries.Location = new System.Drawing.Point(16, 250);
            this.lblLibraries.Name = "lblLibraries";
            this.lblLibraries.Size = new System.Drawing.Size(105, 13);
            this.lblLibraries.TabIndex = 22;
            this.lblLibraries.Text = "Total No. of Libraries";
            // 
            // lblServantRoom
            // 
            this.lblServantRoom.AutoSize = true;
            this.lblServantRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblServantRoom.Location = new System.Drawing.Point(16, 228);
            this.lblServantRoom.Name = "lblServantRoom";
            this.lblServantRoom.Size = new System.Drawing.Size(139, 13);
            this.lblServantRoom.TabIndex = 19;
            this.lblServantRoom.Text = "Total No. of Servant Rooms";
            // 
            // txtServantRoom
            // 
            this.txtServantRoom.Location = new System.Drawing.Point(156, 224);
            this.txtServantRoom.MaxLength = 3;
            this.txtServantRoom.Name = "txtServantRoom";
            this.txtServantRoom.Size = new System.Drawing.Size(241, 20);
            this.txtServantRoom.TabIndex = 10;
            this.txtServantRoom.Tag = "Integer";
            this.txtServantRoom.Text = "0";
            this.txtServantRoom.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtServantRoom.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // txtLabs
            // 
            this.txtLabs.Location = new System.Drawing.Point(156, 202);
            this.txtLabs.MaxLength = 3;
            this.txtLabs.Name = "txtLabs";
            this.txtLabs.Size = new System.Drawing.Size(241, 20);
            this.txtLabs.TabIndex = 9;
            this.txtLabs.Tag = "Integer";
            this.txtLabs.Text = "0";
            this.txtLabs.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtLabs.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // lblLabs
            // 
            this.lblLabs.AutoSize = true;
            this.lblLabs.BackColor = System.Drawing.Color.Transparent;
            this.lblLabs.Location = new System.Drawing.Point(16, 206);
            this.lblLabs.Name = "lblLabs";
            this.lblLabs.Size = new System.Drawing.Size(89, 13);
            this.lblLabs.TabIndex = 18;
            this.lblLabs.Text = "Total No. of Labs";
            // 
            // lblClassRooms
            // 
            this.lblClassRooms.AutoSize = true;
            this.lblClassRooms.BackColor = System.Drawing.Color.Transparent;
            this.lblClassRooms.Location = new System.Drawing.Point(16, 184);
            this.lblClassRooms.Name = "lblClassRooms";
            this.lblClassRooms.Size = new System.Drawing.Size(127, 13);
            this.lblClassRooms.TabIndex = 15;
            this.lblClassRooms.Text = "Total No. of Class Rooms";
            // 
            // txtClassRoom
            // 
            this.txtClassRoom.Location = new System.Drawing.Point(156, 180);
            this.txtClassRoom.MaxLength = 3;
            this.txtClassRoom.Name = "txtClassRoom";
            this.txtClassRoom.Size = new System.Drawing.Size(241, 20);
            this.txtClassRoom.TabIndex = 8;
            this.txtClassRoom.Tag = "Integer";
            this.txtClassRoom.Text = "0";
            this.txtClassRoom.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtClassRoom.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // txtStaffRooms
            // 
            this.txtStaffRooms.Location = new System.Drawing.Point(156, 158);
            this.txtStaffRooms.MaxLength = 3;
            this.txtStaffRooms.Name = "txtStaffRooms";
            this.txtStaffRooms.Size = new System.Drawing.Size(241, 20);
            this.txtStaffRooms.TabIndex = 7;
            this.txtStaffRooms.Tag = "Integer";
            this.txtStaffRooms.Text = "0";
            this.txtStaffRooms.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtStaffRooms.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // lblStaffRooms
            // 
            this.lblStaffRooms.AutoSize = true;
            this.lblStaffRooms.BackColor = System.Drawing.Color.Transparent;
            this.lblStaffRooms.Location = new System.Drawing.Point(16, 162);
            this.lblStaffRooms.Name = "lblStaffRooms";
            this.lblStaffRooms.Size = new System.Drawing.Size(124, 13);
            this.lblStaffRooms.TabIndex = 14;
            this.lblStaffRooms.Text = "Total No. of Staff Rooms";
            // 
            // btnAddBranch
            // 
            this.btnAddBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddBranch.BackgroundImage")));
            this.btnAddBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddBranch.Location = new System.Drawing.Point(372, 69);
            this.btnAddBranch.Name = "btnAddBranch";
            this.btnAddBranch.Size = new System.Drawing.Size(25, 21);
            this.btnAddBranch.TabIndex = 3;
            this.tlpBuilding.SetToolTip(this.btnAddBranch, "Add Branch.");
            this.btnAddBranch.UseVisualStyleBackColor = true;
            this.btnAddBranch.Click += new System.EventHandler(this.btnAddBranch_Click);
            // 
            // btnAddInstitute
            // 
            this.btnAddInstitute.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAddInstitute.BackgroundImage")));
            this.btnAddInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAddInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnAddInstitute.Location = new System.Drawing.Point(372, 46);
            this.btnAddInstitute.Name = "btnAddInstitute";
            this.btnAddInstitute.Size = new System.Drawing.Size(25, 21);
            this.btnAddInstitute.TabIndex = 1;
            this.tlpBuilding.SetToolTip(this.btnAddInstitute, "Add Institute.");
            this.btnAddInstitute.UseVisualStyleBackColor = true;
            this.btnAddInstitute.Click += new System.EventHandler(this.btnAddInstitute_Click);
            // 
            // cmbInstitute
            // 
            this.cmbInstitute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitute.FormattingEnabled = true;
            this.cmbInstitute.Location = new System.Drawing.Point(156, 46);
            this.cmbInstitute.Name = "cmbInstitute";
            this.cmbInstitute.Size = new System.Drawing.Size(214, 21);
            this.cmbInstitute.TabIndex = 0;
            this.cmbInstitute.SelectionChangeCommitted += new System.EventHandler(this.cmbInstitute_SelectionChangeCommitted);
            // 
            // lblInstitute
            // 
            this.lblInstitute.AutoSize = true;
            this.lblInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblInstitute.Location = new System.Drawing.Point(16, 50);
            this.lblInstitute.Name = "lblInstitute";
            this.lblInstitute.Size = new System.Drawing.Size(51, 13);
            this.lblInstitute.TabIndex = 11;
            this.lblInstitute.Text = "Institute *";
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(156, 69);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(214, 21);
            this.cmbBranch.TabIndex = 2;
            this.cmbBranch.SelectionChangeCommitted += new System.EventHandler(this.cmbBranch_SelectionChangeCommitted);
            // 
            // lblRooms
            // 
            this.lblRooms.AutoSize = true;
            this.lblRooms.BackColor = System.Drawing.Color.Transparent;
            this.lblRooms.Location = new System.Drawing.Point(16, 140);
            this.lblRooms.Name = "lblRooms";
            this.lblRooms.Size = new System.Drawing.Size(99, 13);
            this.lblRooms.TabIndex = 9;
            this.lblRooms.Text = "Total No. of Rooms";
            // 
            // txtTotalRooms
            // 
            this.txtTotalRooms.Location = new System.Drawing.Point(156, 136);
            this.txtTotalRooms.MaxLength = 3;
            this.txtTotalRooms.Name = "txtTotalRooms";
            this.txtTotalRooms.Size = new System.Drawing.Size(241, 20);
            this.txtTotalRooms.TabIndex = 6;
            this.txtTotalRooms.Tag = "Integer";
            this.txtTotalRooms.Text = "0";
            this.txtTotalRooms.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtTotalRooms.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // txtFloors
            // 
            this.txtFloors.Location = new System.Drawing.Point(156, 114);
            this.txtFloors.MaxLength = 3;
            this.txtFloors.Name = "txtFloors";
            this.txtFloors.Size = new System.Drawing.Size(241, 20);
            this.txtFloors.TabIndex = 5;
            this.txtFloors.Tag = "Integer";
            this.txtFloors.Text = "0";
            this.txtFloors.TextChanged += new System.EventHandler(this.txtChanged_TextChanged);
            this.txtFloors.Validating += new System.ComponentModel.CancelEventHandler(this.textInteger_Validating);
            // 
            // lblFloor
            // 
            this.lblFloor.AutoSize = true;
            this.lblFloor.BackColor = System.Drawing.Color.Transparent;
            this.lblFloor.Location = new System.Drawing.Point(16, 118);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(94, 13);
            this.lblFloor.TabIndex = 6;
            this.lblFloor.Text = "Total No. of Floors";
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            this.lblBranch.Location = new System.Drawing.Point(16, 73);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(48, 13);
            this.lblBranch.TabIndex = 2;
            this.lblBranch.Text = "Branch *";
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(150, 28);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(669, 1);
            this.picLine.TabIndex = 1;
            this.picLine.TabStop = false;
            // 
            // lblHBuilding
            // 
            this.lblHBuilding.AutoSize = true;
            this.lblHBuilding.BackColor = System.Drawing.Color.Transparent;
            this.lblHBuilding.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHBuilding.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHBuilding.Location = new System.Drawing.Point(0, 18);
            this.lblHBuilding.Name = "lblHBuilding";
            this.lblHBuilding.Size = new System.Drawing.Size(154, 16);
            this.lblHBuilding.TabIndex = 0;
            this.lblHBuilding.Text = "Building\'s Particulars";
            // 
            // tlbBuilding
            // 
            this.tlbBuilding.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbBuilding.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbBuilding.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbBuilding.Location = new System.Drawing.Point(0, 94);
            this.tlbBuilding.Name = "tlbBuilding";
            this.tlbBuilding.Size = new System.Drawing.Size(899, 25);
            this.tlbBuilding.TabIndex = 16;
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
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // frmManageBuildingDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbBuilding);
            this.Controls.Add(this.tbcBuilding);
            this.Name = "frmManageBuildingDetail";
            this.Text = "Building Manage";
            this.Load += new System.EventHandler(this.frmManageBuildingDetail_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageBuildingDetail_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageBuildingDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcBuilding, 0);
            this.Controls.SetChildIndex(this.tlbBuilding, 0);
            this.tbcBuilding.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tlbBuilding.ResumeLayout(false);
            this.tlbBuilding.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcBuilding;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRooms;
        private System.Windows.Forms.TextBox txtTotalRooms;
        private System.Windows.Forms.TextBox txtFloors;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHBuilding;
        private System.Windows.Forms.Label lblExitPoint;
        private System.Windows.Forms.TextBox txtExitPoint;
        private System.Windows.Forms.TextBox txtLibraries;
        private System.Windows.Forms.Label lblLibraries;
        private System.Windows.Forms.Label lblServantRoom;
        private System.Windows.Forms.TextBox txtServantRoom;
        private System.Windows.Forms.TextBox txtLabs;
        private System.Windows.Forms.Label lblLabs;
        private System.Windows.Forms.Label lblClassRooms;
        private System.Windows.Forms.TextBox txtClassRoom;
        private System.Windows.Forms.TextBox txtStaffRooms;
        private System.Windows.Forms.Label lblStaffRooms;
        private System.Windows.Forms.TextBox txtAreaYard;
        private System.Windows.Forms.Label lblareaYard;
        private System.Windows.Forms.Label lblAreaFeet;
        private System.Windows.Forms.TextBox txtAreaFeet;
        private System.Windows.Forms.Label lblActiveExitPoint;
        private System.Windows.Forms.TextBox txtActiveExit;
        private System.Windows.Forms.Label lblBuilding;
        private System.Windows.Forms.TextBox txtBuildingName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.ToolStrip tlbBuilding;
        public System.Windows.Forms.ToolStripButton btnSave;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.ToolTip tlpBuilding;
        public System.Windows.Forms.Button btnAddBranch;
        public System.Windows.Forms.Button btnAddInstitute;
        public System.Windows.Forms.ComboBox cmbInstitute;
        public System.Windows.Forms.ComboBox cmbBranch;
        public System.Windows.Forms.ToolStripButton btnSaveandNew;

    }
}
