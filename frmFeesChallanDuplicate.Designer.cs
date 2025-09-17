namespace EdoftExpress
{
    partial class frmFeesChallanDuplicate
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
            this.rptvFeesChallanDuplicate = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // rptvFeesChallanDuplicate
            // 
            this.rptvFeesChallanDuplicate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptvFeesChallanDuplicate.Location = new System.Drawing.Point(0, 0);
            this.rptvFeesChallanDuplicate.Name = "rptvFeesChallanDuplicate";
            this.rptvFeesChallanDuplicate.Size = new System.Drawing.Size(899, 554);
            this.rptvFeesChallanDuplicate.TabIndex = 6;
            // 
            // frmFeesChallanDuplicate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.rptvFeesChallanDuplicate);
            this.Name = "frmFeesChallanDuplicate";
            this.Load += new System.EventHandler(this.frmFeesChallanDuplicate_Load);
            this.Controls.SetChildIndex(this.rptvFeesChallanDuplicate, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptvFeesChallanDuplicate;
    }
}
