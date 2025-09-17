namespace EdoftExpress
{
    partial class frmManageFeesCollectionHistory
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.cmbInstituteH = new System.Windows.Forms.ComboBox();
            this.label41 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.cmbBranchH = new System.Windows.Forms.ComboBox();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHistory = new System.Windows.Forms.Label();
            this.panRecieptList = new System.Windows.Forms.Panel();
            this.chkDate = new System.Windows.Forms.CheckBox();
            this.chkClassSec = new System.Windows.Forms.CheckBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblstatus = new System.Windows.Forms.Label();
            this.from = new System.Windows.Forms.Label();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.grdRecieptList = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Paid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.panRecieptList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdRecieptList)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainBar.Size = new System.Drawing.Size(220, 94);
            this.btnMainBar.Text = "Fees Collection History";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.toolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.toolStrip1.Location = new System.Drawing.Point(0, 94);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(882, 25);
            this.toolStrip1.TabIndex = 175;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // cmbInstituteH
            // 
            this.cmbInstituteH.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbInstituteH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstituteH.FormattingEnabled = true;
            this.cmbInstituteH.Location = new System.Drawing.Point(101, 153);
            this.cmbInstituteH.Name = "cmbInstituteH";
            this.cmbInstituteH.Size = new System.Drawing.Size(124, 21);
            this.cmbInstituteH.TabIndex = 178;
            this.cmbInstituteH.SelectionChangeCommitted += new System.EventHandler(this.cmbInstituteH_SelectionChangeCommitted);
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.BackColor = System.Drawing.Color.Transparent;
            this.label41.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label41.ForeColor = System.Drawing.Color.Black;
            this.label41.Location = new System.Drawing.Point(253, 153);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(41, 13);
            this.label41.TabIndex = 179;
            this.label41.Text = "Branch";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.BackColor = System.Drawing.Color.Transparent;
            this.label42.Location = new System.Drawing.Point(39, 153);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(47, 13);
            this.label42.TabIndex = 180;
            this.label42.Text = "Institute ";
            // 
            // cmbBranchH
            // 
            this.cmbBranchH.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbBranchH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranchH.FormattingEnabled = true;
            this.cmbBranchH.Location = new System.Drawing.Point(311, 153);
            this.cmbBranchH.Name = "cmbBranchH";
            this.cmbBranchH.Size = new System.Drawing.Size(124, 21);
            this.cmbBranchH.TabIndex = 181;
            this.cmbBranchH.SelectionChangeCommitted += new System.EventHandler(this.cmbBranchH_SelectionChangeCommitted);
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(61, 132);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(775, 1);
            this.picLine.TabIndex = 177;
            this.picLine.TabStop = false;
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.BackColor = System.Drawing.Color.Transparent;
            this.lblHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHistory.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHistory.Location = new System.Drawing.Point(-1, 122);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(61, 16);
            this.lblHistory.TabIndex = 176;
            this.lblHistory.Text = " History";
            // 
            // panRecieptList
            // 
            this.panRecieptList.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow;
            this.panRecieptList.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panRecieptList.Controls.Add(this.chkDate);
            this.panRecieptList.Controls.Add(this.chkClassSec);
            this.panRecieptList.Controls.Add(this.cmbStatus);
            this.panRecieptList.Controls.Add(this.lblstatus);
            this.panRecieptList.Controls.Add(this.from);
            this.panRecieptList.Controls.Add(this.cmbTo);
            this.panRecieptList.Controls.Add(this.lblTo);
            this.panRecieptList.Controls.Add(this.cmbFrom);
            this.panRecieptList.Controls.Add(this.label5);
            this.panRecieptList.Controls.Add(this.cmbClass);
            this.panRecieptList.Controls.Add(this.label8);
            this.panRecieptList.Controls.Add(this.grdRecieptList);
            this.panRecieptList.Location = new System.Drawing.Point(42, 185);
            this.panRecieptList.Name = "panRecieptList";
            this.panRecieptList.Size = new System.Drawing.Size(794, 390);
            this.panRecieptList.TabIndex = 182;
            // 
            // chkDate
            // 
            this.chkDate.AutoSize = true;
            this.chkDate.BackColor = System.Drawing.Color.Transparent;
            this.chkDate.Location = new System.Drawing.Point(192, 7);
            this.chkDate.Name = "chkDate";
            this.chkDate.Size = new System.Drawing.Size(15, 14);
            this.chkDate.TabIndex = 158;
            this.chkDate.UseVisualStyleBackColor = false;
            this.chkDate.CheckStateChanged += new System.EventHandler(this.chkDate_CheckStateChanged);
            // 
            // chkClassSec
            // 
            this.chkClassSec.AutoSize = true;
            this.chkClassSec.BackColor = System.Drawing.Color.Transparent;
            this.chkClassSec.Location = new System.Drawing.Point(8, 7);
            this.chkClassSec.Name = "chkClassSec";
            this.chkClassSec.Size = new System.Drawing.Size(15, 14);
            this.chkClassSec.TabIndex = 157;
            this.chkClassSec.UseVisualStyleBackColor = false;
            this.chkClassSec.CheckStateChanged += new System.EventHandler(this.chkClassSec_CheckStateChanged);
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Both",
            "Paid",
            "Not Paid"});
            this.cmbStatus.Location = new System.Drawing.Point(699, 3);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(68, 21);
            this.cmbStatus.TabIndex = 156;
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.cmbStatus_SelectionChangeCommitted);
            // 
            // lblstatus
            // 
            this.lblstatus.AutoSize = true;
            this.lblstatus.BackColor = System.Drawing.Color.Transparent;
            this.lblstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblstatus.ForeColor = System.Drawing.Color.Black;
            this.lblstatus.Location = new System.Drawing.Point(657, 3);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(37, 13);
            this.lblstatus.TabIndex = 155;
            this.lblstatus.Text = "Status";
            // 
            // from
            // 
            this.from.AutoSize = true;
            this.from.BackColor = System.Drawing.Color.Transparent;
            this.from.Location = new System.Drawing.Point(264, 11);
            this.from.Name = "from";
            this.from.Size = new System.Drawing.Size(27, 13);
            this.from.TabIndex = 154;
            this.from.Text = "from";
            // 
            // cmbTo
            // 
            this.cmbTo.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.Enabled = false;
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new System.Drawing.Point(462, 3);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(124, 21);
            this.cmbTo.TabIndex = 153;
            this.cmbTo.SelectionChangeCommitted += new System.EventHandler(this.cmbFrom_SelectionChangeCommitted);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            this.lblTo.Location = new System.Drawing.Point(440, 11);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(16, 13);
            this.lblTo.TabIndex = 152;
            this.lblTo.Text = "to";
            // 
            // cmbFrom
            // 
            this.cmbFrom.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.Enabled = false;
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new System.Drawing.Point(297, 3);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(124, 21);
            this.cmbFrom.TabIndex = 151;
            this.cmbFrom.SelectionChangeCommitted += new System.EventHandler(this.cmbFrom_SelectionChangeCommitted);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(209, 3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 150;
            this.label5.Text = "Issue Date";
            // 
            // cmbClass
            // 
            this.cmbClass.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Enabled = false;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(59, 3);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(124, 21);
            this.cmbClass.TabIndex = 147;
            this.cmbClass.SelectionChangeCommitted += new System.EventHandler(this.cmbClass_SelectionChangeCommitted);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(27, 3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(32, 13);
            this.label8.TabIndex = 146;
            this.label8.Text = "Class";
            // 
            // grdRecieptList
            // 
            this.grdRecieptList.AllowUserToAddRows = false;
            this.grdRecieptList.AllowUserToDeleteRows = false;
            this.grdRecieptList.AllowUserToResizeColumns = false;
            this.grdRecieptList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdRecieptList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdRecieptList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.grdRecieptList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdRecieptList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grdRecieptList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdRecieptList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.dataGridViewTextBoxColumn15,
            this.dataGridViewTextBoxColumn16,
            this.Paid});
            this.grdRecieptList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(147)))), ((int)(((byte)(207)))));
            this.grdRecieptList.Location = new System.Drawing.Point(0, 27);
            this.grdRecieptList.MultiSelect = false;
            this.grdRecieptList.Name = "grdRecieptList";
            this.grdRecieptList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdRecieptList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.grdRecieptList.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.grdRecieptList.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.grdRecieptList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdRecieptList.Size = new System.Drawing.Size(782, 351);
            this.grdRecieptList.TabIndex = 135;
            this.grdRecieptList.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grdRecieptList_CellPainting);
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.HeaderText = "Class";
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.Width = 40;
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.HeaderText = "Section";
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            this.dataGridViewTextBoxColumn14.Width = 50;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "Reciept No.";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Width = 90;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.HeaderText = "IssueDate";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Width = 70;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.HeaderText = "Student";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.Width = 120;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.HeaderText = "Father";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.HeaderText = "Roll No.";
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            this.dataGridViewTextBoxColumn15.Width = 70;
            // 
            // dataGridViewTextBoxColumn16
            // 
            this.dataGridViewTextBoxColumn16.HeaderText = "Total Amount";
            this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            this.dataGridViewTextBoxColumn16.Width = 120;
            // 
            // Paid
            // 
            this.Paid.HeaderText = "Paid";
            this.Paid.Name = "Paid";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackgroundImage = global::EdoftExpress.Properties.Resources.Refresh;
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.Location = new System.Drawing.Point(781, 159);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(30, 23);
            this.btnRefresh.TabIndex = 183;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // frmManageFeesCollectionHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.cmbInstituteH);
            this.Controls.Add(this.label41);
            this.Controls.Add(this.label42);
            this.Controls.Add(this.cmbBranchH);
            this.Controls.Add(this.picLine);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.panRecieptList);
            this.Name = "frmManageFeesCollectionHistory";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmManageFeesCollectionHistory_Load);
            this.Controls.SetChildIndex(this.panRecieptList, 0);
            this.Controls.SetChildIndex(this.lblHistory, 0);
            this.Controls.SetChildIndex(this.picLine, 0);
            this.Controls.SetChildIndex(this.cmbBranchH, 0);
            this.Controls.SetChildIndex(this.label42, 0);
            this.Controls.SetChildIndex(this.label41, 0);
            this.Controls.SetChildIndex(this.cmbInstituteH, 0);
            this.Controls.SetChildIndex(this.toolStrip1, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.btnRefresh, 0);
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.panRecieptList.ResumeLayout(false);
            this.panRecieptList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdRecieptList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ComboBox cmbInstituteH;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.ComboBox cmbBranchH;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.Panel panRecieptList;
        private System.Windows.Forms.CheckBox chkDate;
        private System.Windows.Forms.CheckBox chkClassSec;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Label from;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.DataGridView grdRecieptList;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private System.Windows.Forms.DataGridViewTextBoxColumn Paid;



    }
}
