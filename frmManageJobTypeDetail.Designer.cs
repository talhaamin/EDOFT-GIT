namespace EdoftExpress
{
    partial class frmManageJobTypeDetail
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
            this.tbcJobType = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.btnAddJobType = new System.Windows.Forms.Button();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHJobType = new System.Windows.Forms.Label();
            this.txtJobType = new System.Windows.Forms.TextBox();
            this.lblJobType = new System.Windows.Forms.Label();
            this.tbcJobType.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcJobType
            // 
            this.tbcJobType.Controls.Add(this.tbpGeneral);
            this.tbcJobType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcJobType.Location = new System.Drawing.Point(0, 119);
            this.tbcJobType.Name = "tbcJobType";
            this.tbcJobType.SelectedIndex = 0;
            this.tbcJobType.Size = new System.Drawing.Size(899, 435);
            this.tbcJobType.TabIndex = 7;
            this.tbcJobType.TabStop = false;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.Controls.Add(this.btnAddJobType);
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHJobType);
            this.tbpGeneral.Controls.Add(this.txtJobType);
            this.tbpGeneral.Controls.Add(this.lblJobType);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGeneral.Size = new System.Drawing.Size(891, 409);
            this.tbpGeneral.TabIndex = 0;
            this.tbpGeneral.Text = "General";
            // 
            // btnAddJobType
            // 
            this.btnAddJobType.Location = new System.Drawing.Point(398, 42);
            this.btnAddJobType.Name = "btnAddJobType";
            this.btnAddJobType.Size = new System.Drawing.Size(75, 20);
            this.btnAddJobType.TabIndex = 1;
            this.btnAddJobType.Text = "Add";
            this.btnAddJobType.UseVisualStyleBackColor = true;
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(70, 27);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(737, 2);
            this.picLine.TabIndex = 20;
            this.picLine.TabStop = false;
            // 
            // lblHJobType
            // 
            this.lblHJobType.AutoSize = true;
            this.lblHJobType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHJobType.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHJobType.Location = new System.Drawing.Point(0, 18);
            this.lblHJobType.Name = "lblHJobType";
            this.lblHJobType.Size = new System.Drawing.Size(74, 16);
            this.lblHJobType.TabIndex = 19;
            this.lblHJobType.Text = "Job Type";
            // 
            // txtJobType
            // 
            this.txtJobType.Location = new System.Drawing.Point(153, 42);
            this.txtJobType.Name = "txtJobType";
            this.txtJobType.Size = new System.Drawing.Size(241, 20);
            this.txtJobType.TabIndex = 0;
            // 
            // lblJobType
            // 
            this.lblJobType.AutoSize = true;
            this.lblJobType.Location = new System.Drawing.Point(13, 46);
            this.lblJobType.Name = "lblJobType";
            this.lblJobType.Size = new System.Drawing.Size(58, 13);
            this.lblJobType.TabIndex = 18;
            this.lblJobType.Text = "Job Type *";
            // 
            // frmManageJobTypeDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.tbcJobType);
            this.Name = "frmManageJobTypeDetail";
            this.Text = "Manage Job Type";
            this.Load += new System.EventHandler(this.frmManageJobTypeDetail_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageJobTypeDetail_FormClosing);
            this.Controls.SetChildIndex(this.tbcJobType, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.tbcJobType.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcJobType;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.Button btnAddJobType;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHJobType;
        private System.Windows.Forms.TextBox txtJobType;
        private System.Windows.Forms.Label lblJobType;
    }
}
