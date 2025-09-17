namespace EdoftExpress
{
    partial class frmPrintFeeVoucher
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
            this.rptViewerFeesChallan = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // rptViewerFeesChallan
            // 
            this.rptViewerFeesChallan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptViewerFeesChallan.Location = new System.Drawing.Point(0, 94);
            this.rptViewerFeesChallan.Name = "rptViewerFeesChallan";
            this.rptViewerFeesChallan.Size = new System.Drawing.Size(899, 460);
            this.rptViewerFeesChallan.TabIndex = 6;
            // 
            // frmPrintFeeVoucher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.rptViewerFeesChallan);
            this.MaximizeBox = false;
            this.Name = "frmPrintFeeVoucher";
            this.Load += new System.EventHandler(this.frmPrintFeeVoucher_Load);
            this.Controls.SetChildIndex(this.rptViewerFeesChallan, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptViewerFeesChallan;
    }
}
