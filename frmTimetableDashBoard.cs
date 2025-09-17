using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmTimetableDashBoard : EdoftExpress.frmTemplateDetail
    {
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        public frmTimetableDashBoard()
        {
            InitializeComponent();
        }

        private void frmTimetableDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.lblUpHeading.Text = "Timetable";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubtaskTimetable.BringToFront();
            objfrm.cmbFind.Items.Clear();
            this.WindowState = FormWindowState.Maximized;
           // tlbDetail.Hide();
            btnMainBar.Text = "Timetable";
        }
    }
}
