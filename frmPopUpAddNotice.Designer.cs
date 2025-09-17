namespace EdoftExpress
{
    partial class frmPopUpAddNotice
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
            this.lblNotice = new System.Windows.Forms.Label();
            this.txtNotice = new System.Windows.Forms.TextBox();
            this.lblAdd = new System.Windows.Forms.LinkLabel();
            this.lblCancel = new System.Windows.Forms.LinkLabel();
            this.picManageTimetable = new System.Windows.Forms.PictureBox();
            this.lblEdit = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.picManageTimetable)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNotice
            // 
            this.lblNotice.AutoSize = true;
            this.lblNotice.Location = new System.Drawing.Point(12, 35);
            this.lblNotice.Name = "lblNotice";
            this.lblNotice.Size = new System.Drawing.Size(38, 13);
            this.lblNotice.TabIndex = 42;
            this.lblNotice.Text = "Notice";
            // 
            // txtNotice
            // 
            this.txtNotice.Location = new System.Drawing.Point(57, 35);
            this.txtNotice.Name = "txtNotice";
            this.txtNotice.Size = new System.Drawing.Size(206, 20);
            this.txtNotice.TabIndex = 43;
            // 
            // lblAdd
            // 
            this.lblAdd.AutoSize = true;
            this.lblAdd.Location = new System.Drawing.Point(237, 59);
            this.lblAdd.Name = "lblAdd";
            this.lblAdd.Size = new System.Drawing.Size(26, 13);
            this.lblAdd.TabIndex = 44;
            this.lblAdd.TabStop = true;
            this.lblAdd.Text = "Add";
            this.lblAdd.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblAdd_LinkClicked);
            // 
            // lblCancel
            // 
            this.lblCancel.AutoSize = true;
            this.lblCancel.Location = new System.Drawing.Point(155, 59);
            this.lblCancel.Name = "lblCancel";
            this.lblCancel.Size = new System.Drawing.Size(40, 13);
            this.lblCancel.TabIndex = 45;
            this.lblCancel.TabStop = true;
            this.lblCancel.Text = "Cancel";
            this.lblCancel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblCancel_LinkClicked);
            // 
            // picManageTimetable
            // 
            this.picManageTimetable.BackgroundImage = global::EdoftExpress.Properties.Resources.bar2;
            this.picManageTimetable.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picManageTimetable.Dock = System.Windows.Forms.DockStyle.Top;
            this.picManageTimetable.Location = new System.Drawing.Point(0, 0);
            this.picManageTimetable.Name = "picManageTimetable";
            this.picManageTimetable.Size = new System.Drawing.Size(283, 19);
            this.picManageTimetable.TabIndex = 41;
            this.picManageTimetable.TabStop = false;
            // 
            // lblEdit
            // 
            this.lblEdit.AutoSize = true;
            this.lblEdit.Location = new System.Drawing.Point(212, 59);
            this.lblEdit.Name = "lblEdit";
            this.lblEdit.Size = new System.Drawing.Size(25, 13);
            this.lblEdit.TabIndex = 46;
            this.lblEdit.TabStop = true;
            this.lblEdit.Text = "Edit";
            this.lblEdit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblEdit_LinkClicked);
            // 
            // frmPopUpAddNotice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(283, 80);
            this.ControlBox = false;
            this.Controls.Add(this.lblEdit);
            this.Controls.Add(this.lblCancel);
            this.Controls.Add(this.lblAdd);
            this.Controls.Add(this.txtNotice);
            this.Controls.Add(this.lblNotice);
            this.Controls.Add(this.picManageTimetable);
            this.Name = "frmPopUpAddNotice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add New Notice";
            this.Load += new System.EventHandler(this.frmPopUpAddNotice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picManageTimetable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picManageTimetable;
        private System.Windows.Forms.Label lblNotice;
        private System.Windows.Forms.TextBox txtNotice;
        private System.Windows.Forms.LinkLabel lblAdd;
        private System.Windows.Forms.LinkLabel lblCancel;
        private System.Windows.Forms.LinkLabel lblEdit;
    }
}