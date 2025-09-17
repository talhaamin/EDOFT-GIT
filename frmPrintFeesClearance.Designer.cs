namespace EdoftExpress
{
    partial class frmPrintFeesClearance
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
            this.rptv = new Microsoft.Reporting.WinForms.ReportViewer();
            this.dtpkDueDate = new System.Windows.Forms.DateTimePicker();
            this.dtpkIssueDate = new System.Windows.Forms.DateTimePicker();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.btnDone = new System.Windows.Forms.Button();
            this.lblComments = new System.Windows.Forms.Label();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // rptv
            // 
            this.rptv.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rptv.Location = new System.Drawing.Point(0, 145);
            this.rptv.Name = "rptv";
            this.rptv.Size = new System.Drawing.Size(899, 409);
            this.rptv.TabIndex = 6;
            // 
            // dtpkDueDate
            // 
            this.dtpkDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkDueDate.Location = new System.Drawing.Point(221, 100);
            this.dtpkDueDate.Name = "dtpkDueDate";
            this.dtpkDueDate.Size = new System.Drawing.Size(85, 20);
            this.dtpkDueDate.TabIndex = 7;
            // 
            // dtpkIssueDate
            // 
            this.dtpkIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpkIssueDate.Location = new System.Drawing.Point(66, 100);
            this.dtpkIssueDate.Name = "dtpkIssueDate";
            this.dtpkIssueDate.Size = new System.Drawing.Size(85, 20);
            this.dtpkIssueDate.TabIndex = 8;
            // 
            // lblIssueDate
            // 
            this.lblIssueDate.AutoSize = true;
            this.lblIssueDate.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueDate.Location = new System.Drawing.Point(2, 100);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(58, 13);
            this.lblIssueDate.TabIndex = 9;
            this.lblIssueDate.Text = "Issue Date";
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.BackColor = System.Drawing.Color.Transparent;
            this.lblDueDate.Location = new System.Drawing.Point(157, 100);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(53, 13);
            this.lblDueDate.TabIndex = 10;
            this.lblDueDate.Text = "Due Date";
            // 
            // btnDone
            // 
            this.btnDone.BackgroundImage = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.btnDone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDone.Location = new System.Drawing.Point(723, 100);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(52, 39);
            this.btnDone.TabIndex = 11;
            this.btnDone.Text = "Refresh";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // lblComments
            // 
            this.lblComments.AutoSize = true;
            this.lblComments.BackColor = System.Drawing.Color.Transparent;
            this.lblComments.Location = new System.Drawing.Point(321, 100);
            this.lblComments.Name = "lblComments";
            this.lblComments.Size = new System.Drawing.Size(56, 13);
            this.lblComments.TabIndex = 12;
            this.lblComments.Text = "Comments";
            // 
            // txtComments
            // 
            this.txtComments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(252)))));
            this.txtComments.Location = new System.Drawing.Point(383, 100);
            this.txtComments.MaxLength = 50;
            this.txtComments.Multiline = true;
            this.txtComments.Name = "txtComments";
            this.txtComments.Size = new System.Drawing.Size(334, 39);
            this.txtComments.TabIndex = 13;
            // 
            // frmPrintFeesClearance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.txtComments);
            this.Controls.Add(this.lblComments);
            this.Controls.Add(this.btnDone);
            this.Controls.Add(this.lblDueDate);
            this.Controls.Add(this.lblIssueDate);
            this.Controls.Add(this.dtpkIssueDate);
            this.Controls.Add(this.dtpkDueDate);
            this.Controls.Add(this.rptv);
            this.Name = "frmPrintFeesClearance";
            this.Load += new System.EventHandler(this.frmPrintFeesClearance_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPrintFeesClearance_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.rptv, 0);
            this.Controls.SetChildIndex(this.dtpkDueDate, 0);
            this.Controls.SetChildIndex(this.dtpkIssueDate, 0);
            this.Controls.SetChildIndex(this.lblIssueDate, 0);
            this.Controls.SetChildIndex(this.lblDueDate, 0);
            this.Controls.SetChildIndex(this.btnDone, 0);
            this.Controls.SetChildIndex(this.lblComments, 0);
            this.Controls.SetChildIndex(this.txtComments, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptv;
        private System.Windows.Forms.DateTimePicker dtpkDueDate;
        private System.Windows.Forms.DateTimePicker dtpkIssueDate;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Label lblComments;
        private System.Windows.Forms.TextBox txtComments;
    }
}
