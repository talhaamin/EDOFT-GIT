namespace EdoftExpress
{
    partial class frmManageUserGroupDetail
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblUserGroupDescription = new System.Windows.Forms.Label();
            this.txtGroupName = new System.Windows.Forms.TextBox();
            this.lblUserGroupName = new System.Windows.Forms.Label();
            this.picHUsergroup = new System.Windows.Forms.PictureBox();
            this.lblHUsergroup = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHUsergroup)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 119);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(899, 435);
            this.tabControl1.TabIndex = 5;
            this.tabControl1.TabStop = false;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.txtDescription);
            this.tabPage1.Controls.Add(this.lblUserGroupDescription);
            this.tabPage1.Controls.Add(this.txtGroupName);
            this.tabPage1.Controls.Add(this.lblUserGroupName);
            this.tabPage1.Controls.Add(this.picHUsergroup);
            this.tabPage1.Controls.Add(this.lblHUsergroup);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(891, 409);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "General";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(156, 69);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(241, 20);
            this.txtDescription.TabIndex = 2;
            // 
            // lblUserGroupDescription
            // 
            this.lblUserGroupDescription.AutoSize = true;
            this.lblUserGroupDescription.Location = new System.Drawing.Point(16, 73);
            this.lblUserGroupDescription.Name = "lblUserGroupDescription";
            this.lblUserGroupDescription.Size = new System.Drawing.Size(60, 13);
            this.lblUserGroupDescription.TabIndex = 7;
            this.lblUserGroupDescription.Text = "Description";
            // 
            // txtGroupName
            // 
            this.txtGroupName.Location = new System.Drawing.Point(156, 46);
            this.txtGroupName.Name = "txtGroupName";
            this.txtGroupName.Size = new System.Drawing.Size(241, 20);
            this.txtGroupName.TabIndex = 1;
            // 
            // lblUserGroupName
            // 
            this.lblUserGroupName.AutoSize = true;
            this.lblUserGroupName.Location = new System.Drawing.Point(16, 50);
            this.lblUserGroupName.Name = "lblUserGroupName";
            this.lblUserGroupName.Size = new System.Drawing.Size(74, 13);
            this.lblUserGroupName.TabIndex = 4;
            this.lblUserGroupName.Text = "Group Name *";
            // 
            // picHUsergroup
            // 
            this.picHUsergroup.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picHUsergroup.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picHUsergroup.Location = new System.Drawing.Point(88, 28);
            this.picHUsergroup.Name = "picHUsergroup";
            this.picHUsergroup.Size = new System.Drawing.Size(731, 2);
            this.picHUsergroup.TabIndex = 1;
            this.picHUsergroup.TabStop = false;
            // 
            // lblHUsergroup
            // 
            this.lblHUsergroup.AutoSize = true;
            this.lblHUsergroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHUsergroup.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHUsergroup.Location = new System.Drawing.Point(0, 18);
            this.lblHUsergroup.Name = "lblHUsergroup";
            this.lblHUsergroup.Size = new System.Drawing.Size(87, 16);
            this.lblHUsergroup.TabIndex = 0;
            this.lblHUsergroup.Text = "User Group";
            // 
            // frmManageUserGroupDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmManageUserGroupDetail";
            this.Text = "Manage User Group";
            this.Load += new System.EventHandler(this.frmManageUserGroupDetail_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageUserGroupDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tabControl1, 0);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHUsergroup)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox txtGroupName;
        private System.Windows.Forms.Label lblUserGroupName;
        private System.Windows.Forms.PictureBox picHUsergroup;
        private System.Windows.Forms.Label lblHUsergroup;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblUserGroupDescription;
    }
}
