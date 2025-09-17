namespace EdoftExpress
{
    partial class frmPrintLetter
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
            this.rptViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.btnPrintList = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // rptViewer
            // 
            this.rptViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rptViewer.Location = new System.Drawing.Point(0, 94);
            this.rptViewer.Name = "rptViewer";
            this.rptViewer.Size = new System.Drawing.Size(899, 460);
            this.rptViewer.TabIndex = 6;
            // 
            // btnPrintList
            // 
            this.btnPrintList.BackColor = System.Drawing.Color.Transparent;
            this.btnPrintList.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.btnPrintList.FlatAppearance.BorderSize = 0;
            this.btnPrintList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintList.Location = new System.Drawing.Point(662, 96);
            this.btnPrintList.Name = "btnPrintList";
            this.btnPrintList.Size = new System.Drawing.Size(116, 23);
            this.btnPrintList.TabIndex = 7;
            this.btnPrintList.Text = "Print Addresses";
            this.btnPrintList.UseVisualStyleBackColor = false;
            this.btnPrintList.Click += new System.EventHandler(this.btnPrintList_Click);
            // 
            // frmPrintLetter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.btnPrintList);
            this.Controls.Add(this.rptViewer);
            this.Name = "frmPrintLetter";
            this.Text = "Print Letter";
            this.Load += new System.EventHandler(this.frmPrintLetter_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmPrintLetter_FormClosed);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.rptViewer, 0);
            this.Controls.SetChildIndex(this.btnPrintList, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptViewer;
        private System.Windows.Forms.Button btnPrintList;
    }
}
