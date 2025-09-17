namespace EdoftExpress
{
    partial class frmTest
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.trTest = new System.Windows.Forms.TreeView();
            this.btnSelectDay = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.trTest2 = new System.Windows.Forms.TreeView();
            this.button3 = new System.Windows.Forms.Button();
            this.btnTeacherOptions = new System.Windows.Forms.Button();
            this.trTeacherOptions = new System.Windows.Forms.TreeView();
            this.btnFinal = new System.Windows.Forms.Button();
            this.grdFinal = new System.Windows.Forms.DataGridView();
            this.ColRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMonday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTuesday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColWednesday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColThursday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFriday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSaturday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSunday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grdFinal)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainBar
            // 
            this.btnMainBar.FlatAppearance.BorderSize = 0;
            this.btnMainBar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            // 
            // trTest
            // 
            this.trTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
            this.trTest.Location = new System.Drawing.Point(18, 152);
            this.trTest.Name = "trTest";
            this.trTest.Size = new System.Drawing.Size(360, 493);
            this.trTest.TabIndex = 6;
            // 
            // btnSelectDay
            // 
            this.btnSelectDay.Location = new System.Drawing.Point(18, 96);
            this.btnSelectDay.Name = "btnSelectDay";
            this.btnSelectDay.Size = new System.Drawing.Size(287, 22);
            this.btnSelectDay.TabIndex = 7;
            this.btnSelectDay.Text = "Select Teacher Available on First Period of First Day";
            this.btnSelectDay.UseVisualStyleBackColor = true;
            this.btnSelectDay.Click += new System.EventHandler(this.btnSelectDay_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(18, 124);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(360, 22);
            this.button1.TabIndex = 8;
            this.button1.Text = "Select Selected Teacher\'s Subject Available on First Period of First Day";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(527, 124);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(360, 22);
            this.button2.TabIndex = 11;
            this.button2.Text = "Select Subject Teacher\'s Subject Available on First Period of First Day";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // trTest2
            // 
            this.trTest2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
            this.trTest2.Location = new System.Drawing.Point(527, 152);
            this.trTest2.Name = "trTest2";
            this.trTest2.Size = new System.Drawing.Size(360, 493);
            this.trTest2.TabIndex = 9;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(600, 96);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(287, 22);
            this.button3.TabIndex = 10;
            this.button3.Text = "Select Section Available on First Period of First Day";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnTeacherOptions
            // 
            this.btnTeacherOptions.Location = new System.Drawing.Point(416, 96);
            this.btnTeacherOptions.Name = "btnTeacherOptions";
            this.btnTeacherOptions.Size = new System.Drawing.Size(75, 50);
            this.btnTeacherOptions.TabIndex = 12;
            this.btnTeacherOptions.Text = "Teacher Options";
            this.btnTeacherOptions.UseVisualStyleBackColor = true;
            this.btnTeacherOptions.Click += new System.EventHandler(this.btnTeacherOptions_Click);
            // 
            // trTeacherOptions
            // 
            this.trTeacherOptions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
            this.trTeacherOptions.Location = new System.Drawing.Point(386, 152);
            this.trTeacherOptions.Name = "trTeacherOptions";
            this.trTeacherOptions.Size = new System.Drawing.Size(134, 493);
            this.trTeacherOptions.TabIndex = 13;
            // 
            // btnFinal
            // 
            this.btnFinal.Location = new System.Drawing.Point(1028, 96);
            this.btnFinal.Name = "btnFinal";
            this.btnFinal.Size = new System.Drawing.Size(75, 50);
            this.btnFinal.TabIndex = 14;
            this.btnFinal.Text = "Final";
            this.btnFinal.UseVisualStyleBackColor = true;
            this.btnFinal.Click += new System.EventHandler(this.btnFinal_Click);
            // 
            // grdFinal
            // 
            this.grdFinal.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
            this.grdFinal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdFinal.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColRoom,
            this.ColMonday,
            this.ColTuesday,
            this.ColWednesday,
            this.ColThursday,
            this.ColFriday,
            this.ColSaturday,
            this.ColSunday});
            this.grdFinal.Location = new System.Drawing.Point(893, 152);
            this.grdFinal.Name = "grdFinal";
            this.grdFinal.Size = new System.Drawing.Size(344, 493);
            this.grdFinal.TabIndex = 15;
            // 
            // ColRoom
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ColRoom.DefaultCellStyle = dataGridViewCellStyle1;
            this.ColRoom.HeaderText = "Room";
            this.ColRoom.Name = "ColRoom";
            this.ColRoom.Width = 60;
            // 
            // ColMonday
            // 
            this.ColMonday.HeaderText = "Monday";
            this.ColMonday.Name = "ColMonday";
            // 
            // ColTuesday
            // 
            this.ColTuesday.HeaderText = "Tuesday";
            this.ColTuesday.Name = "ColTuesday";
            // 
            // ColWednesday
            // 
            this.ColWednesday.HeaderText = "Wednesday";
            this.ColWednesday.Name = "ColWednesday";
            // 
            // ColThursday
            // 
            this.ColThursday.HeaderText = "Thursday";
            this.ColThursday.Name = "ColThursday";
            // 
            // ColFriday
            // 
            this.ColFriday.HeaderText = "Friday";
            this.ColFriday.Name = "ColFriday";
            // 
            // ColSaturday
            // 
            this.ColSaturday.HeaderText = "Saturday";
            this.ColSaturday.Name = "ColSaturday";
            // 
            // ColSunday
            // 
            this.ColSunday.HeaderText = "Sunday";
            this.ColSunday.Name = "ColSunday";
            // 
            // frmTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(1242, 698);
            this.Controls.Add(this.grdFinal);
            this.Controls.Add(this.btnFinal);
            this.Controls.Add(this.trTeacherOptions);
            this.Controls.Add(this.btnTeacherOptions);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.trTest2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.trTest);
            this.Controls.Add(this.btnSelectDay);
            this.Name = "frmTest";
            this.Text = "ja";
            this.Load += new System.EventHandler(this.frmTest_Load);
            this.Controls.SetChildIndex(this.btnSelectDay, 0);
            this.Controls.SetChildIndex(this.trTest, 0);
            this.Controls.SetChildIndex(this.button1, 0);
            this.Controls.SetChildIndex(this.button3, 0);
            this.Controls.SetChildIndex(this.trTest2, 0);
            this.Controls.SetChildIndex(this.button2, 0);
            this.Controls.SetChildIndex(this.btnTeacherOptions, 0);
            this.Controls.SetChildIndex(this.trTeacherOptions, 0);
            this.Controls.SetChildIndex(this.btnFinal, 0);
            this.Controls.SetChildIndex(this.grdFinal, 0);
            this.Controls.SetChildIndex(this.btnMainBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.grdFinal)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView trTest;
        private System.Windows.Forms.Button btnSelectDay;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TreeView trTest2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnTeacherOptions;
        private System.Windows.Forms.TreeView trTeacherOptions;
        private System.Windows.Forms.Button btnFinal;
        private System.Windows.Forms.DataGridView grdFinal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMonday;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTuesday;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColWednesday;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColThursday;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFriday;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSaturday;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSunday;
    }
}
