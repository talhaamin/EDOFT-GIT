namespace EdoftExpress
{
    partial class frmManageRoomDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageRoomDetail));
            this.tbcRoom = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.btnFloor = new System.Windows.Forms.Button();
            this.cmbFloor = new System.Windows.Forms.ComboBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.btnBuilding = new System.Windows.Forms.Button();
            this.cmbBuilding = new System.Windows.Forms.ComboBox();
            this.lblBuilding = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtAreaYard = new System.Windows.Forms.TextBox();
            this.lblAreaYd = new System.Windows.Forms.Label();
            this.lblAreaFt = new System.Windows.Forms.Label();
            this.txtAreaFeet = new System.Windows.Forms.TextBox();
            this.LblSeatingCapacity = new System.Windows.Forms.Label();
            this.txtSeatingCapacity = new System.Windows.Forms.TextBox();
            this.txtPowerOutlet = new System.Windows.Forms.TextBox();
            this.lblPowerOutlet = new System.Windows.Forms.Label();
            this.btnBranch = new System.Windows.Forms.Button();
            this.btnAddInstitute = new System.Windows.Forms.Button();
            this.cmbInstitute = new System.Windows.Forms.ComboBox();
            this.lblInstitute = new System.Windows.Forms.Label();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblRooms = new System.Windows.Forms.Label();
            this.txtTotalNoOfSeats = new System.Windows.Forms.TextBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHRoom = new System.Windows.Forms.Label();
            this.tlbRoom = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tlpRoom = new System.Windows.Forms.ToolTip(this.components);
            this.tbcRoom.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tlbRoom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcRoom
            // 
            this.tbcRoom.Controls.Add(this.tbpGeneral);
            this.tbcRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcRoom.Location = new System.Drawing.Point(0, 94);
            this.tbcRoom.Name = "tbcRoom";
            this.tbcRoom.SelectedIndex = 0;
            this.tbcRoom.Size = new System.Drawing.Size(899, 460);
            this.tbcRoom.TabIndex = 9;
            this.tbcRoom.TabStop = false;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpGeneral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpGeneral.Controls.Add(this.txtId);
            this.tbpGeneral.Controls.Add(this.lblRoom);
            this.tbpGeneral.Controls.Add(this.txtRoom);
            this.tbpGeneral.Controls.Add(this.btnFloor);
            this.tbpGeneral.Controls.Add(this.cmbFloor);
            this.tbpGeneral.Controls.Add(this.lblFloor);
            this.tbpGeneral.Controls.Add(this.btnBuilding);
            this.tbpGeneral.Controls.Add(this.cmbBuilding);
            this.tbpGeneral.Controls.Add(this.lblBuilding);
            this.tbpGeneral.Controls.Add(this.lblDescription);
            this.tbpGeneral.Controls.Add(this.txtDescription);
            this.tbpGeneral.Controls.Add(this.txtAreaYard);
            this.tbpGeneral.Controls.Add(this.lblAreaYd);
            this.tbpGeneral.Controls.Add(this.lblAreaFt);
            this.tbpGeneral.Controls.Add(this.txtAreaFeet);
            this.tbpGeneral.Controls.Add(this.LblSeatingCapacity);
            this.tbpGeneral.Controls.Add(this.txtSeatingCapacity);
            this.tbpGeneral.Controls.Add(this.txtPowerOutlet);
            this.tbpGeneral.Controls.Add(this.lblPowerOutlet);
            this.tbpGeneral.Controls.Add(this.btnBranch);
            this.tbpGeneral.Controls.Add(this.btnAddInstitute);
            this.tbpGeneral.Controls.Add(this.cmbInstitute);
            this.tbpGeneral.Controls.Add(this.lblInstitute);
            this.tbpGeneral.Controls.Add(this.cmbBranch);
            this.tbpGeneral.Controls.Add(this.lblRooms);
            this.tbpGeneral.Controls.Add(this.txtTotalNoOfSeats);
            this.tbpGeneral.Controls.Add(this.lblBranch);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHRoom);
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
            this.txtId.TabIndex = 46;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblRoom.Location = new System.Drawing.Point(16, 142);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(42, 13);
            this.lblRoom.TabIndex = 45;
            this.lblRoom.Text = "Room *";
            // 
            // txtRoom
            // 
            this.txtRoom.Location = new System.Drawing.Point(156, 138);
            this.txtRoom.MaxLength = 45;
            this.txtRoom.Name = "txtRoom";
            this.txtRoom.Size = new System.Drawing.Size(241, 20);
            this.txtRoom.TabIndex = 8;
            this.txtRoom.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtRoom.Validating += new System.ComponentModel.CancelEventHandler(this.txtRoom_Validating);
            // 
            // btnFloor
            // 
            this.btnFloor.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnFloor.BackgroundImage")));
            this.btnFloor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnFloor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFloor.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnFloor.Location = new System.Drawing.Point(372, 115);
            this.btnFloor.Name = "btnFloor";
            this.btnFloor.Size = new System.Drawing.Size(25, 21);
            this.btnFloor.TabIndex = 7;
            this.tlpRoom.SetToolTip(this.btnFloor, "Add Floor.");
            this.btnFloor.UseVisualStyleBackColor = true;
            this.btnFloor.Click += new System.EventHandler(this.btnFloor_Click);
            // 
            // cmbFloor
            // 
            this.cmbFloor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFloor.FormattingEnabled = true;
            this.cmbFloor.Location = new System.Drawing.Point(156, 115);
            this.cmbFloor.Name = "cmbFloor";
            this.cmbFloor.Size = new System.Drawing.Size(214, 21);
            this.cmbFloor.TabIndex = 6;
            this.cmbFloor.SelectionChangeCommitted += new System.EventHandler(this.cmbFloor_SelectionChangeCommitted);
            // 
            // lblFloor
            // 
            this.lblFloor.AutoSize = true;
            this.lblFloor.BackColor = System.Drawing.Color.Transparent;
            this.lblFloor.Location = new System.Drawing.Point(16, 119);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(37, 13);
            this.lblFloor.TabIndex = 43;
            this.lblFloor.Text = "Floor *";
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
            this.tlpRoom.SetToolTip(this.btnBuilding, "Add Building.");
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
            this.lblDescription.Location = new System.Drawing.Point(16, 271);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(60, 13);
            this.lblDescription.TabIndex = 35;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(156, 270);
            this.txtDescription.MaxLength = 995;
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(241, 90);
            this.txtDescription.TabIndex = 14;
            this.txtDescription.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // txtAreaYard
            // 
            this.txtAreaYard.Location = new System.Drawing.Point(156, 248);
            this.txtAreaYard.MaxLength = 10;
            this.txtAreaYard.Name = "txtAreaYard";
            this.txtAreaYard.Size = new System.Drawing.Size(241, 20);
            this.txtAreaYard.TabIndex = 13;
            this.txtAreaYard.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtAreaYard.Validating += new System.ComponentModel.CancelEventHandler(this.txtDecimal_Validating);
            // 
            // lblAreaYd
            // 
            this.lblAreaYd.AutoSize = true;
            this.lblAreaYd.BackColor = System.Drawing.Color.Transparent;
            this.lblAreaYd.Location = new System.Drawing.Point(16, 252);
            this.lblAreaYd.Name = "lblAreaYd";
            this.lblAreaYd.Size = new System.Drawing.Size(114, 13);
            this.lblAreaYd.TabIndex = 28;
            this.lblAreaYd.Text = "Total Area in Sq. Yard ";
            // 
            // lblAreaFt
            // 
            this.lblAreaFt.AutoSize = true;
            this.lblAreaFt.BackColor = System.Drawing.Color.Transparent;
            this.lblAreaFt.Location = new System.Drawing.Point(16, 230);
            this.lblAreaFt.Name = "lblAreaFt";
            this.lblAreaFt.Size = new System.Drawing.Size(110, 13);
            this.lblAreaFt.TabIndex = 25;
            this.lblAreaFt.Text = "Total Area in Sq. Feet";
            // 
            // txtAreaFeet
            // 
            this.txtAreaFeet.Location = new System.Drawing.Point(156, 226);
            this.txtAreaFeet.MaxLength = 10;
            this.txtAreaFeet.Name = "txtAreaFeet";
            this.txtAreaFeet.Size = new System.Drawing.Size(241, 20);
            this.txtAreaFeet.TabIndex = 12;
            this.txtAreaFeet.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtAreaFeet.Validating += new System.ComponentModel.CancelEventHandler(this.txtDecimal_Validating);
            // 
            // LblSeatingCapacity
            // 
            this.LblSeatingCapacity.AutoSize = true;
            this.LblSeatingCapacity.BackColor = System.Drawing.Color.Transparent;
            this.LblSeatingCapacity.Location = new System.Drawing.Point(16, 186);
            this.LblSeatingCapacity.Name = "LblSeatingCapacity";
            this.LblSeatingCapacity.Size = new System.Drawing.Size(87, 13);
            this.LblSeatingCapacity.TabIndex = 15;
            this.LblSeatingCapacity.Text = "Seating Capacity";
            // 
            // txtSeatingCapacity
            // 
            this.txtSeatingCapacity.Location = new System.Drawing.Point(156, 182);
            this.txtSeatingCapacity.MaxLength = 4;
            this.txtSeatingCapacity.Name = "txtSeatingCapacity";
            this.txtSeatingCapacity.Size = new System.Drawing.Size(241, 20);
            this.txtSeatingCapacity.TabIndex = 10;
            this.txtSeatingCapacity.Text = "0";
            this.txtSeatingCapacity.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // txtPowerOutlet
            // 
            this.txtPowerOutlet.Location = new System.Drawing.Point(156, 204);
            this.txtPowerOutlet.MaxLength = 4;
            this.txtPowerOutlet.Name = "txtPowerOutlet";
            this.txtPowerOutlet.Size = new System.Drawing.Size(241, 20);
            this.txtPowerOutlet.TabIndex = 11;
            this.txtPowerOutlet.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtPowerOutlet.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
            // 
            // lblPowerOutlet
            // 
            this.lblPowerOutlet.AutoSize = true;
            this.lblPowerOutlet.BackColor = System.Drawing.Color.Transparent;
            this.lblPowerOutlet.Location = new System.Drawing.Point(16, 208);
            this.lblPowerOutlet.Name = "lblPowerOutlet";
            this.lblPowerOutlet.Size = new System.Drawing.Size(68, 13);
            this.lblPowerOutlet.TabIndex = 14;
            this.lblPowerOutlet.Text = "Power Outlet";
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
            this.tlpRoom.SetToolTip(this.btnBranch, "Add Branch.");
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
            this.tlpRoom.SetToolTip(this.btnAddInstitute, "Add Institute.");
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
            this.lblRooms.Location = new System.Drawing.Point(16, 164);
            this.lblRooms.Name = "lblRooms";
            this.lblRooms.Size = new System.Drawing.Size(93, 13);
            this.lblRooms.TabIndex = 9;
            this.lblRooms.Text = "Total No. of Seats";
            // 
            // txtTotalNoOfSeats
            // 
            this.txtTotalNoOfSeats.Location = new System.Drawing.Point(156, 160);
            this.txtTotalNoOfSeats.MaxLength = 4;
            this.txtTotalNoOfSeats.Name = "txtTotalNoOfSeats";
            this.txtTotalNoOfSeats.Size = new System.Drawing.Size(241, 20);
            this.txtTotalNoOfSeats.TabIndex = 9;
            this.txtTotalNoOfSeats.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtTotalNoOfSeats.Validating += new System.ComponentModel.CancelEventHandler(this.txtInteger_Validating);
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
            this.picLine.Location = new System.Drawing.Point(136, 27);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(683, 1);
            this.picLine.TabIndex = 1;
            this.picLine.TabStop = false;
            // 
            // lblHRoom
            // 
            this.lblHRoom.AutoSize = true;
            this.lblHRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblHRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHRoom.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHRoom.Location = new System.Drawing.Point(0, 18);
            this.lblHRoom.Name = "lblHRoom";
            this.lblHRoom.Size = new System.Drawing.Size(139, 16);
            this.lblHRoom.TabIndex = 0;
            this.lblHRoom.Text = "Room\'s Particulars";
            // 
            // tlbRoom
            // 
            this.tlbRoom.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbRoom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbRoom.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbRoom.Location = new System.Drawing.Point(0, 94);
            this.tlbRoom.Name = "tlbRoom";
            this.tlbRoom.Size = new System.Drawing.Size(899, 25);
            this.tlbRoom.TabIndex = 18;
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
            // frmManageRoomDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbRoom);
            this.Controls.Add(this.tbcRoom);
            this.Name = "frmManageRoomDetail";
            this.Text = "Room Manage";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmManageRoomDetail_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageRoomDetail_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageRoomDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcRoom, 0);
            this.Controls.SetChildIndex(this.tlbRoom, 0);
            this.tbcRoom.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tlbRoom.ResumeLayout(false);
            this.tlbRoom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcRoom;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.Button btnFloor;
        private System.Windows.Forms.ComboBox cmbFloor;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.Button btnBuilding;
        private System.Windows.Forms.ComboBox cmbBuilding;
        private System.Windows.Forms.Label lblBuilding;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtAreaYard;
        private System.Windows.Forms.Label lblAreaYd;
        private System.Windows.Forms.Label lblAreaFt;
        private System.Windows.Forms.TextBox txtAreaFeet;
        private System.Windows.Forms.Label LblSeatingCapacity;
        private System.Windows.Forms.TextBox txtSeatingCapacity;
        private System.Windows.Forms.TextBox txtPowerOutlet;
        private System.Windows.Forms.Label lblPowerOutlet;
        private System.Windows.Forms.Button btnBranch;
        private System.Windows.Forms.Button btnAddInstitute;
        private System.Windows.Forms.ComboBox cmbInstitute;
        private System.Windows.Forms.Label lblInstitute;
        private System.Windows.Forms.ComboBox cmbBranch;
        private System.Windows.Forms.Label lblRooms;
        private System.Windows.Forms.TextBox txtTotalNoOfSeats;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHRoom;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.ToolStrip tlbRoom;
        public System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnSaveandNew;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.ToolTip tlpRoom;
    }
}
