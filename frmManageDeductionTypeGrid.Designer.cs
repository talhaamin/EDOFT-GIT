namespace EdoftExpress
{
    partial class frmManageDeductionTypeGrid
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
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // frmManageDeductionTypeGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(899, 554);
            this.Location = new System.Drawing.Point(0, 0);
            this.Name = "frmManageDeductionTypeGrid";
            this.Text = "Manage Deduction Type";
            this.Load += new System.EventHandler(this.frmManageDeductionTypeGrid_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmManageDeductionTypeGrid_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
