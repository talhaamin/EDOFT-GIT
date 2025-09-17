using DomainLayer;
namespace EdoftExpress
{
    partial class frmManageInstituteDetail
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
            DomainContext objContext = null;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageInstituteDetail));
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.txtBankAccount = new System.Windows.Forms.TextBox();
            this.lblAccount = new System.Windows.Forms.Label();
            this.dtpkEstablishDate = new System.Windows.Forms.DateTimePicker();
            this.lblEstablishDate = new System.Windows.Forms.Label();
            this.txtAdminLName = new System.Windows.Forms.TextBox();
            this.lblAdminLName = new System.Windows.Forms.Label();
            this.txtAdminFName = new System.Windows.Forms.TextBox();
            this.lblAdminFName = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHInstitute = new System.Windows.Forms.Label();
            this.lblPh2 = new System.Windows.Forms.Label();
            this.txtOtherInfo = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtPh2 = new System.Windows.Forms.TextBox();
            this.txtPh1 = new System.Windows.Forms.TextBox();
            this.txtFax = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtWebsite = new System.Windows.Forms.TextBox();
            this.txtInstituteName = new System.Windows.Forms.TextBox();
            this.lblInformation = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblPh1 = new System.Windows.Forms.Label();
            this.lblFax = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblWebsite = new System.Windows.Forms.Label();
            this.lblInstituteName = new System.Windows.Forms.Label();
            this.tbcInstitute = new System.Windows.Forms.TabControl();
            this.tlbInstitute = new System.Windows.Forms.ToolStrip();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnSaveandNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveNew = new System.Windows.Forms.ToolStripButton();
            this.btnSaveClose = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtAnnualCharges = new System.Windows.Forms.TextBox();
            this.lblAnnualCharges = new System.Windows.Forms.Label();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.tbcInstitute.SuspendLayout();
            this.tlbInstitute.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.tbpGeneral.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tbpGeneral.Controls.Add(this.txtAnnualCharges);
            this.tbpGeneral.Controls.Add(this.lblAnnualCharges);
            this.tbpGeneral.Controls.Add(this.txtBankAccount);
            this.tbpGeneral.Controls.Add(this.lblAccount);
            this.tbpGeneral.Controls.Add(this.dtpkEstablishDate);
            this.tbpGeneral.Controls.Add(this.lblEstablishDate);
            this.tbpGeneral.Controls.Add(this.txtAdminLName);
            this.tbpGeneral.Controls.Add(this.lblAdminLName);
            this.tbpGeneral.Controls.Add(this.txtAdminFName);
            this.tbpGeneral.Controls.Add(this.lblAdminFName);
            this.tbpGeneral.Controls.Add(this.txtId);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHInstitute);
            this.tbpGeneral.Controls.Add(this.lblPh2);
            this.tbpGeneral.Controls.Add(this.txtOtherInfo);
            this.tbpGeneral.Controls.Add(this.txtAddress);
            this.tbpGeneral.Controls.Add(this.txtPh2);
            this.tbpGeneral.Controls.Add(this.txtPh1);
            this.tbpGeneral.Controls.Add(this.txtFax);
            this.tbpGeneral.Controls.Add(this.txtEmail);
            this.tbpGeneral.Controls.Add(this.txtWebsite);
            this.tbpGeneral.Controls.Add(this.txtInstituteName);
            this.tbpGeneral.Controls.Add(this.lblInformation);
            this.tbpGeneral.Controls.Add(this.lblAddress);
            this.tbpGeneral.Controls.Add(this.lblPh1);
            this.tbpGeneral.Controls.Add(this.lblFax);
            this.tbpGeneral.Controls.Add(this.lblEmail);
            this.tbpGeneral.Controls.Add(this.lblWebsite);
            this.tbpGeneral.Controls.Add(this.lblInstituteName);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGeneral.Size = new System.Drawing.Size(891, 434);
            this.tbpGeneral.TabIndex = 0;
            this.tbpGeneral.Text = "General";
            // 
            // txtBankAccount
            // 
            this.txtBankAccount.BackColor = System.Drawing.Color.White;
            this.txtBankAccount.Location = new System.Drawing.Point(156, 244);
            this.txtBankAccount.MaxLength = 253;
            this.txtBankAccount.Name = "txtBankAccount";
            this.txtBankAccount.Size = new System.Drawing.Size(241, 20);
            this.txtBankAccount.TabIndex = 28;
            // 
            // lblAccount
            // 
            this.lblAccount.AutoSize = true;
            this.lblAccount.BackColor = System.Drawing.Color.Transparent;
            this.lblAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblAccount.ForeColor = System.Drawing.Color.Black;
            this.lblAccount.Location = new System.Drawing.Point(16, 244);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(95, 13);
            this.lblAccount.TabIndex = 27;
            this.lblAccount.Text = "Bank Account No.";
            // 
            // dtpkEstablishDate
            // 
            this.dtpkEstablishDate.CalendarMonthBackground = System.Drawing.SystemColors.InactiveCaptionText;
            this.dtpkEstablishDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(150)))), ((int)(((byte)(202)))));
            this.dtpkEstablishDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkEstablishDate.Location = new System.Drawing.Point(156, 112);
            this.dtpkEstablishDate.Name = "dtpkEstablishDate";
            this.dtpkEstablishDate.Size = new System.Drawing.Size(241, 20);
            this.dtpkEstablishDate.TabIndex = 4;
            this.dtpkEstablishDate.ValueChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // lblEstablishDate
            // 
            this.lblEstablishDate.AutoSize = true;
            this.lblEstablishDate.BackColor = System.Drawing.Color.Transparent;
            this.lblEstablishDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblEstablishDate.ForeColor = System.Drawing.Color.Black;
            this.lblEstablishDate.Location = new System.Drawing.Point(16, 112);
            this.lblEstablishDate.Name = "lblEstablishDate";
            this.lblEstablishDate.Size = new System.Drawing.Size(75, 13);
            this.lblEstablishDate.TabIndex = 26;
            this.lblEstablishDate.Text = "Establish Date";
            // 
            // txtAdminLName
            // 
            this.txtAdminLName.Location = new System.Drawing.Point(156, 90);
            this.txtAdminLName.MaxLength = 48;
            this.txtAdminLName.Name = "txtAdminLName";
            this.txtAdminLName.Size = new System.Drawing.Size(241, 20);
            this.txtAdminLName.TabIndex = 3;
            this.txtAdminLName.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // lblAdminLName
            // 
            this.lblAdminLName.AutoSize = true;
            this.lblAdminLName.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminLName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblAdminLName.ForeColor = System.Drawing.Color.Black;
            this.lblAdminLName.Location = new System.Drawing.Point(16, 90);
            this.lblAdminLName.Name = "lblAdminLName";
            this.lblAdminLName.Size = new System.Drawing.Size(119, 13);
            this.lblAdminLName.TabIndex = 24;
            this.lblAdminLName.Text = "Administrator Last name";
            // 
            // txtAdminFName
            // 
            this.txtAdminFName.Location = new System.Drawing.Point(156, 68);
            this.txtAdminFName.MaxLength = 48;
            this.txtAdminFName.Name = "txtAdminFName";
            this.txtAdminFName.Size = new System.Drawing.Size(241, 20);
            this.txtAdminFName.TabIndex = 2;
            this.txtAdminFName.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // lblAdminFName
            // 
            this.lblAdminFName.AutoSize = true;
            this.lblAdminFName.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminFName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblAdminFName.ForeColor = System.Drawing.Color.Black;
            this.lblAdminFName.Location = new System.Drawing.Point(16, 68);
            this.lblAdminFName.Name = "lblAdminFName";
            this.lblAdminFName.Size = new System.Drawing.Size(120, 13);
            this.lblAdminFName.TabIndex = 22;
            this.lblAdminFName.Text = "Administrator First Name";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(788, 6);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 20);
            this.txtId.TabIndex = 21;
            this.txtId.Text = "-1";
            this.txtId.Visible = false;
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(149, 28);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(670, 1);
            this.picLine.TabIndex = 20;
            this.picLine.TabStop = false;
            // 
            // lblHInstitute
            // 
            this.lblHInstitute.AutoSize = true;
            this.lblHInstitute.BackColor = System.Drawing.Color.Transparent;
            this.lblHInstitute.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHInstitute.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHInstitute.Location = new System.Drawing.Point(0, 18);
            this.lblHInstitute.Name = "lblHInstitute";
            this.lblHInstitute.Size = new System.Drawing.Size(151, 16);
            this.lblHInstitute.TabIndex = 19;
            this.lblHInstitute.Text = "Institute\'s Particulars";
            // 
            // lblPh2
            // 
            this.lblPh2.AutoSize = true;
            this.lblPh2.BackColor = System.Drawing.Color.Transparent;
            this.lblPh2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblPh2.ForeColor = System.Drawing.Color.Black;
            this.lblPh2.Location = new System.Drawing.Point(16, 222);
            this.lblPh2.Name = "lblPh2";
            this.lblPh2.Size = new System.Drawing.Size(47, 13);
            this.lblPh2.TabIndex = 18;
            this.lblPh2.Text = "Phone 2";
            // 
            // txtOtherInfo
            // 
            this.txtOtherInfo.Location = new System.Drawing.Point(156, 349);
            this.txtOtherInfo.MaxLength = 998;
            this.txtOtherInfo.Multiline = true;
            this.txtOtherInfo.Name = "txtOtherInfo";
            this.txtOtherInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOtherInfo.Size = new System.Drawing.Size(241, 56);
            this.txtOtherInfo.TabIndex = 11;
            this.txtOtherInfo.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(156, 291);
            this.txtAddress.MaxLength = 198;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(241, 56);
            this.txtAddress.TabIndex = 10;
            this.txtAddress.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // txtPh2
            // 
            this.txtPh2.Location = new System.Drawing.Point(156, 222);
            this.txtPh2.MaxLength = 20;
            this.txtPh2.Name = "txtPh2";
            this.txtPh2.Size = new System.Drawing.Size(241, 20);
            this.txtPh2.TabIndex = 9;
            this.txtPh2.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // txtPh1
            // 
            this.txtPh1.Location = new System.Drawing.Point(156, 200);
            this.txtPh1.MaxLength = 20;
            this.txtPh1.Name = "txtPh1";
            this.txtPh1.Size = new System.Drawing.Size(241, 20);
            this.txtPh1.TabIndex = 8;
            this.txtPh1.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            // 
            // txtFax
            // 
            this.txtFax.Location = new System.Drawing.Point(156, 178);
            this.txtFax.MaxLength = 48;
            this.txtFax.Name = "txtFax";
            this.txtFax.Size = new System.Drawing.Size(241, 20);
            this.txtFax.TabIndex = 7;
            this.txtFax.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtFax.Validating += new System.ComponentModel.CancelEventHandler(this.txtFax_Validating);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(156, 156);
            this.txtEmail.MaxLength = 48;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(241, 20);
            this.txtEmail.TabIndex = 6;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtEmail_Validating);
            // 
            // txtWebsite
            // 
            this.txtWebsite.Location = new System.Drawing.Point(156, 134);
            this.txtWebsite.MaxLength = 48;
            this.txtWebsite.Name = "txtWebsite";
            this.txtWebsite.Size = new System.Drawing.Size(241, 20);
            this.txtWebsite.TabIndex = 5;
            this.txtWebsite.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtWebsite.Validating += new System.ComponentModel.CancelEventHandler(this.txtWebsite_Validating);
            // 
            // txtInstituteName
            // 
            this.txtInstituteName.BackColor = System.Drawing.Color.White;
            this.txtInstituteName.Location = new System.Drawing.Point(156, 46);
            this.txtInstituteName.MaxLength = 253;
            this.txtInstituteName.Name = "txtInstituteName";
            this.txtInstituteName.Size = new System.Drawing.Size(241, 20);
            this.txtInstituteName.TabIndex = 1;
            this.txtInstituteName.TextChanged += new System.EventHandler(this.txtChange_TextChanged);
            this.txtInstituteName.Validating += new System.ComponentModel.CancelEventHandler(this.txtInstituteName_Validating);
            // 
            // lblInformation
            // 
            this.lblInformation.AutoSize = true;
            this.lblInformation.BackColor = System.Drawing.Color.Transparent;
            this.lblInformation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblInformation.ForeColor = System.Drawing.Color.Black;
            this.lblInformation.Location = new System.Drawing.Point(16, 349);
            this.lblInformation.Name = "lblInformation";
            this.lblInformation.Size = new System.Drawing.Size(88, 13);
            this.lblInformation.TabIndex = 14;
            this.lblInformation.Text = "Other Information";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblAddress.ForeColor = System.Drawing.Color.Black;
            this.lblAddress.Location = new System.Drawing.Point(16, 291);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(45, 13);
            this.lblAddress.TabIndex = 12;
            this.lblAddress.Text = "Address";
            // 
            // lblPh1
            // 
            this.lblPh1.AutoSize = true;
            this.lblPh1.BackColor = System.Drawing.Color.Transparent;
            this.lblPh1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblPh1.ForeColor = System.Drawing.Color.Black;
            this.lblPh1.Location = new System.Drawing.Point(16, 200);
            this.lblPh1.Name = "lblPh1";
            this.lblPh1.Size = new System.Drawing.Size(47, 13);
            this.lblPh1.TabIndex = 8;
            this.lblPh1.Text = "Phone 1";
            // 
            // lblFax
            // 
            this.lblFax.AutoSize = true;
            this.lblFax.BackColor = System.Drawing.Color.Transparent;
            this.lblFax.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblFax.ForeColor = System.Drawing.Color.Black;
            this.lblFax.Location = new System.Drawing.Point(16, 178);
            this.lblFax.Name = "lblFax";
            this.lblFax.Size = new System.Drawing.Size(27, 13);
            this.lblFax.TabIndex = 6;
            this.lblFax.Text = "Fax ";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblEmail.ForeColor = System.Drawing.Color.Black;
            this.lblEmail.Location = new System.Drawing.Point(16, 156);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(32, 13);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email";
            // 
            // lblWebsite
            // 
            this.lblWebsite.AutoSize = true;
            this.lblWebsite.BackColor = System.Drawing.Color.Transparent;
            this.lblWebsite.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblWebsite.ForeColor = System.Drawing.Color.Black;
            this.lblWebsite.Location = new System.Drawing.Point(16, 134);
            this.lblWebsite.Name = "lblWebsite";
            this.lblWebsite.Size = new System.Drawing.Size(46, 13);
            this.lblWebsite.TabIndex = 2;
            this.lblWebsite.Text = "Website";
            // 
            // lblInstituteName
            // 
            this.lblInstituteName.AutoSize = true;
            this.lblInstituteName.BackColor = System.Drawing.Color.Transparent;
            this.lblInstituteName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblInstituteName.ForeColor = System.Drawing.Color.Black;
            this.lblInstituteName.Location = new System.Drawing.Point(16, 46);
            this.lblInstituteName.Name = "lblInstituteName";
            this.lblInstituteName.Size = new System.Drawing.Size(82, 13);
            this.lblInstituteName.TabIndex = 0;
            this.lblInstituteName.Text = "Institute Name *";
            // 
            // tbcInstitute
            // 
            this.tbcInstitute.Controls.Add(this.tbpGeneral);
            this.tbcInstitute.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcInstitute.HotTrack = true;
            this.tbcInstitute.Location = new System.Drawing.Point(0, 94);
            this.tbcInstitute.Name = "tbcInstitute";
            this.tbcInstitute.SelectedIndex = 0;
            this.tbcInstitute.Size = new System.Drawing.Size(899, 460);
            this.tbcInstitute.TabIndex = 12;
            this.tbcInstitute.TabStop = false;
            // 
            // tlbInstitute
            // 
            this.tlbInstitute.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.tlbInstitute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tlbInstitute.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnSave,
            this.btnSaveandNew,
            this.btnSaveNew,
            this.btnSaveClose,
            this.btnDelete,
            this.btnClose});
            this.tlbInstitute.Location = new System.Drawing.Point(0, 94);
            this.tlbInstitute.Name = "tlbInstitute";
            this.tlbInstitute.Size = new System.Drawing.Size(899, 25);
            this.tlbInstitute.TabIndex = 13;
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
            this.btnSaveandNew.Size = new System.Drawing.Size(85, 22);
            this.btnSaveandNew.Text = "Save and Ne&w";
            this.btnSaveandNew.Click += new System.EventHandler(this.btnSaveandNew_Click);
            // 
            // btnSaveNew
            // 
            this.btnSaveNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveNew.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveNew.Image")));
            this.btnSaveNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveNew.Name = "btnSaveNew";
            this.btnSaveNew.Size = new System.Drawing.Size(78, 22);
            this.btnSaveNew.Text = "Save As &New";
            this.btnSaveNew.Click += new System.EventHandler(this.btnSaveNew_Click);
            // 
            // btnSaveClose
            // 
            this.btnSaveClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveClose.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveClose.Image")));
            this.btnSaveClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveClose.Name = "btnSaveClose";
            this.btnSaveClose.Size = new System.Drawing.Size(90, 22);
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
            this.btnDelete.Size = new System.Drawing.Size(44, 22);
            this.btnDelete.Text = "&Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(40, 22);
            this.btnClose.Text = "C&lose";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // txtAnnualCharges
            // 
            this.txtAnnualCharges.BackColor = System.Drawing.Color.White;
            this.txtAnnualCharges.Location = new System.Drawing.Point(156, 267);
            this.txtAnnualCharges.MaxLength = 5;
            this.txtAnnualCharges.Name = "txtAnnualCharges";
            this.txtAnnualCharges.Size = new System.Drawing.Size(241, 20);
            this.txtAnnualCharges.TabIndex = 30;
            // 
            // lblAnnualCharges
            // 
            this.lblAnnualCharges.AutoSize = true;
            this.lblAnnualCharges.BackColor = System.Drawing.Color.Transparent;
            this.lblAnnualCharges.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblAnnualCharges.ForeColor = System.Drawing.Color.Black;
            this.lblAnnualCharges.Location = new System.Drawing.Point(16, 267);
            this.lblAnnualCharges.Name = "lblAnnualCharges";
            this.lblAnnualCharges.Size = new System.Drawing.Size(82, 13);
            this.lblAnnualCharges.TabIndex = 29;
            this.lblAnnualCharges.Text = "Annual Charges";
            // 
            // frmManageInstituteDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tlbInstitute);
            this.Controls.Add(this.tbcInstitute);
            this.Name = "frmManageInstituteDetail";
            this.Tag = "Institute";
            this.Text = " Institute Manage";
            this.Load += new System.EventHandler(this.frmManageInstituteDetail_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmManageInstituteDetail_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageInstituteDetail_FormClosing);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.frmManageInstituteDetail_MouseMove);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcInstitute, 0);
            this.Controls.SetChildIndex(this.tlbInstitute, 0);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.tbcInstitute.ResumeLayout(false);
            this.tlbInstitute.ResumeLayout(false);
            this.tlbInstitute.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.TextBox txtOtherInfo;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtPh2;
        private System.Windows.Forms.TextBox txtPh1;
        private System.Windows.Forms.TextBox txtFax;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtWebsite;
        private System.Windows.Forms.TextBox txtInstituteName;
        private System.Windows.Forms.Label lblInformation;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblPh1;
        private System.Windows.Forms.Label lblFax;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblWebsite;
        private System.Windows.Forms.Label lblInstituteName;
        private System.Windows.Forms.TabControl tbcInstitute;
        private System.Windows.Forms.Label lblPh2;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHInstitute;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtAdminLName;
        private System.Windows.Forms.Label lblAdminLName;
        private System.Windows.Forms.TextBox txtAdminFName;
        private System.Windows.Forms.Label lblAdminFName;
        private System.Windows.Forms.DateTimePicker dtpkEstablishDate;
        private System.Windows.Forms.Label lblEstablishDate;
        public System.Windows.Forms.ToolStripButton btnSave;
        public System.Windows.Forms.ToolStripButton btnSaveNew;
        public System.Windows.Forms.ToolStripButton btnSaveClose;
        public System.Windows.Forms.ToolStripButton btnDelete;
        public System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.ErrorProvider errProvider;
        public System.Windows.Forms.ToolStrip tlbInstitute;
        public System.Windows.Forms.ToolStripButton btnSaveandNew;
        private System.Windows.Forms.TextBox txtBankAccount;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.TextBox txtAnnualCharges;
        private System.Windows.Forms.Label lblAnnualCharges;

    }
}
