namespace EdoftExpress
{
    partial class frmPopUpSearch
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
            this.picBar = new System.Windows.Forms.PictureBox();
            this.tbcSearchStudent = new System.Windows.Forms.TabControl();
            this.tbpSearch = new System.Windows.Forms.TabPage();
            this.grdSearchStudent = new System.Windows.Forms.DataGridView();
            this.txtGRNo = new System.Windows.Forms.TextBox();
            this.lblGRNO = new System.Windows.Forms.Label();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtCNIC = new System.Windows.Forms.TextBox();
            this.txtPhoneNo = new System.Windows.Forms.TextBox();
            this.txtCellNo = new System.Windows.Forms.TextBox();
            this.txtSection = new System.Windows.Forms.TextBox();
            this.txtClass = new System.Windows.Forms.TextBox();
            this.txtMotherName = new System.Windows.Forms.TextBox();
            this.txtFatherName = new System.Windows.Forms.TextBox();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblMotherName = new System.Windows.Forms.Label();
            this.lblCNIC = new System.Windows.Forms.Label();
            this.lblPhoneNo = new System.Windows.Forms.Label();
            this.lblCellNo = new System.Windows.Forms.Label();
            this.lblSection = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblFatherName = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.errProviderGRNO = new System.Windows.Forms.ErrorProvider(this.components);
            this.tlpSearch = new System.Windows.Forms.ToolTip(this.components);
            this.txtRollNo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picBar)).BeginInit();
            this.tbcSearchStudent.SuspendLayout();
            this.tbpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearchStudent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProviderGRNO)).BeginInit();
            this.SuspendLayout();
            // 
            // picBar
            // 
            this.picBar.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBarsmall;
            this.picBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBar.Location = new System.Drawing.Point(0, 0);
            this.picBar.Name = "picBar";
            this.picBar.Size = new System.Drawing.Size(926, 44);
            this.picBar.TabIndex = 1;
            this.picBar.TabStop = false;
            // 
            // tbcSearchStudent
            // 
            this.tbcSearchStudent.Controls.Add(this.tbpSearch);
            this.tbcSearchStudent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcSearchStudent.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbcSearchStudent.Location = new System.Drawing.Point(0, 44);
            this.tbcSearchStudent.Name = "tbcSearchStudent";
            this.tbcSearchStudent.SelectedIndex = 0;
            this.tbcSearchStudent.Size = new System.Drawing.Size(926, 342);
            this.tbcSearchStudent.TabIndex = 2;
            this.tbcSearchStudent.TabStop = false;
            this.tbcSearchStudent.SelectedIndexChanged += new System.EventHandler(this.tbcSearchStudent_SelectedIndexChanged);
            // 
            // tbpSearch
            // 
            this.tbpSearch.BackColor = System.Drawing.Color.White;
            this.tbpSearch.Controls.Add(this.txtRollNo);
            this.tbpSearch.Controls.Add(this.label1);
            this.tbpSearch.Controls.Add(this.grdSearchStudent);
            this.tbpSearch.Controls.Add(this.txtGRNo);
            this.tbpSearch.Controls.Add(this.lblGRNO);
            this.tbpSearch.Controls.Add(this.picLine);
            this.tbpSearch.Controls.Add(this.btnSearch);
            this.tbpSearch.Controls.Add(this.txtCNIC);
            this.tbpSearch.Controls.Add(this.txtPhoneNo);
            this.tbpSearch.Controls.Add(this.txtCellNo);
            this.tbpSearch.Controls.Add(this.txtSection);
            this.tbpSearch.Controls.Add(this.txtClass);
            this.tbpSearch.Controls.Add(this.txtMotherName);
            this.tbpSearch.Controls.Add(this.txtFatherName);
            this.tbpSearch.Controls.Add(this.txtStudentName);
            this.tbpSearch.Controls.Add(this.lblMotherName);
            this.tbpSearch.Controls.Add(this.lblCNIC);
            this.tbpSearch.Controls.Add(this.lblPhoneNo);
            this.tbpSearch.Controls.Add(this.lblCellNo);
            this.tbpSearch.Controls.Add(this.lblSection);
            this.tbpSearch.Controls.Add(this.lblClass);
            this.tbpSearch.Controls.Add(this.lblFatherName);
            this.tbpSearch.Controls.Add(this.lblStudentName);
            this.tbpSearch.Controls.Add(this.lblSearchBy);
            this.tbpSearch.Location = new System.Drawing.Point(4, 23);
            this.tbpSearch.Name = "tbpSearch";
            this.tbpSearch.Padding = new System.Windows.Forms.Padding(3);
            this.tbpSearch.Size = new System.Drawing.Size(918, 315);
            this.tbpSearch.TabIndex = 0;
            this.tbpSearch.Text = "Search";
            // 
            // grdSearchStudent
            // 
            this.grdSearchStudent.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdSearchStudent.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdSearchStudent.BackgroundColor = System.Drawing.Color.White;
            this.grdSearchStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdSearchStudent.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.grdSearchStudent.Location = new System.Drawing.Point(291, 34);
            this.grdSearchStudent.MultiSelect = false;
            this.grdSearchStudent.Name = "grdSearchStudent";
            this.grdSearchStudent.ReadOnly = true;
            this.grdSearchStudent.RowHeadersVisible = false;
            this.grdSearchStudent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearchStudent.Size = new System.Drawing.Size(619, 227);
            this.grdSearchStudent.TabIndex = 59;
            this.grdSearchStudent.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearchStudent_CellMouseDoubleClick);
            // 
            // txtGRNo
            // 
            this.txtGRNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGRNo.Location = new System.Drawing.Point(95, 126);
            this.txtGRNo.MaxLength = 20;
            this.txtGRNo.Name = "txtGRNo";
            this.txtGRNo.Size = new System.Drawing.Size(190, 20);
            this.txtGRNo.TabIndex = 3;
            this.tlpSearch.SetToolTip(this.txtGRNo, "Enter Valid Roll No.");
            this.txtGRNo.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtGRNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // lblGRNO
            // 
            this.lblGRNO.AutoSize = true;
            this.lblGRNO.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGRNO.Location = new System.Drawing.Point(14, 129);
            this.lblGRNO.Name = "lblGRNO";
            this.lblGRNO.Size = new System.Drawing.Size(38, 14);
            this.lblGRNO.TabIndex = 58;
            this.lblGRNO.Text = "GR.No";
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(80, 16);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(829, 2);
            this.picLine.TabIndex = 51;
            this.picLine.TabStop = false;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(210, 264);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 10;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_2);
            // 
            // txtCNIC
            // 
            this.txtCNIC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCNIC.Location = new System.Drawing.Point(95, 241);
            this.txtCNIC.MaxLength = 20;
            this.txtCNIC.Name = "txtCNIC";
            this.txtCNIC.Size = new System.Drawing.Size(190, 20);
            this.txtCNIC.TabIndex = 8;
            this.tlpSearch.SetToolTip(this.txtCNIC, "Enter Student CNIC No.");
            this.txtCNIC.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtCNIC.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // txtPhoneNo
            // 
            this.txtPhoneNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhoneNo.Location = new System.Drawing.Point(95, 218);
            this.txtPhoneNo.MaxLength = 20;
            this.txtPhoneNo.Name = "txtPhoneNo";
            this.txtPhoneNo.Size = new System.Drawing.Size(190, 20);
            this.txtPhoneNo.TabIndex = 7;
            this.tlpSearch.SetToolTip(this.txtPhoneNo, "Enter Student\'s Home Phone No.");
            this.txtPhoneNo.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtPhoneNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // txtCellNo
            // 
            this.txtCellNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCellNo.Location = new System.Drawing.Point(95, 195);
            this.txtCellNo.MaxLength = 20;
            this.txtCellNo.Name = "txtCellNo";
            this.txtCellNo.Size = new System.Drawing.Size(190, 20);
            this.txtCellNo.TabIndex = 6;
            this.tlpSearch.SetToolTip(this.txtCellNo, "Enter Student\'s Cell No.");
            this.txtCellNo.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtCellNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // txtSection
            // 
            this.txtSection.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSection.Location = new System.Drawing.Point(95, 172);
            this.txtSection.MaxLength = 15;
            this.txtSection.Name = "txtSection";
            this.txtSection.Size = new System.Drawing.Size(190, 20);
            this.txtSection.TabIndex = 5;
            this.tlpSearch.SetToolTip(this.txtSection, "Enter Student Current Section.");
            this.txtSection.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtSection.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // txtClass
            // 
            this.txtClass.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClass.Location = new System.Drawing.Point(95, 149);
            this.txtClass.MaxLength = 15;
            this.txtClass.Name = "txtClass";
            this.txtClass.Size = new System.Drawing.Size(190, 20);
            this.txtClass.TabIndex = 4;
            this.tlpSearch.SetToolTip(this.txtClass, "Enter Current Student\'s Class.");
            this.txtClass.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtClass.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // txtMotherName
            // 
            this.txtMotherName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMotherName.Location = new System.Drawing.Point(95, 80);
            this.txtMotherName.MaxLength = 40;
            this.txtMotherName.Name = "txtMotherName";
            this.txtMotherName.Size = new System.Drawing.Size(190, 20);
            this.txtMotherName.TabIndex = 2;
            this.tlpSearch.SetToolTip(this.txtMotherName, "Enter Valid Student\'s Mother Name.");
            this.txtMotherName.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtMotherName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // txtFatherName
            // 
            this.txtFatherName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFatherName.Location = new System.Drawing.Point(95, 57);
            this.txtFatherName.MaxLength = 40;
            this.txtFatherName.Name = "txtFatherName";
            this.txtFatherName.Size = new System.Drawing.Size(190, 20);
            this.txtFatherName.TabIndex = 1;
            this.tlpSearch.SetToolTip(this.txtFatherName, "Enter Valid Student\'s Father Name.");
            this.txtFatherName.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtFatherName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // txtStudentName
            // 
            this.txtStudentName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentName.Location = new System.Drawing.Point(95, 34);
            this.txtStudentName.MaxLength = 40;
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(190, 20);
            this.txtStudentName.TabIndex = 0;
            this.tlpSearch.SetToolTip(this.txtStudentName, "Enter Valid Student\'s First Name.");
            this.txtStudentName.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            this.txtStudentName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
            // 
            // lblMotherName
            // 
            this.lblMotherName.AutoSize = true;
            this.lblMotherName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotherName.Location = new System.Drawing.Point(14, 83);
            this.lblMotherName.Name = "lblMotherName";
            this.lblMotherName.Size = new System.Drawing.Size(70, 14);
            this.lblMotherName.TabIndex = 38;
            this.lblMotherName.Text = "Mother Name";
            // 
            // lblCNIC
            // 
            this.lblCNIC.AutoSize = true;
            this.lblCNIC.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCNIC.Location = new System.Drawing.Point(14, 245);
            this.lblCNIC.Name = "lblCNIC";
            this.lblCNIC.Size = new System.Drawing.Size(30, 14);
            this.lblCNIC.TabIndex = 36;
            this.lblCNIC.Text = "CNIC";
            // 
            // lblPhoneNo
            // 
            this.lblPhoneNo.AutoSize = true;
            this.lblPhoneNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneNo.Location = new System.Drawing.Point(14, 222);
            this.lblPhoneNo.Name = "lblPhoneNo";
            this.lblPhoneNo.Size = new System.Drawing.Size(53, 14);
            this.lblPhoneNo.TabIndex = 35;
            this.lblPhoneNo.Text = "Phone No";
            // 
            // lblCellNo
            // 
            this.lblCellNo.AutoSize = true;
            this.lblCellNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCellNo.Location = new System.Drawing.Point(14, 198);
            this.lblCellNo.Name = "lblCellNo";
            this.lblCellNo.Size = new System.Drawing.Size(40, 14);
            this.lblCellNo.TabIndex = 34;
            this.lblCellNo.Text = "Cell No";
            // 
            // lblSection
            // 
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSection.Location = new System.Drawing.Point(14, 175);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(43, 14);
            this.lblSection.TabIndex = 33;
            this.lblSection.Text = "Section";
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClass.Location = new System.Drawing.Point(14, 152);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(34, 14);
            this.lblClass.TabIndex = 32;
            this.lblClass.Text = "Class";
            // 
            // lblFatherName
            // 
            this.lblFatherName.AutoSize = true;
            this.lblFatherName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFatherName.Location = new System.Drawing.Point(14, 60);
            this.lblFatherName.Name = "lblFatherName";
            this.lblFatherName.Size = new System.Drawing.Size(68, 14);
            this.lblFatherName.TabIndex = 29;
            this.lblFatherName.Text = "Father Name";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentName.Location = new System.Drawing.Point(14, 37);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(74, 14);
            this.lblStudentName.TabIndex = 28;
            this.lblStudentName.Text = "Student Name";
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Arial Unicode MS", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.ForeColor = System.Drawing.Color.Black;
            this.lblSearchBy.Location = new System.Drawing.Point(-1, 5);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(82, 20);
            this.lblSearchBy.TabIndex = 27;
            this.lblSearchBy.Text = "Search By ";
            // 
            // errProviderGRNO
            // 
            this.errProviderGRNO.ContainerControl = this;
            // 
            // txtRollNo
            // 
            this.txtRollNo.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRollNo.Location = new System.Drawing.Point(95, 103);
            this.txtRollNo.MaxLength = 20;
            this.txtRollNo.Name = "txtRollNo";
            this.txtRollNo.Size = new System.Drawing.Size(190, 20);
            this.txtRollNo.TabIndex = 60;
            this.tlpSearch.SetToolTip(this.txtRollNo, "Enter Valid Roll No.");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(14, 106);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 14);
            this.label1.TabIndex = 61;
            this.label1.Text = "Roll No";
            // 
            // frmPopUpSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(926, 386);
            this.Controls.Add(this.tbcSearchStudent);
            this.Controls.Add(this.picBar);
            this.Font = new System.Drawing.Font("Lucida Sans Unicode", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPopUpSearch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EDOFT Search Student";
            this.Load += new System.EventHandler(this.frmPopUpSearch_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picBar)).EndInit();
            this.tbcSearchStudent.ResumeLayout(false);
            this.tbpSearch.ResumeLayout(false);
            this.tbpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearchStudent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProviderGRNO)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picBar;
        private System.Windows.Forms.TabControl tbcSearchStudent;
        private System.Windows.Forms.TabPage tbpSearch;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtCNIC;
        private System.Windows.Forms.TextBox txtPhoneNo;
        private System.Windows.Forms.TextBox txtCellNo;
        private System.Windows.Forms.TextBox txtSection;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.TextBox txtMotherName;
        private System.Windows.Forms.TextBox txtFatherName;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblMotherName;
        private System.Windows.Forms.Label lblCNIC;
        private System.Windows.Forms.Label lblPhoneNo;
        private System.Windows.Forms.Label lblCellNo;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblFatherName;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.TextBox txtGRNo;
        private System.Windows.Forms.Label lblGRNO;
        private System.Windows.Forms.DataGridView grdSearchStudent;
        private System.Windows.Forms.ErrorProvider errProviderGRNO;
        private System.Windows.Forms.ToolTip tlpSearch;
        private System.Windows.Forms.TextBox txtRollNo;
        private System.Windows.Forms.Label label1;
    }
}