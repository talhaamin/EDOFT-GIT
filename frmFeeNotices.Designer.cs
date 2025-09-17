namespace EdoftExpress
{
    partial class frmFeeNotices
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFeeNotices));
            this.tbcNotices = new System.Windows.Forms.TabControl();
            this.tbpNotice1 = new System.Windows.Forms.TabPage();
            this.spltNotice = new System.Windows.Forms.SplitContainer();
            this.tlpNotice1 = new System.Windows.Forms.ToolStrip();
            this.btnOpen = new System.Windows.Forms.ToolStripButton();
            this.btnSaveFile = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnPageSetup = new System.Windows.Forms.ToolStripButton();
            this.btnPrintPreview = new System.Windows.Forms.ToolStripButton();
            this.btnPrint = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnFont = new System.Windows.Forms.ToolStripButton();
            this.pic = new System.Windows.Forms.PictureBox();
            this.lblFeesNotice = new System.Windows.Forms.Label();
            this.richTextBoxPrintCtrl1 = new RichTextBoxPrintCtrl.RichTextBoxPrintCtrl();
            this.tlpNotice = new System.Windows.Forms.ToolTip(this.components);
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.pageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.tbcNotices.SuspendLayout();
            this.tbpNotice1.SuspendLayout();
            this.spltNotice.Panel1.SuspendLayout();
            this.spltNotice.Panel2.SuspendLayout();
            this.spltNotice.SuspendLayout();
            this.tlpNotice1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.Text = "Notices";
            // 
            // tbcNotices
            // 
            this.tbcNotices.Controls.Add(this.tbpNotice1);
            this.tbcNotices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcNotices.Location = new System.Drawing.Point(0, 94);
            this.tbcNotices.Name = "tbcNotices";
            this.tbcNotices.SelectedIndex = 0;
            this.tbcNotices.Size = new System.Drawing.Size(899, 503);
            this.tbcNotices.TabIndex = 7;
            // 
            // tbpNotice1
            // 
            this.tbpNotice1.BackColor = System.Drawing.Color.White;
            this.tbpNotice1.Controls.Add(this.spltNotice);
            this.tbpNotice1.Location = new System.Drawing.Point(4, 22);
            this.tbpNotice1.Name = "tbpNotice1";
            this.tbpNotice1.Padding = new System.Windows.Forms.Padding(3);
            this.tbpNotice1.Size = new System.Drawing.Size(891, 477);
            this.tbpNotice1.TabIndex = 2;
            this.tbpNotice1.Text = "Notice";
            // 
            // spltNotice
            // 
            this.spltNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spltNotice.Location = new System.Drawing.Point(3, 3);
            this.spltNotice.Name = "spltNotice";
            this.spltNotice.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // spltNotice.Panel1
            // 
            this.spltNotice.Panel1.Controls.Add(this.tlpNotice1);
            // 
            // spltNotice.Panel2
            // 
            this.spltNotice.Panel2.AutoScroll = true;
            this.spltNotice.Panel2.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.spltNotice.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.spltNotice.Panel2.Controls.Add(this.pic);
            this.spltNotice.Panel2.Controls.Add(this.lblFeesNotice);
            this.spltNotice.Panel2.Controls.Add(this.richTextBoxPrintCtrl1);
            this.spltNotice.Size = new System.Drawing.Size(885, 471);
            this.spltNotice.SplitterDistance = 25;
            this.spltNotice.SplitterWidth = 1;
            this.spltNotice.TabIndex = 0;
            // 
            // tlpNotice1
            // 
            this.tlpNotice1.BackgroundImage = global::EdoftExpress.Properties.Resources.btn3;
            this.tlpNotice1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpen,
            this.btnSaveFile,
            this.toolStripSeparator3,
            this.btnPageSetup,
            this.btnPrintPreview,
            this.btnPrint,
            this.toolStripSeparator2,
            this.btnFont});
            this.tlpNotice1.Location = new System.Drawing.Point(0, 0);
            this.tlpNotice1.Name = "tlpNotice1";
            this.tlpNotice1.Size = new System.Drawing.Size(885, 25);
            this.tlpNotice1.TabIndex = 140;
            // 
            // btnOpen
            // 
            this.btnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnOpen.Image = ((System.Drawing.Image)(resources.GetObject("btnOpen.Image")));
            this.btnOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(56, 22);
            this.btnOpen.Text = "&Open File";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveFile.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveFile.Image")));
            this.btnSaveFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(54, 22);
            this.btnSaveFile.Text = "&Save File";
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // btnPageSetup
            // 
            this.btnPageSetup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnPageSetup.Image = ((System.Drawing.Image)(resources.GetObject("btnPageSetup.Image")));
            this.btnPageSetup.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPageSetup.Name = "btnPageSetup";
            this.btnPageSetup.Size = new System.Drawing.Size(66, 22);
            this.btnPageSetup.Text = "Page Set&up";
            this.btnPageSetup.Click += new System.EventHandler(this.btnPageSetup_Click);
            // 
            // btnPrintPreview
            // 
            this.btnPrintPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnPrintPreview.Image = ((System.Drawing.Image)(resources.GetObject("btnPrintPreview.Image")));
            this.btnPrintPreview.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(74, 22);
            this.btnPrintPreview.Text = "Print Pre&view";
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnPrint.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.Image")));
            this.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(33, 22);
            this.btnPrint.Text = "&Print";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnFont
            // 
            this.btnFont.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnFont.Image = ((System.Drawing.Image)(resources.GetObject("btnFont.Image")));
            this.btnFont.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnFont.Name = "btnFont";
            this.btnFont.Size = new System.Drawing.Size(60, 22);
            this.btnFont.Text = "&Font Style";
            this.btnFont.Click += new System.EventHandler(this.btnFont_Click);
            // 
            // pic
            // 
            this.pic.BackgroundImage = global::EdoftExpress.Properties.Resources.line;
            this.pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic.Location = new System.Drawing.Point(93, 14);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(700, 1);
            this.pic.TabIndex = 138;
            this.pic.TabStop = false;
            // 
            // lblFeesNotice
            // 
            this.lblFeesNotice.AutoSize = true;
            this.lblFeesNotice.BackColor = System.Drawing.Color.Transparent;
            this.lblFeesNotice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFeesNotice.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblFeesNotice.Location = new System.Drawing.Point(6, 5);
            this.lblFeesNotice.Name = "lblFeesNotice";
            this.lblFeesNotice.Size = new System.Drawing.Size(88, 16);
            this.lblFeesNotice.TabIndex = 137;
            this.lblFeesNotice.Text = "Fee Notice ";
            // 
            // richTextBoxPrintCtrl1
            // 
            this.richTextBoxPrintCtrl1.Location = new System.Drawing.Point(115, 26);
            this.richTextBoxPrintCtrl1.Name = "richTextBoxPrintCtrl1";
            this.richTextBoxPrintCtrl1.Size = new System.Drawing.Size(652, 399);
            this.richTextBoxPrintCtrl1.TabIndex = 0;
            this.richTextBoxPrintCtrl1.Text = "";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "Word Documents|*.doc";
            this.saveFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.saveFileDialog1_FileOk);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Rich Text|*.rtf|Word Documents|*.doc|Notepad|*.txt|All|*.*";
            // 
            // fontDialog1
            // 
            this.fontDialog1.Apply += new System.EventHandler(this.fontDialog1_Apply);
            // 
            // pageSetupDialog1
            // 
            this.pageSetupDialog1.Document = this.printDocument1;
            // 
            // printDocument1
            // 
            this.printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.printDocument1_BeginPrint);
            // 
            // printDialog1
            // 
            this.printDialog1.Document = this.printDocument1;
            this.printDialog1.UseEXDialog = true;
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog";
            this.printPreviewDialog1.Visible = false;
            this.printPreviewDialog1.Load += new System.EventHandler(this.printPreviewDialog1_Load);
            // 
            // frmFeeNotices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 597);
            this.Controls.Add(this.tbcNotices);
            this.Name = "frmFeeNotices";
            this.Load += new System.EventHandler(this.frmFeeNotices_Load);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.tbcNotices, 0);
            this.tbcNotices.ResumeLayout(false);
            this.tbpNotice1.ResumeLayout(false);
            this.spltNotice.Panel1.ResumeLayout(false);
            this.spltNotice.Panel1.PerformLayout();
            this.spltNotice.Panel2.ResumeLayout(false);
            this.spltNotice.Panel2.PerformLayout();
            this.spltNotice.ResumeLayout(false);
            this.tlpNotice1.ResumeLayout(false);
            this.tlpNotice1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcNotices;
        private System.Windows.Forms.ToolTip tlpNotice;
        private System.Windows.Forms.SplitContainer spltNotice;
        private System.Windows.Forms.ToolStrip tlpNotice1;
        private System.Windows.Forms.ToolStripButton btnPageSetup;
        private System.Windows.Forms.ToolStripButton btnPrintPreview;
        private System.Windows.Forms.ToolStripButton btnPrint;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnFont;
        private RichTextBoxPrintCtrl.RichTextBoxPrintCtrl richTextBoxPrintCtrl1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.PageSetupDialog pageSetupDialog1;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.ToolStripButton btnOpen;
        private System.Windows.Forms.ToolStripButton btnSaveFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.PictureBox pic;
        public System.Windows.Forms.Label lblFeesNotice;
        public System.Windows.Forms.TabPage tbpNotice1;
    }
}
