namespace EdoftExpress
{
    partial class frmManageGradeDetail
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
            this.tbcGrade = new System.Windows.Forms.TabControl();
            this.tbpGeneral = new System.Windows.Forms.TabPage();
            this.picLine = new System.Windows.Forms.PictureBox();
            this.lblHGrade = new System.Windows.Forms.Label();
            this.txtPh1 = new System.Windows.Forms.TextBox();
            this.txtFax = new System.Windows.Forms.TextBox();
            this.txtLower = new System.Windows.Forms.TextBox();
            this.txtGrade = new System.Windows.Forms.TextBox();
            this.lblGradePoint = new System.Windows.Forms.Label();
            this.lblUpper = new System.Windows.Forms.Label();
            this.lblLower = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.tbcGrade.SuspendLayout();
            this.tbpGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // tbcGrade
            // 
            this.tbcGrade.Controls.Add(this.tbpGeneral);
            this.tbcGrade.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tbcGrade.Location = new System.Drawing.Point(0, 119);
            this.tbcGrade.Name = "tbcGrade";
            this.tbcGrade.SelectedIndex = 0;
            this.tbcGrade.Size = new System.Drawing.Size(933, 473);
            this.tbcGrade.TabIndex = 7;
            // 
            // tbpGeneral
            // 
            this.tbpGeneral.BackColor = System.Drawing.Color.White;
            this.tbpGeneral.Controls.Add(this.picLine);
            this.tbpGeneral.Controls.Add(this.lblHGrade);
            this.tbpGeneral.Controls.Add(this.txtPh1);
            this.tbpGeneral.Controls.Add(this.txtFax);
            this.tbpGeneral.Controls.Add(this.txtLower);
            this.tbpGeneral.Controls.Add(this.txtGrade);
            this.tbpGeneral.Controls.Add(this.lblGradePoint);
            this.tbpGeneral.Controls.Add(this.lblUpper);
            this.tbpGeneral.Controls.Add(this.lblLower);
            this.tbpGeneral.Controls.Add(this.lblGrade);
            this.tbpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tbpGeneral.Name = "tbpGeneral";
            this.tbpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tbpGeneral.Size = new System.Drawing.Size(925, 447);
            this.tbpGeneral.TabIndex = 1;
            this.tbpGeneral.Text = "General";
            // 
            // picLine
            // 
            this.picLine.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.picLine.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLine.Location = new System.Drawing.Point(152, 25);
            this.picLine.Name = "picLine";
            this.picLine.Size = new System.Drawing.Size(670, 2);
            this.picLine.TabIndex = 39;
            this.picLine.TabStop = false;
            // 
            // lblHGrade
            // 
            this.lblHGrade.AutoSize = true;
            this.lblHGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHGrade.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblHGrade.Location = new System.Drawing.Point(0, 18);
            this.lblHGrade.Name = "lblHGrade";
            this.lblHGrade.Size = new System.Drawing.Size(141, 16);
            this.lblHGrade.TabIndex = 38;
            this.lblHGrade.Text = "Grade\'s Particulars";
            // 
            // txtPh1
            // 
            this.txtPh1.Location = new System.Drawing.Point(156, 116);
            this.txtPh1.Name = "txtPh1";
            this.txtPh1.Size = new System.Drawing.Size(241, 20);
            this.txtPh1.TabIndex = 4;
            // 
            // txtFax
            // 
            this.txtFax.Location = new System.Drawing.Point(156, 93);
            this.txtFax.Name = "txtFax";
            this.txtFax.Size = new System.Drawing.Size(241, 20);
            this.txtFax.TabIndex = 3;
            // 
            // txtLower
            // 
            this.txtLower.Location = new System.Drawing.Point(156, 70);
            this.txtLower.Name = "txtLower";
            this.txtLower.Size = new System.Drawing.Size(241, 20);
            this.txtLower.TabIndex = 2;
            // 
            // txtGrade
            // 
            this.txtGrade.Location = new System.Drawing.Point(156, 46);
            this.txtGrade.Name = "txtGrade";
            this.txtGrade.Size = new System.Drawing.Size(241, 20);
            this.txtGrade.TabIndex = 0;
            // 
            // lblGradePoint
            // 
            this.lblGradePoint.AutoSize = true;
            this.lblGradePoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblGradePoint.ForeColor = System.Drawing.Color.Black;
            this.lblGradePoint.Location = new System.Drawing.Point(16, 120);
            this.lblGradePoint.Name = "lblGradePoint";
            this.lblGradePoint.Size = new System.Drawing.Size(63, 13);
            this.lblGradePoint.TabIndex = 33;
            this.lblGradePoint.Text = "Grade Point";
            // 
            // lblUpper
            // 
            this.lblUpper.AutoSize = true;
            this.lblUpper.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblUpper.ForeColor = System.Drawing.Color.Black;
            this.lblUpper.Location = new System.Drawing.Point(16, 97);
            this.lblUpper.Name = "lblUpper";
            this.lblUpper.Size = new System.Drawing.Size(36, 13);
            this.lblUpper.TabIndex = 30;
            this.lblUpper.Text = "Upper";
            // 
            // lblLower
            // 
            this.lblLower.AutoSize = true;
            this.lblLower.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblLower.ForeColor = System.Drawing.Color.Black;
            this.lblLower.Location = new System.Drawing.Point(16, 74);
            this.lblLower.Name = "lblLower";
            this.lblLower.Size = new System.Drawing.Size(36, 13);
            this.lblLower.TabIndex = 28;
            this.lblLower.Text = "Lower";
            // 
            // lblGrade
            // 
            this.lblGrade.AutoSize = true;
            this.lblGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblGrade.ForeColor = System.Drawing.Color.Black;
            this.lblGrade.Location = new System.Drawing.Point(16, 50);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(43, 13);
            this.lblGrade.TabIndex = 22;
            this.lblGrade.Text = "Grade *";
            // 
            // frmManageGradeDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(950, 580);
            this.Controls.Add(this.tbcGrade);
            this.Name = "frmManageGradeDetail";
            this.Load += new System.EventHandler(this.frmManageGradeDetail_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageGradeDetail_FormClosing);
            this.Controls.SetChildIndex(this.tbcGrade, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.tbcGrade.ResumeLayout(false);
            this.tbpGeneral.ResumeLayout(false);
            this.tbpGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcGrade;
        private System.Windows.Forms.TabPage tbpGeneral;
        private System.Windows.Forms.PictureBox picLine;
        private System.Windows.Forms.Label lblHGrade;
        private System.Windows.Forms.TextBox txtPh1;
        private System.Windows.Forms.TextBox txtFax;
        private System.Windows.Forms.TextBox txtLower;
        private System.Windows.Forms.TextBox txtGrade;
        private System.Windows.Forms.Label lblGradePoint;
        private System.Windows.Forms.Label lblUpper;
        private System.Windows.Forms.Label lblLower;
        private System.Windows.Forms.Label lblGrade;

    }
}
