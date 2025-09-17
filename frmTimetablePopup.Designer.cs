namespace EdoftExpress
{
    partial class frmTimetablePopup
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
            this.components = new System.ComponentModel.Container();
            this.tlpT = new System.Windows.Forms.ToolTip(this.components);
            this.contextMenuStripT = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SuspendLayout();
            // 
            // contextMenuStripT
            // 
            this.contextMenuStripT.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBase;
            this.contextMenuStripT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.contextMenuStripT.Name = "contextMenuStripT";
            this.contextMenuStripT.Size = new System.Drawing.Size(153, 26);
            this.contextMenuStripT.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStripT_Opening);
            // 
            // frmTimetablePopup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(840, 439);
            this.Name = "frmTimetablePopup";
            this.Text = "Timetable";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTimetablePopup_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ToolTip tlpT;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripT;


    }
}