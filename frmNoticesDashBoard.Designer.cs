namespace EdoftExpress
{
    partial class frmNoticesDashBoard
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
            this.btnNotice = new System.Windows.Forms.Button();
            this.btnLetter = new System.Windows.Forms.Button();
            this.btnCircular = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // btnNotice
            // 
            this.btnNotice.BackColor = System.Drawing.Color.Transparent;
            this.btnNotice.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnNotice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNotice.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnNotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNotice.ForeColor = System.Drawing.Color.Black;
            this.btnNotice.Location = new System.Drawing.Point(161, 287);
            this.btnNotice.Name = "btnNotice";
            this.btnNotice.Size = new System.Drawing.Size(127, 93);
            this.btnNotice.TabIndex = 10;
            this.btnNotice.Text = "Notice";
            this.btnNotice.UseVisualStyleBackColor = false;
            this.btnNotice.MouseLeave += new System.EventHandler(this.btnNotice_MouseLeave);
            this.btnNotice.Click += new System.EventHandler(this.btnNotice_Click);
            this.btnNotice.MouseEnter += new System.EventHandler(this.btnNotice_MouseEnter);
            // 
            // btnLetter
            // 
            this.btnLetter.BackColor = System.Drawing.Color.Transparent;
            this.btnLetter.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnLetter.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLetter.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnLetter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLetter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLetter.ForeColor = System.Drawing.Color.Black;
            this.btnLetter.Location = new System.Drawing.Point(553, 287);
            this.btnLetter.Name = "btnLetter";
            this.btnLetter.Size = new System.Drawing.Size(127, 93);
            this.btnLetter.TabIndex = 11;
            this.btnLetter.Text = "Letter";
            this.btnLetter.UseVisualStyleBackColor = false;
            this.btnLetter.MouseLeave += new System.EventHandler(this.btnLetter_MouseLeave);
            this.btnLetter.Click += new System.EventHandler(this.btnLetter_Click);
            this.btnLetter.MouseEnter += new System.EventHandler(this.btnLetter_MouseEnter);
            // 
            // btnCircular
            // 
            this.btnCircular.BackColor = System.Drawing.Color.Transparent;
            this.btnCircular.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnCircular.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCircular.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCircular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCircular.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCircular.ForeColor = System.Drawing.Color.Black;
            this.btnCircular.Location = new System.Drawing.Point(362, 287);
            this.btnCircular.Name = "btnCircular";
            this.btnCircular.Size = new System.Drawing.Size(127, 93);
            this.btnCircular.TabIndex = 12;
            this.btnCircular.Text = "Circular";
            this.btnCircular.UseVisualStyleBackColor = false;
            this.btnCircular.MouseLeave += new System.EventHandler(this.btnCircular_MouseLeave);
            this.btnCircular.Click += new System.EventHandler(this.btnCircular_Click);
            this.btnCircular.MouseEnter += new System.EventHandler(this.btnCircular_MouseEnter);
            // 
            // frmNoticesDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Controls.Add(this.btnCircular);
            this.Controls.Add(this.btnLetter);
            this.Controls.Add(this.btnNotice);
            this.Name = "frmNoticesDashBoard";
            this.Load += new System.EventHandler(this.frmNoticesDashBoard_Load);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.btnNotice, 0);
            this.Controls.SetChildIndex(this.btnLetter, 0);
            this.Controls.SetChildIndex(this.btnCircular, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNotice;
        private System.Windows.Forms.Button btnLetter;
        private System.Windows.Forms.Button btnCircular;
    }
}
