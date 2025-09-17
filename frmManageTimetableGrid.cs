using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageTimetableGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageTimetableGrid()
        {
            InitializeComponent();
        }

        private void frmManageTimetableGrid_Load(object sender, EventArgs e)
        {
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelMiddle.SplitterDistance = 102;
            btnMainBar.Text = "Timetable";
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageTimetableGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
