namespace EdoftExpress
{
    partial class frmTemplateDetail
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
            this.btnMainBar = new System.Windows.Forms.Button();
            this.picTop = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picTop)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.BackColor = System.Drawing.Color.Transparent;
            this.btnMainBar.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBarsmall;
            this.btnMainBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnMainBar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainBar.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMainBar.ForeColor = System.Drawing.Color.Black;
            this.btnMainBar.Location = new System.Drawing.Point(0, 0);
            this.btnMainBar.Name = "btnMainBar";
            this.btnMainBar.Size = new System.Drawing.Size(209, 94);
            this.btnMainBar.TabIndex = 5;
            this.btnMainBar.TabStop = false;
            this.btnMainBar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainBar.UseVisualStyleBackColor = false;
            // 
            // picTop
            // 
            this.picTop.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBase;
            this.picTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.picTop.Location = new System.Drawing.Point(0, 0);
            this.picTop.Name = "picTop";
            this.picTop.Size = new System.Drawing.Size(899, 94);
            this.picTop.TabIndex = 1;
            this.picTop.TabStop = false;
            // 
            // frmTemplateDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.btnMainBar);
            this.Controls.Add(this.picTop);
            this.Name = "frmTemplateDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmTemplateDetail_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTemplateDetail_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.picTop)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picTop;
        public System.Windows.Forms.Button btnMainBar;
        
    }
}