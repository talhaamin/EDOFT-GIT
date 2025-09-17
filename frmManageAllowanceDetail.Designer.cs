namespace EdoftExpress
{
    partial class frmManageAllowanceDetail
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
            this.btnAllowanceTypeDesc = new System.Windows.Forms.Button();
            this.txtAllowanceTypeDesc = new System.Windows.Forms.TextBox();
            this.lblAllowanceTypeDesc = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            this.tabControl1.TabIndex = 4;
            this.tabControl1.TabStop = false;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.btnAllowanceTypeDesc);
            this.tabPage1.Controls.Add(this.txtAllowanceTypeDesc);
            this.tabPage1.Controls.Add(this.lblAllowanceTypeDesc);
            this.tabPage1.Controls.Add(this.pictureBox1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(891, 409);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "General";
            // 
            // btnAllowanceTypeDesc
            // 
            this.btnAllowanceTypeDesc.Location = new System.Drawing.Point(400, 46);
            this.btnAllowanceTypeDesc.Name = "btnAllowanceTypeDesc";
            this.btnAllowanceTypeDesc.Size = new System.Drawing.Size(75, 20);
            this.btnAllowanceTypeDesc.TabIndex = 2;
            this.btnAllowanceTypeDesc.Text = "Add";
            this.btnAllowanceTypeDesc.UseVisualStyleBackColor = true;
            // 
            // txtAllowanceTypeDesc
            // 
            this.txtAllowanceTypeDesc.Location = new System.Drawing.Point(156, 46);
            this.txtAllowanceTypeDesc.Name = "txtAllowanceTypeDesc";
            this.txtAllowanceTypeDesc.Size = new System.Drawing.Size(241, 20);
            this.txtAllowanceTypeDesc.TabIndex = 1;
            // 
            // lblAllowanceTypeDesc
            // 
            this.lblAllowanceTypeDesc.AutoSize = true;
            this.lblAllowanceTypeDesc.Location = new System.Drawing.Point(16, 50);
            this.lblAllowanceTypeDesc.Name = "lblAllowanceTypeDesc";
            this.lblAllowanceTypeDesc.Size = new System.Drawing.Size(67, 13);
            this.lblAllowanceTypeDesc.TabIndex = 2;
            this.lblAllowanceTypeDesc.Text = "Description *";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(116, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(703, 2);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.Desktop;
            this.label1.Location = new System.Drawing.Point(0, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Allowance Type";
            // 
            // frmManageAllowanceDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmManageAllowanceDetail";
            this.Text = "Manage Allowance Type";
            this.Load += new System.EventHandler(this.frmManageAllowanceDetail_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageAllowanceDetail_FormClosing);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tabControl1, 0);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox txtAllowanceTypeDesc;
        private System.Windows.Forms.Label lblAllowanceTypeDesc;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAllowanceTypeDesc;
    }
}
