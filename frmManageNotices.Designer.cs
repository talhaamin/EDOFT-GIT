namespace EdoftExpress
{
    partial class frmManageNotices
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
            this.tbpManageWeekend = new System.Windows.Forms.TabControl();
            this.tbpFees = new System.Windows.Forms.TabPage();
            this.tbpManageWeekend.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.Text = "Notices";
            // 
            // tbpManageWeekend
            // 
            this.tbpManageWeekend.Controls.Add(this.tbpFees);
            this.tbpManageWeekend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbpManageWeekend.Location = new System.Drawing.Point(0, 94);
            this.tbpManageWeekend.Name = "tbpManageWeekend";
            this.tbpManageWeekend.SelectedIndex = 0;
            this.tbpManageWeekend.Size = new System.Drawing.Size(899, 460);
            this.tbpManageWeekend.TabIndex = 6;
            // 
            // tbpFees
            // 
            this.tbpFees.BackColor = System.Drawing.Color.White;
            this.tbpFees.Location = new System.Drawing.Point(4, 22);
            this.tbpFees.Name = "tbpFees";
            this.tbpFees.Padding = new System.Windows.Forms.Padding(3);
            this.tbpFees.Size = new System.Drawing.Size(891, 434);
            this.tbpFees.TabIndex = 1;
            this.tbpFees.Text = "Notice";
            // 
            // frmManageNotices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tbpManageWeekend);
            this.Name = "frmManageNotices";
            this.Text = "Manage Notices";
            this.Load += new System.EventHandler(this.frmManageNotices_Load);
            this.Controls.SetChildIndex(this.tbpManageWeekend, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.tbpManageWeekend.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbpManageWeekend;
        private System.Windows.Forms.TabPage tbpFees;
    }
}
