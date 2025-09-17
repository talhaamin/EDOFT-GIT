namespace EdoftExpress
{
    partial class frmUserDashBoard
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
            this.btnDashUserRights = new System.Windows.Forms.Button();
            this.btnDashUserGroup = new System.Windows.Forms.Button();
            this.btnDashUser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // btnDashUserRights
            // 
            this.btnDashUserRights.BackColor = System.Drawing.Color.Transparent;
            this.btnDashUserRights.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnDashUserRights.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDashUserRights.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashUserRights.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashUserRights.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashUserRights.ForeColor = System.Drawing.Color.Black;
            this.btnDashUserRights.Location = new System.Drawing.Point(197, 295);
            this.btnDashUserRights.Name = "btnDashUserRights";
            this.btnDashUserRights.Size = new System.Drawing.Size(127, 93);
            this.btnDashUserRights.TabIndex = 19;
            this.btnDashUserRights.Text = "User Rights";
            this.btnDashUserRights.UseVisualStyleBackColor = false;
            this.btnDashUserRights.MouseLeave += new System.EventHandler(this.btnDashUserRights_MouseLeave);
            this.btnDashUserRights.Click += new System.EventHandler(this.btnDashUserRights_Click);
            this.btnDashUserRights.MouseEnter += new System.EventHandler(this.btnDashUserRights_MouseEnter);
            // 
            // btnDashUserGroup
            // 
            this.btnDashUserGroup.BackColor = System.Drawing.Color.Transparent;
            this.btnDashUserGroup.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnDashUserGroup.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDashUserGroup.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashUserGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashUserGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashUserGroup.ForeColor = System.Drawing.Color.Black;
            this.btnDashUserGroup.Location = new System.Drawing.Point(343, 398);
            this.btnDashUserGroup.Name = "btnDashUserGroup";
            this.btnDashUserGroup.Size = new System.Drawing.Size(127, 93);
            this.btnDashUserGroup.TabIndex = 18;
            this.btnDashUserGroup.Text = "User Group";
            this.btnDashUserGroup.UseVisualStyleBackColor = false;
            this.btnDashUserGroup.MouseLeave += new System.EventHandler(this.btnDashUserGroup_MouseLeave);
            this.btnDashUserGroup.Click += new System.EventHandler(this.btnDashUserGroup_Click);
            this.btnDashUserGroup.MouseEnter += new System.EventHandler(this.btnDashUserGroup_MouseEnter);
            // 
            // btnDashUser
            // 
            this.btnDashUser.BackColor = System.Drawing.Color.Transparent;
            this.btnDashUser.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnDashUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDashUser.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashUser.ForeColor = System.Drawing.Color.Black;
            this.btnDashUser.Location = new System.Drawing.Point(343, 193);
            this.btnDashUser.Name = "btnDashUser";
            this.btnDashUser.Size = new System.Drawing.Size(127, 93);
            this.btnDashUser.TabIndex = 17;
            this.btnDashUser.Text = "User";
            this.btnDashUser.UseVisualStyleBackColor = false;
            this.btnDashUser.MouseLeave += new System.EventHandler(this.btnDashUser_MouseLeave);
            this.btnDashUser.Click += new System.EventHandler(this.btnDashUser_Click);
            this.btnDashUser.MouseEnter += new System.EventHandler(this.btnDashUser_MouseEnter);
            // 
            // frmUserDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(989, 698);
            this.Controls.Add(this.btnDashUserRights);
            this.Controls.Add(this.btnDashUserGroup);
            this.Controls.Add(this.btnDashUser);
            this.Name = "frmUserDashBoard";
            this.Text = "Manage User";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmUserDashBoard_Load);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.btnDashUser, 0);
            this.Controls.SetChildIndex(this.btnDashUserGroup, 0);
            this.Controls.SetChildIndex(this.btnDashUserRights, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDashUserRights;
        private System.Windows.Forms.Button btnDashUserGroup;
        private System.Windows.Forms.Button btnDashUser;
    }
}
