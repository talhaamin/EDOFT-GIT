namespace EdoftExpress
{
    partial class frmManageFloorDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageFloorDetail));
            this.tbcFloor = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.txtFloor = new System.Windows.Forms.TextBox();
            this.btnBuilding = new System.Windows.Forms.Button();
            this.cmbBuilding = new System.Windows.Forms.ComboBox();
            this.lblBuilding = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtLibraries = new System.Windows.Forms.TextBox();
            this.lblLibraries = new System.Windows.Forms.Label();
            this.lblServentRoom = new System.Windows.Forms.Label();
            this.txtServantRoom = new System.Windows.Forms.TextBox();
            this.txtLabs = new System.Windows.Forms.TextBox();
            this.lblLabs = new System.Windows.Forms.Label();
            this.lblClassRoom = new System.Windows.Forms.Label();
            this.txtClassRoom = new System.Windows.Forms.TextBox();
            this.txtStaffRooms = new System.Windows.Forms.TextBox();
            this.lblStaffRooms = new System.Windows.Forms.Label();
            this.btnBranch = new System.Windows.Forms.Button();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblRooms = new System.Windows.Forms.Label();
            this.txtTotalRooms = new System.Windows.Forms.TextBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHFloor = new System.Windows.Forms.Label();
            this.tlbFloor = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tlpFloor = new System.Windows.Forms.ToolTip(this.components);
            this.tbcFloor.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tlbFloor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcFloor
            // 
            this.tbcFloor.Controls.Add(this.tbpGeneral);
            this.tbcFloor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcFloor.Location = new System.Drawing.Point(0, 94);
            this.tbcFloor.Name = "tbcFloor";
            this.tbcFloor.SelectedIndex = 0;
            this.tbcFloor.Size = new System.Drawing.Size(899, 460);
            this.tbcFloor.TabIndex = 8;
            this.tbcFloor.TabStop = false;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpGeneral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpGeneral.Controls.Add(this.txtId);
            this.tbpGeneral.Controls.Add(this.lblFloor);
            this.tbpGeneral.Controls.Add(this.txtFloor);
            this.tbpGeneral.Controls.Add(this.btnBuilding);
            this.tbpGeneral.Controls.Add(this.cmbBuilding);
            this.tbpGeneral.Controls.Add(this.lblBuilding);
            this.tbpGeneral.Controls.Add(this.lblDescription);
            this.tbpGeneral.Controls.Add(this.txtDescription);
            this.tbpGeneral.Controls.Add(this.txtLibraries);
            this.tbpGeneral.Controls.Add(this.lblLibraries);
            this.tbpGeneral.Controls.Add(this.lblServentRoom);
            this.tbpGeneral.Controls.Add(this.txtServantRoom);
            this.tbpGeneral.Controls.Add(this.txtLabs);
            this.tbpGeneral.Controls.Add(this.lblLabs);
            this.tbpGeneral.Controls.Add(this.lblClassRoom);
            this.tbpGeneral.Controls.Add(this.txtClassRoom);
            this.tbpGeneral.Controls.Add(this.txtStaffRooms);
            this.tbpGeneral.Controls.Add(this.lblStaffRooms);
            this.tbpGeneral.Controls.Add(this.btnBranch);
            this.tbpGeneral.Controls.Add(this.btnAddInstitute);
            this.tbpGeneral.Controls.Add(this.cmbInstitute);
            this.tbpGeneral.Controls.Add(this.lblInstitute);
            this.tbpGeneral.Controls.Add(this.cmbBranch);
            this.tbpGeneral.Controls.Add(this.lblRooms);
            this.tbpGeneral.Controls.Add(this.txtTotalRooms);
            this.tbpGeneral.Controls.Add(this.lblBranch);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHFloor);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGeneral.Size = new System.Drawing.Size(891, 434);
            this.tbpGeneral.TabIndex = 0;
            this.tbpGeneral.Text = "General";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(719, 3);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 41;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // lblFloor
            // 
            this.lblFloor.AutoSize = true;
            this.lblFloor.BackColor = System.Drawing.Color.Transparent;
            this.lblFloor.Location = new System.Drawing.Point(16, 119);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(37, 13);
            this.lblFloor.TabIndex = 40;
            this.lblFloor.Text = "Floor *";
            // 
            // txtFloor
            // 
            this.txtFloor.Location = new System.Drawing.Point(156, 115);
            this.txtFloor.MaxLength = 20;
            this.txtFloor.Name = "txtFloor";
            this.txtFloor.Size = new System.Drawing.Size(241, 20);
            this.txtFloor.TabIndex = 6;
            this.txtFloor.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtFloor.Validating += new System.ComponentModel.CancelEventHandler(this.txtFloor_Validating);
            // 
            // btnBuilding
            // 
            this.btnBuilding.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBuilding.BackgroundImage")));
            this.btnBuilding.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnBuilding.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuilding.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnBuilding.Location = new System.Drawing.Point(372, 92);
            this.btnBuilding.Name = "btnBuilding";
            this.btnBuilding.Size = new System.Drawing.Size(25, 21);
            this.btnBuilding.TabIndex = 5;
            this.tlpFloor.SetToolTip(this.btnBuilding, "Add Building.");
            this.btnBuilding.UseVisualStyleBackColor = true;
            this.btnBuilding.Click += new System.EventHandler(this.btnBuilding_Click);
            // 
            // cmbBuilding
            // 
            this.cmbBuilding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBuilding.FormattingEnabled = true;
            this.cmbBuilding.Location = new System.Drawing.Point(156, 92);
            this.cmbBuilding.Name = "cmbBuilding";
            this.cmbBuilding.Size = new System.Drawing.Size(214, 21);
            this.cmbBuilding.TabIndex = 4;
            this.cmbBuilding.SelectionChangeCommitted += new System.EventHandler(this.cmbBuilding_SelectionChangeCommitted);
            // 
            // lblBuilding
            // 
            this.lblBuilding.AutoSize = true;
            this.lblBuilding.BackColor = System.Drawing.Color.Transparent;
            this.lblBuilding.Location = new System.Drawing.Point(16, 96);
            this.lblBuilding.Name = "lblBuilding";
            this.lblBuilding.Size = new System.Drawing.Size(51, 13);
            this.lblBuilding.TabIndex = 36;
            this.lblBuilding.Text = "Building *";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Location = new System.Drawing.Point(16, 270);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(60, 13);
            this.lblDescription.TabIndex = 35;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(156, 269);
            this.txtDescription.MaxLength = 995;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(241, 106);
            this.txtDescription.TabIndex = 15;
            this.txtDescription.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // txtLibraries
            // 
            this.txtLibraries.Location = new System.Drawing.Point(156, 247);
            this.txtLibraries.MaxLength = 4;
            this.txtLibraries.Name = "txtLibraries";
            this.txtLibraries.Size = new System.Drawing.Size(241, 20);
            this.txtLibraries.TabIndex = 12;
            this.txtLibraries.Tag = "Integer";
            this.txtLibraries.Text = "0";
            this.txtLibraries.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtLibraries.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
            // 
            // lblLibraries
            // 
            this.lblLibraries.AutoSize = true;
            this.lblLibraries.BackColor = System.Drawing.Color.Transparent;
            this.lblLibraries.Location = new System.Drawing.Point(16, 251);
            this.lblLibraries.Name = "lblLibraries";
            this.lblLibraries.Size = new System.Drawing.Size(105, 13);
            this.lblLibraries.TabIndex = 22;
            this.lblLibraries.Text = "Total No. of Libraries";
            // 
            // lblServentRoom
            // 
            this.lblServentRoom.AutoSize = true;
            this.lblServentRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblServentRoom.Location = new System.Drawing.Point(16, 207);
            this.lblServentRoom.Name = "lblServentRoom";
            this.lblServentRoom.Size = new System.Drawing.Size(139, 13);
            this.lblServentRoom.TabIndex = 19;
            this.lblServentRoom.Text = "Total No. of Servant Rooms";
            // 
            // txtServantRoom
            // 
            this.txtServantRoom.Location = new System.Drawing.Point(156, 203);
            this.txtServantRoom.MaxLength = 4;
            this.txtServantRoom.Name = "txtServantRoom";
            this.txtServantRoom.Size = new System.Drawing.Size(241, 20);
            this.txtServantRoom.TabIndex = 10;
            this.txtServantRoom.Tag = "Integer";
            this.txtServantRoom.Text = "0";
            this.txtServantRoom.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtServantRoom.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
            // 
            // txtLabs
            // 
            this.txtLabs.Location = new System.Drawing.Point(156, 225);
            this.txtLabs.MaxLength = 4;
            this.txtLabs.Name = "txtLabs";
            this.txtLabs.Size = new System.Drawing.Size(241, 20);
            this.txtLabs.TabIndex = 11;
            this.txtLabs.Tag = "Integer";
            this.txtLabs.Text = "0";
            this.txtLabs.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtLabs.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
            // 
            // lblLabs
            // 
            this.lblLabs.AutoSize = true;
            this.lblLabs.BackColor = System.Drawing.Color.Transparent;
            this.lblLabs.Location = new System.Drawing.Point(16, 229);
            this.lblLabs.Name = "lblLabs";
            this.lblLabs.Size = new System.Drawing.Size(89, 13);
            this.lblLabs.TabIndex = 18;
            this.lblLabs.Text = "Total No. of Labs";
            // 
            // lblClassRoom
            // 
            this.lblClassRoom.AutoSize = true;
            this.lblClassRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblClassRoom.Location = new System.Drawing.Point(16, 163);
            this.lblClassRoom.Name = "lblClassRoom";
            this.lblClassRoom.Size = new System.Drawing.Size(127, 13);
            this.lblClassRoom.TabIndex = 15;
            this.lblClassRoom.Text = "Total No. of Class Rooms";
            // 
            // txtClassRoom
            // 
            this.txtClassRoom.Location = new System.Drawing.Point(156, 159);
            this.txtClassRoom.MaxLength = 4;
            this.txtClassRoom.Name = "txtClassRoom";
            this.txtClassRoom.Size = new System.Drawing.Size(241, 20);
            this.txtClassRoom.TabIndex = 8;
            this.txtClassRoom.Tag = "Integer";
            this.txtClassRoom.Text = "0";
            this.txtClassRoom.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtClassRoom.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
            // 
            // txtStaffRooms
            // 
            this.txtStaffRooms.Location = new System.Drawing.Point(156, 181);
            this.txtStaffRooms.MaxLength = 4;
            this.txtStaffRooms.Name = "txtStaffRooms";
            this.txtStaffRooms.Size = new System.Drawing.Size(241, 20);
            this.txtStaffRooms.TabIndex = 9;
            this.txtStaffRooms.Tag = "Integer";
            this.txtStaffRooms.Text = "0";
            this.txtStaffRooms.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtStaffRooms.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
            // 
            // lblStaffRooms
            // 
            this.lblStaffRooms.AutoSize = true;
            this.lblStaffRooms.BackColor = System.Drawing.Color.Transparent;
            this.lblStaffRooms.Location = new System.Drawing.Point(16, 185);
            this.lblStaffRooms.Name = "lblStaffRooms";
            this.lblStaffRooms.Size = new System.Drawing.Size(124, 13);
            this.lblStaffRooms.TabIndex = 14;
            this.lblStaffRooms.Text = "Total No. of Staff Rooms";
            // 
            // btnBranch
            // 
            this.btnBranch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBranch.BackgroundImage")));
            this.btnBranch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBranch.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnBranch.Location = new System.Drawing.Point(372, 69);
            this.btnBranch.Name = "btnBranch";
            this.btnBranch.Size = new System.Drawing.Size(25, 21);
            this.btnBranch.TabIndex = 3;
            this.tlpFloor.SetToolTip(this.btnBranch, "Add Branch.");
            this.btnBranch.UseVisualStyleBackColor = true;
            this.btnBranch.Click += new System.EventHandler(this.btnBranch_Click);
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
            this.tlpFloor.SetToolTip(this.btnAddInstitute, "Add Institute.");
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
            this.lblRooms.Location = new System.Drawing.Point(16, 141);
            this.lblRooms.Name = "lblRooms";
            this.lblRooms.Size = new System.Drawing.Size(99, 13);
            this.lblRooms.TabIndex = 9;
            this.lblRooms.Text = "Total No. of Rooms";
            // 
            // txtTotalRooms
            // 
            this.txtTotalRooms.Location = new System.Drawing.Point(156, 137);
            this.txtTotalRooms.MaxLength = 4;
            this.txtTotalRooms.Name = "txtTotalRooms";
            this.txtTotalRooms.Size = new System.Drawing.Size(241, 20);
            this.txtTotalRooms.TabIndex = 7;
            this.txtTotalRooms.Tag = "Integer";
            this.txtTotalRooms.Text = "0";
            this.txtTotalRooms.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtTotalRooms.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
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
            this.picLine.Location = new System.Drawing.Point(130, 27);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(689, 1);
            this.picLine.TabIndex = 1;
            this.picLine.TabStop = false;
            // 
            // lblHFloor
            // 
            this.lblHFloor.AutoSize = true;
            this.lblHFloor.BackColor = System.Drawing.Color.Transparent;
            this.lblHFloor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHFloor.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHFloor.Location = new System.Drawing.Point(0, 18);
            this.lblHFloor.Name = "lblHFloor";
            this.lblHFloor.Size = new System.Drawing.Size(134, 16);
            this.lblHFloor.TabIndex = 0;
            this.lblHFloor.Text = "Floor\'s Particulars";
            // 
            // tlbFloor
            // 
            this.tlbFloor.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbFloor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbFloor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbFloor.Location = new System.Drawing.Point(0, 94);
            this.tlbFloor.Name = "tlbFloor";
            this.tlbFloor.Size = new System.Drawing.Size(899, 25);
            this.tlbFloor.TabIndex = 18;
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
            // frmManageFloorDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbFloor);
            this.Controls.Add(this.tbcFloor);
            this.Name = "frmManageFloorDetail";
            this.Text = "Floor Manage";
            this.Load += new System.EventHandler(this.frmManageFloorDetail_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageFloorDetail_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageFloorDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcFloor, 0);
            this.Controls.SetChildIndex(this.tlbFloor, 0);
            this.tbcFloor.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tlbFloor.ResumeLayout(false);
            this.tlbFloor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcFloor;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.Label lblBuilding;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtLibraries;
        private System.Windows.Forms.Label lblLibraries;
        private System.Windows.Forms.Label lblServentRoom;
        private System.Windows.Forms.TextBox txtServantRoom;
        private System.Windows.Forms.TextBox txtLabs;
        private System.Windows.Forms.Label lblLabs;
        private System.Windows.Forms.Label lblClassRoom;
        private System.Windows.Forms.TextBox txtClassRoom;
        private System.Windows.Forms.TextBox txtStaffRooms;
        private System.Windows.Forms.Label lblStaffRooms;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.Label lblRooms;
        private System.Windows.Forms.TextBox txtTotalRooms;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHFloor;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.TextBox txtFloor;
        public System.Windows.Forms.ToolStripButton btnSave;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.ToolTip tlpFloor;
        public System.Windows.Forms.Button btnBuilding;
        public System.Windows.Forms.ComboBox cmbBuilding;
        public System.Windows.Forms.Button btnBranch;
        public System.Windows.Forms.Button btnAddInstitute;
        public System.Windows.Forms.ComboBox cmbInstitute;
        public System.Windows.Forms.ComboBox cmbBranch;
        public System.Windows.Forms.ToolStrip tlbFloor;
        public System.Windows.Forms.ToolStripButton btnSaveandNew;
    }
}
