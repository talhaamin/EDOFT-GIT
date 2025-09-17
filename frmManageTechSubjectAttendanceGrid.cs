using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageTechSubjectAttendanceGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageTechSubjectAttendanceGrid()
        {
            InitializeComponent();
        }

        private void frmManageTechSubjectAttendanceGrid_Load(object sender, EventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            btnMainBar.Text = "Teacher Attendance";
            _Parent = this.MdiParent;
            _FormName = this.Name;
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
