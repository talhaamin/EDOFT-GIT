namespace EdoftExpress
{
    partial class frmResultsDashBoard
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
            this.btnDashResult = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnDashResultSheet = new System.Windows.Forms.Button();
            this.btnDashMarksheets = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // btnDashResult
            // 
            this.btnDashResult.BackColor = System.Drawing.Color.Transparent;
            this.btnDashResult.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnDashResult.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDashResult.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashResult.ForeColor = System.Drawing.Color.Black;
            this.btnDashResult.Location = new System.Drawing.Point(302, 193);
            this.btnDashResult.Name = "btnDashResult";
            this.btnDashResult.Size = new System.Drawing.Size(127, 93);
            this.btnDashResult.TabIndex = 9;
            this.btnDashResult.Text = "Results";
            this.btnDashResult.UseVisualStyleBackColor = false;
            this.btnDashResult.MouseLeave += new System.EventHandler(this.btnDashResult_MouseLeave);
            this.btnDashResult.Click += new System.EventHandler(this.btnDashResult_Click);
            this.btnDashResult.MouseEnter += new System.EventHandler(this.btnDashResult_MouseEnter);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::EdoftExpress.Properties.Resources.pipe2;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(349, 285);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(37, 131);
            this.pictureBox2.TabIndex = 31;
            this.pictureBox2.TabStop = false;
            // 
            // btnDashResultSheet
            // 
            this.btnDashResultSheet.BackColor = System.Drawing.Color.Transparent;
            this.btnDashResultSheet.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnDashResultSheet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDashResultSheet.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashResultSheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashResultSheet.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashResultSheet.ForeColor = System.Drawing.Color.Black;
            this.btnDashResultSheet.Location = new System.Drawing.Point(389, 369);
            this.btnDashResultSheet.Name = "btnDashResultSheet";
            this.btnDashResultSheet.Size = new System.Drawing.Size(102, 71);
            this.btnDashResultSheet.TabIndex = 30;
            this.btnDashResultSheet.Text = "Result Sheet";
            this.btnDashResultSheet.UseVisualStyleBackColor = false;
            this.btnDashResultSheet.MouseLeave += new System.EventHandler(this.btnDashResultSheet_MouseLeave);
            this.btnDashResultSheet.MouseEnter += new System.EventHandler(this.btnDashResultSheet_MouseEnter);
            // 
            // btnDashMarksheets
            // 
            this.btnDashMarksheets.BackColor = System.Drawing.Color.Transparent;
            this.btnDashMarksheets.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
            this.btnDashMarksheets.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDashMarksheets.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashMarksheets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashMarksheets.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashMarksheets.ForeColor = System.Drawing.Color.Black;
            this.btnDashMarksheets.Location = new System.Drawing.Point(388, 292);
            this.btnDashMarksheets.Name = "btnDashMarksheets";
            this.btnDashMarksheets.Size = new System.Drawing.Size(102, 71);
            this.btnDashMarksheets.TabIndex = 29;
            this.btnDashMarksheets.Text = "Marks Sheet";
            this.btnDashMarksheets.UseVisualStyleBackColor = false;
            this.btnDashMarksheets.MouseLeave += new System.EventHandler(this.btnDashMarksheets_MouseLeave);
            this.btnDashMarksheets.MouseEnter += new System.EventHandler(this.btnDashMarksheets_MouseEnter);
            // 
            // frmResultsDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackgroundImage = global::EdoftExpress.Properties.Resources.BackGround3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(899, 580);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnDashResultSheet);
            this.Controls.Add(this.btnDashMarksheets);
            this.Controls.Add(this.btnDashResult);
            this.Name = "frmResultsDashBoard";
            this.Load += new System.EventHandler(this.frmResultsDashBoard_Load);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            this.Controls.SetChildIndex(this.btnDashResult, 0);
            this.Controls.SetChildIndex(this.btnDashMarksheets, 0);
            this.Controls.SetChildIndex(this.btnDashResultSheet, 0);
            this.Controls.SetChildIndex(this.pictureBox2, 0);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDashResult;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnDashResultSheet;
        private System.Windows.Forms.Button btnDashMarksheets;
    }
}
