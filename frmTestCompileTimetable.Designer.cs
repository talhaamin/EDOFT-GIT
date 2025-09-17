namespace EdoftExpress
{
    partial class grd2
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTotalResult = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.tblMaster = new System.Windows.Forms.TableLayoutPanel();
            this.tblSection = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblMonday = new System.Windows.Forms.DataGridView();
            this.lblMonday = new System.Windows.Forms.Label();
            this.lblTuesday = new System.Windows.Forms.Label();
            this.lblWednesday = new System.Windows.Forms.Label();
            this.lblThursday = new System.Windows.Forms.Label();
            this.lblFriday = new System.Windows.Forms.Label();
            this.lblSaturday = new System.Windows.Forms.Label();
            this.lblSunday = new System.Windows.Forms.Label();
            this.tblTuesday = new System.Windows.Forms.DataGridView();
            this.tblWednesday = new System.Windows.Forms.DataGridView();
            this.tblThursday = new System.Windows.Forms.DataGridView();
            this.tblFriday = new System.Windows.Forms.DataGridView();
            this.tblSaturday = new System.Windows.Forms.DataGridView();
            this.tblSunday = new System.Windows.Forms.DataGridView();
            this.btnClassesTable = new System.Windows.Forms.Button();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Class = new System.Windows.Forms.ToolStripMenuItem();
            this.Section = new System.Windows.Forms.ToolStripMenuItem();
            this.Subject = new System.Windows.Forms.ToolStripMenuItem();
            this.Teacher = new System.Windows.Forms.ToolStripMenuItem();
            this.Period = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Classes = new System.Windows.Forms.TabPage();
            this.tblClasses = new System.Windows.Forms.TableLayoutPanel();
            this.Teachers = new System.Windows.Forms.TabPage();
            this.tblTeacher = new System.Windows.Forms.TableLayoutPanel();
            this.btnTeacherTable = new System.Windows.Forms.Button();
            this.txtMessageBox = new System.Windows.Forms.TextBox();
            this.lblMessageBox = new System.Windows.Forms.Label();
            this.tblMaster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblSection)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblMonday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblTuesday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblWednesday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblThursday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblFriday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblSaturday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblSunday)).BeginInit();
            this.contextMenuStrip.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.Classes.SuspendLayout();
            this.Teachers.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotalResult
            // 
            this.lblTotalResult.AutoSize = true;
            this.lblTotalResult.Location = new System.Drawing.Point(751, 42);
            this.lblTotalResult.Name = "lblTotalResult";
            this.lblTotalResult.Size = new System.Drawing.Size(0, 13);
            this.lblTotalResult.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(-4, 30);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(10, 18);
            this.button1.TabIndex = 8;
            this.button1.Text = ">>";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tblMaster
            // 
            this.tblMaster.BackColor = System.Drawing.SystemColors.Window;
            this.tblMaster.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Outset;
            this.tblMaster.ColumnCount = 8;
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 204F));
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 203F));
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 203F));
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 203F));
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 203F));
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 204F));
            this.tblMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 204F));
            this.tblMaster.Controls.Add(this.tblSection, 0, 1);
            this.tblMaster.Controls.Add(this.tblMonday, 1, 1);
            this.tblMaster.Controls.Add(this.lblMonday, 1, 0);
            this.tblMaster.Controls.Add(this.lblTuesday, 2, 0);
            this.tblMaster.Controls.Add(this.lblWednesday, 3, 0);
            this.tblMaster.Controls.Add(this.lblThursday, 4, 0);
            this.tblMaster.Controls.Add(this.lblFriday, 5, 0);
            this.tblMaster.Controls.Add(this.lblSaturday, 6, 0);
            this.tblMaster.Controls.Add(this.lblSunday, 7, 0);
            this.tblMaster.Controls.Add(this.tblTuesday, 2, 1);
            this.tblMaster.Controls.Add(this.tblWednesday, 3, 1);
            this.tblMaster.Controls.Add(this.tblThursday, 4, 1);
            this.tblMaster.Controls.Add(this.tblFriday, 5, 1);
            this.tblMaster.Controls.Add(this.tblSaturday, 6, 1);
            this.tblMaster.Controls.Add(this.tblSunday, 7, 1);
            this.tblMaster.Location = new System.Drawing.Point(7, 58);
            this.tblMaster.Name = "tblMaster";
            this.tblMaster.RowCount = 2;
            this.tblMaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tblMaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 370F));
            this.tblMaster.Size = new System.Drawing.Size(1403, 408);
            this.tblMaster.TabIndex = 10;
            // 
            // tblSection
            // 
            this.tblSection.AllowUserToAddRows = false;
            this.tblSection.AllowUserToDeleteRows = false;
            this.tblSection.AllowUserToOrderColumns = true;
            this.tblSection.AllowUserToResizeColumns = false;
            this.tblSection.AllowUserToResizeRows = false;
            this.tblSection.BackgroundColor = System.Drawing.Color.White;
            this.tblSection.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblSection.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.tblSection.DefaultCellStyle = dataGridViewCellStyle2;
            this.tblSection.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblSection.GridColor = System.Drawing.Color.Black;
            this.tblSection.Location = new System.Drawing.Point(2, 20);
            this.tblSection.Margin = new System.Windows.Forms.Padding(0);
            this.tblSection.Name = "tblSection";
            this.tblSection.ReadOnly = true;
            this.tblSection.RowHeadersVisible = false;
            this.tblSection.Size = new System.Drawing.Size(37, 386);
            this.tblSection.TabIndex = 20;
            this.tblSection.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblSection_CellPainting);
            // 
            // Column1
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Column1.DefaultCellStyle = dataGridViewCellStyle1;
            this.Column1.HeaderText = "Class";
            this.Column1.MaxInputLength = 50;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 33;
            // 
            // tblMonday
            // 
            this.tblMonday.AllowDrop = true;
            this.tblMonday.AllowUserToAddRows = false;
            this.tblMonday.AllowUserToDeleteRows = false;
            this.tblMonday.AllowUserToResizeColumns = false;
            this.tblMonday.AllowUserToResizeRows = false;
            this.tblMonday.BackgroundColor = System.Drawing.Color.White;
            this.tblMonday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblMonday.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblMonday.GridColor = System.Drawing.Color.Black;
            this.tblMonday.Location = new System.Drawing.Point(41, 20);
            this.tblMonday.Margin = new System.Windows.Forms.Padding(0);
            this.tblMonday.Name = "tblMonday";
            this.tblMonday.ReadOnly = true;
            this.tblMonday.RowHeadersVisible = false;
            this.tblMonday.Size = new System.Drawing.Size(204, 386);
            this.tblMonday.TabIndex = 13;
            this.tblMonday.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseUp);
            this.tblMonday.MouseDown += new System.Windows.Forms.MouseEventHandler(this.tblMonday_MouseDown);
            this.tblMonday.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseClick);
            this.tblMonday.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseLeave);
            this.tblMonday.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseDown);
            this.tblMonday.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseEnter);
            this.tblMonday.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblMonday_CellPainting);
            this.tblMonday.DragEnter += new System.Windows.Forms.DragEventHandler(this.tblMonday_DragEnter);
            this.tblMonday.DragDrop += new System.Windows.Forms.DragEventHandler(this.tblMonday_DragDrop);
            // 
            // lblMonday
            // 
            this.lblMonday.AutoSize = true;
            this.lblMonday.BackColor = System.Drawing.Color.AliceBlue;
            this.lblMonday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMonday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.lblMonday.Location = new System.Drawing.Point(41, 2);
            this.lblMonday.Margin = new System.Windows.Forms.Padding(0);
            this.lblMonday.Name = "lblMonday";
            this.lblMonday.Size = new System.Drawing.Size(204, 16);
            this.lblMonday.TabIndex = 0;
            this.lblMonday.Text = "MONDAY";
            this.lblMonday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTuesday
            // 
            this.lblTuesday.AutoSize = true;
            this.lblTuesday.BackColor = System.Drawing.Color.AliceBlue;
            this.lblTuesday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTuesday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.lblTuesday.Location = new System.Drawing.Point(247, 2);
            this.lblTuesday.Margin = new System.Windows.Forms.Padding(0);
            this.lblTuesday.Name = "lblTuesday";
            this.lblTuesday.Size = new System.Drawing.Size(203, 16);
            this.lblTuesday.TabIndex = 1;
            this.lblTuesday.Text = "TUESDAY";
            this.lblTuesday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWednesday
            // 
            this.lblWednesday.AutoSize = true;
            this.lblWednesday.BackColor = System.Drawing.Color.AliceBlue;
            this.lblWednesday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWednesday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.lblWednesday.Location = new System.Drawing.Point(452, 2);
            this.lblWednesday.Margin = new System.Windows.Forms.Padding(0);
            this.lblWednesday.Name = "lblWednesday";
            this.lblWednesday.Size = new System.Drawing.Size(203, 16);
            this.lblWednesday.TabIndex = 2;
            this.lblWednesday.Text = "WEDNESDAY";
            this.lblWednesday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblThursday
            // 
            this.lblThursday.AutoSize = true;
            this.lblThursday.BackColor = System.Drawing.Color.AliceBlue;
            this.lblThursday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThursday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.lblThursday.Location = new System.Drawing.Point(657, 2);
            this.lblThursday.Margin = new System.Windows.Forms.Padding(0);
            this.lblThursday.Name = "lblThursday";
            this.lblThursday.Size = new System.Drawing.Size(203, 16);
            this.lblThursday.TabIndex = 3;
            this.lblThursday.Text = "THURSDAY";
            this.lblThursday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFriday
            // 
            this.lblFriday.AutoSize = true;
            this.lblFriday.BackColor = System.Drawing.Color.AliceBlue;
            this.lblFriday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFriday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.lblFriday.Location = new System.Drawing.Point(862, 2);
            this.lblFriday.Margin = new System.Windows.Forms.Padding(0);
            this.lblFriday.Name = "lblFriday";
            this.lblFriday.Size = new System.Drawing.Size(203, 16);
            this.lblFriday.TabIndex = 4;
            this.lblFriday.Text = "FRIDAY";
            this.lblFriday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSaturday
            // 
            this.lblSaturday.AutoSize = true;
            this.lblSaturday.BackColor = System.Drawing.Color.AliceBlue;
            this.lblSaturday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSaturday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.lblSaturday.Location = new System.Drawing.Point(1067, 2);
            this.lblSaturday.Margin = new System.Windows.Forms.Padding(0);
            this.lblSaturday.Name = "lblSaturday";
            this.lblSaturday.Size = new System.Drawing.Size(204, 16);
            this.lblSaturday.TabIndex = 5;
            this.lblSaturday.Text = "SATURDAY";
            this.lblSaturday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSunday
            // 
            this.lblSunday.AutoSize = true;
            this.lblSunday.BackColor = System.Drawing.Color.AliceBlue;
            this.lblSunday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSunday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
            this.lblSunday.Location = new System.Drawing.Point(1273, 2);
            this.lblSunday.Margin = new System.Windows.Forms.Padding(0);
            this.lblSunday.Name = "lblSunday";
            this.lblSunday.Size = new System.Drawing.Size(204, 16);
            this.lblSunday.TabIndex = 6;
            this.lblSunday.Text = "SUNDAY";
            this.lblSunday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tblTuesday
            // 
            this.tblTuesday.AllowUserToAddRows = false;
            this.tblTuesday.AllowUserToDeleteRows = false;
            this.tblTuesday.AllowUserToResizeColumns = false;
            this.tblTuesday.AllowUserToResizeRows = false;
            this.tblTuesday.BackgroundColor = System.Drawing.Color.White;
            this.tblTuesday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblTuesday.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblTuesday.GridColor = System.Drawing.Color.Black;
            this.tblTuesday.Location = new System.Drawing.Point(247, 20);
            this.tblTuesday.Margin = new System.Windows.Forms.Padding(0);
            this.tblTuesday.Name = "tblTuesday";
            this.tblTuesday.ReadOnly = true;
            this.tblTuesday.RowHeadersVisible = false;
            this.tblTuesday.Size = new System.Drawing.Size(203, 386);
            this.tblTuesday.TabIndex = 14;
            this.tblTuesday.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseClick);
            this.tblTuesday.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseLeave);
            this.tblTuesday.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseEnter);
            this.tblTuesday.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblMonday_CellPainting);
            // 
            // tblWednesday
            // 
            this.tblWednesday.AllowUserToAddRows = false;
            this.tblWednesday.AllowUserToDeleteRows = false;
            this.tblWednesday.AllowUserToResizeColumns = false;
            this.tblWednesday.AllowUserToResizeRows = false;
            this.tblWednesday.BackgroundColor = System.Drawing.Color.White;
            this.tblWednesday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblWednesday.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblWednesday.GridColor = System.Drawing.Color.Black;
            this.tblWednesday.Location = new System.Drawing.Point(452, 20);
            this.tblWednesday.Margin = new System.Windows.Forms.Padding(0);
            this.tblWednesday.Name = "tblWednesday";
            this.tblWednesday.ReadOnly = true;
            this.tblWednesday.RowHeadersVisible = false;
            this.tblWednesday.Size = new System.Drawing.Size(203, 386);
            this.tblWednesday.TabIndex = 15;
            this.tblWednesday.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseClick);
            this.tblWednesday.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseLeave);
            this.tblWednesday.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseEnter);
            this.tblWednesday.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblMonday_CellPainting);
            // 
            // tblThursday
            // 
            this.tblThursday.AllowUserToAddRows = false;
            this.tblThursday.AllowUserToDeleteRows = false;
            this.tblThursday.AllowUserToResizeColumns = false;
            this.tblThursday.AllowUserToResizeRows = false;
            this.tblThursday.BackgroundColor = System.Drawing.Color.White;
            this.tblThursday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblThursday.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblThursday.GridColor = System.Drawing.Color.Black;
            this.tblThursday.Location = new System.Drawing.Point(657, 20);
            this.tblThursday.Margin = new System.Windows.Forms.Padding(0);
            this.tblThursday.Name = "tblThursday";
            this.tblThursday.ReadOnly = true;
            this.tblThursday.RowHeadersVisible = false;
            this.tblThursday.Size = new System.Drawing.Size(203, 386);
            this.tblThursday.TabIndex = 16;
            this.tblThursday.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseClick);
            this.tblThursday.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseLeave);
            this.tblThursday.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseEnter);
            this.tblThursday.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblMonday_CellPainting);
            // 
            // tblFriday
            // 
            this.tblFriday.AllowUserToAddRows = false;
            this.tblFriday.AllowUserToDeleteRows = false;
            this.tblFriday.AllowUserToResizeColumns = false;
            this.tblFriday.AllowUserToResizeRows = false;
            this.tblFriday.BackgroundColor = System.Drawing.Color.White;
            this.tblFriday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblFriday.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblFriday.GridColor = System.Drawing.Color.Black;
            this.tblFriday.Location = new System.Drawing.Point(862, 20);
            this.tblFriday.Margin = new System.Windows.Forms.Padding(0);
            this.tblFriday.Name = "tblFriday";
            this.tblFriday.ReadOnly = true;
            this.tblFriday.RowHeadersVisible = false;
            this.tblFriday.Size = new System.Drawing.Size(203, 386);
            this.tblFriday.TabIndex = 17;
            this.tblFriday.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseClick);
            this.tblFriday.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseLeave);
            this.tblFriday.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseEnter);
            this.tblFriday.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblMonday_CellPainting);
            // 
            // tblSaturday
            // 
            this.tblSaturday.AllowUserToAddRows = false;
            this.tblSaturday.AllowUserToDeleteRows = false;
            this.tblSaturday.AllowUserToResizeColumns = false;
            this.tblSaturday.AllowUserToResizeRows = false;
            this.tblSaturday.BackgroundColor = System.Drawing.Color.White;
            this.tblSaturday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblSaturday.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblSaturday.GridColor = System.Drawing.Color.Black;
            this.tblSaturday.Location = new System.Drawing.Point(1067, 20);
            this.tblSaturday.Margin = new System.Windows.Forms.Padding(0);
            this.tblSaturday.Name = "tblSaturday";
            this.tblSaturday.ReadOnly = true;
            this.tblSaturday.RowHeadersVisible = false;
            this.tblSaturday.Size = new System.Drawing.Size(204, 386);
            this.tblSaturday.TabIndex = 18;
            this.tblSaturday.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseClick);
            this.tblSaturday.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseLeave);
            this.tblSaturday.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseEnter);
            this.tblSaturday.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblMonday_CellPainting);
            // 
            // tblSunday
            // 
            this.tblSunday.AllowUserToAddRows = false;
            this.tblSunday.AllowUserToDeleteRows = false;
            this.tblSunday.AllowUserToResizeColumns = false;
            this.tblSunday.AllowUserToResizeRows = false;
            this.tblSunday.BackgroundColor = System.Drawing.Color.White;
            this.tblSunday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblSunday.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblSunday.GridColor = System.Drawing.Color.Black;
            this.tblSunday.Location = new System.Drawing.Point(1273, 20);
            this.tblSunday.Margin = new System.Windows.Forms.Padding(0);
            this.tblSunday.Name = "tblSunday";
            this.tblSunday.ReadOnly = true;
            this.tblSunday.RowHeadersVisible = false;
            this.tblSunday.Size = new System.Drawing.Size(204, 386);
            this.tblSunday.TabIndex = 19;
            this.tblSunday.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.tblMonday_CellMouseClick);
            this.tblSunday.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseLeave);
            this.tblSunday.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.tbl_CellMouseEnter);
            this.tblSunday.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.tblMonday_CellPainting);
            // 
            // btnClassesTable
            // 
            this.btnClassesTable.Location = new System.Drawing.Point(7, 472);
            this.btnClassesTable.Name = "btnClassesTable";
            this.btnClassesTable.Size = new System.Drawing.Size(75, 23);
            this.btnClassesTable.TabIndex = 11;
            this.btnClassesTable.Text = "Classes";
            this.btnClassesTable.UseVisualStyleBackColor = true;
            this.btnClassesTable.Click += new System.EventHandler(this.btnClassesTable_Click);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow;
            this.contextMenuStrip.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Class,
            this.Section,
            this.Subject,
            this.Teacher,
            this.Period});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.contextMenuStrip.ShowImageMargin = false;
            this.contextMenuStrip.ShowItemToolTips = false;
            this.contextMenuStrip.Size = new System.Drawing.Size(104, 114);
            this.contextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip_Opening);
            // 
            // Class
            // 
            this.Class.Name = "Class";
            this.Class.Size = new System.Drawing.Size(103, 22);
            this.Class.Text = "Class:";
            // 
            // Section
            // 
            this.Section.Name = "Section";
            this.Section.Size = new System.Drawing.Size(103, 22);
            this.Section.Text = "Section:";
            // 
            // Subject
            // 
            this.Subject.Name = "Subject";
            this.Subject.Size = new System.Drawing.Size(103, 22);
            this.Subject.Text = "Subject:";
            // 
            // Teacher
            // 
            this.Teacher.Name = "Teacher";
            this.Teacher.Size = new System.Drawing.Size(103, 22);
            this.Teacher.Text = "Teacher:";
            // 
            // Period
            // 
            this.Period.Name = "Period";
            this.Period.Size = new System.Drawing.Size(103, 22);
            this.Period.Text = "Period:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Classes);
            this.tabControl1.Controls.Add(this.Teachers);
            this.tabControl1.Location = new System.Drawing.Point(12, 507);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1058, 507);
            this.tabControl1.TabIndex = 13;
            // 
            // Classes
            // 
            this.Classes.AutoScroll = true;
            this.Classes.BackColor = System.Drawing.Color.White;
            this.Classes.Controls.Add(this.tblClasses);
            this.Classes.Location = new System.Drawing.Point(4, 22);
            this.Classes.Name = "Classes";
            this.Classes.Padding = new System.Windows.Forms.Padding(3);
            this.Classes.Size = new System.Drawing.Size(1050, 481);
            this.Classes.TabIndex = 0;
            this.Classes.Text = "Classes";
            // 
            // tblClasses
            // 
            this.tblClasses.ColumnCount = 4;
            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblClasses.Location = new System.Drawing.Point(17, 16);
            this.tblClasses.Name = "tblClasses";
            this.tblClasses.RowCount = 1;
            this.tblClasses.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 207F));
            this.tblClasses.Size = new System.Drawing.Size(1016, 206);
            this.tblClasses.TabIndex = 14;
            // 
            // Teachers
            // 
            this.Teachers.AutoScroll = true;
            this.Teachers.BackColor = System.Drawing.Color.White;
            this.Teachers.Controls.Add(this.tblTeacher);
            this.Teachers.Location = new System.Drawing.Point(4, 22);
            this.Teachers.Name = "Teachers";
            this.Teachers.Padding = new System.Windows.Forms.Padding(3);
            this.Teachers.Size = new System.Drawing.Size(1050, 481);
            this.Teachers.TabIndex = 1;
            this.Teachers.Text = "Teachers";
            // 
            // tblTeacher
            // 
            this.tblTeacher.ColumnCount = 4;
            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
            this.tblTeacher.Location = new System.Drawing.Point(17, 19);
            this.tblTeacher.Name = "tblTeacher";
            this.tblTeacher.RowCount = 1;
            this.tblTeacher.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 207F));
            this.tblTeacher.Size = new System.Drawing.Size(1016, 206);
            this.tblTeacher.TabIndex = 15;
            // 
            // btnTeacherTable
            // 
            this.btnTeacherTable.Location = new System.Drawing.Point(88, 472);
            this.btnTeacherTable.Name = "btnTeacherTable";
            this.btnTeacherTable.Size = new System.Drawing.Size(75, 23);
            this.btnTeacherTable.TabIndex = 14;
            this.btnTeacherTable.Text = "Teachers";
            this.btnTeacherTable.UseVisualStyleBackColor = true;
            this.btnTeacherTable.Click += new System.EventHandler(this.btnTeacherTable_Click);
            // 
            // txtMessageBox
            // 
            this.txtMessageBox.AllowDrop = true;
            this.txtMessageBox.BackColor = System.Drawing.Color.White;
            this.txtMessageBox.ForeColor = System.Drawing.Color.Olive;
            this.txtMessageBox.Location = new System.Drawing.Point(79, 3);
            this.txtMessageBox.Multiline = true;
            this.txtMessageBox.Name = "txtMessageBox";
            this.txtMessageBox.Size = new System.Drawing.Size(376, 52);
            this.txtMessageBox.TabIndex = 15;
            this.txtMessageBox.DragDrop += new System.Windows.Forms.DragEventHandler(this.txtMessageBox_DragDrop);
            this.txtMessageBox.DragEnter += new System.Windows.Forms.DragEventHandler(this.txtMessageBox_DragEnter);
            // 
            // lblMessageBox
            // 
            this.lblMessageBox.AutoSize = true;
            this.lblMessageBox.Location = new System.Drawing.Point(5, 3);
            this.lblMessageBox.Name = "lblMessageBox";
            this.lblMessageBox.Size = new System.Drawing.Size(74, 13);
            this.lblMessageBox.TabIndex = 16;
            this.lblMessageBox.Text = "MessageBox :";
            // 
            // grd2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1152, 698);
            this.Controls.Add(this.lblMessageBox);
            this.Controls.Add(this.txtMessageBox);
            this.Controls.Add(this.btnTeacherTable);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblTotalResult);
            this.Controls.Add(this.btnClassesTable);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tblMaster);
            this.Name = "grd2";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTestCompileTimetable_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.grd2_Paint);
            this.tblMaster.ResumeLayout(false);
            this.tblMaster.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblSection)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblMonday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblTuesday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblWednesday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblThursday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblFriday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblSaturday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblSunday)).EndInit();
            this.contextMenuStrip.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.Classes.ResumeLayout(false);
            this.Teachers.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTotalResult;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblMonday;
        private System.Windows.Forms.Label lblTuesday;
        private System.Windows.Forms.Label lblWednesday;
        private System.Windows.Forms.Label lblThursday;
        private System.Windows.Forms.Label lblFriday;
        private System.Windows.Forms.Label lblSaturday;
        private System.Windows.Forms.Label lblSunday;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem Class;
        private System.Windows.Forms.ToolStripMenuItem Section;
        private System.Windows.Forms.ToolStripMenuItem Subject;
        private System.Windows.Forms.ToolStripMenuItem Teacher;
        private System.Windows.Forms.ToolStripMenuItem Period;
        public System.Windows.Forms.TableLayoutPanel tblMaster;
        private System.Windows.Forms.DataGridView tblMonday;
        private System.Windows.Forms.DataGridView tblTuesday;
        private System.Windows.Forms.DataGridView tblWednesday;
        private System.Windows.Forms.DataGridView tblThursday;
        private System.Windows.Forms.DataGridView tblFriday;
        private System.Windows.Forms.DataGridView tblSaturday;
        private System.Windows.Forms.DataGridView tblSunday;
        private System.Windows.Forms.DataGridView tblSection;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Button btnClassesTable;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Classes;
        private System.Windows.Forms.TabPage Teachers;
        private System.Windows.Forms.TableLayoutPanel tblClasses;
        private System.Windows.Forms.TableLayoutPanel tblTeacher;
        private System.Windows.Forms.Button btnTeacherTable;
        private System.Windows.Forms.TextBox txtMessageBox;
        private System.Windows.Forms.Label lblMessageBox;
    }
}