using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmAttendanceDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        public frmAttendanceDashBoard()
        {
            InitializeComponent();
        }

        private void frmAttendanceDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Attendance";
            objfrm.lblUpHeading.Text = "Attendance";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubTaskAttendance.BringToFront();
            objForm = new frmAttendanceDashBoard();
            this.WindowState = FormWindowState.Maximized;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            //tlbDetail.Hide();
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }

        private void btnDashAttendance_MouseEnter(object sender, EventArgs e)
        {
            Button currentButton = (Button)sender;

            currentButton.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashAttendance_MouseLeave(object sender, EventArgs e)
        {
            Button currentButton = (Button)sender;

            currentButton.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashStdDailyAttendance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStdDailyAttendanceGrid), _Parent, ref objForm);
        }

        private void btnStdPeriodAttendance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStdSubjectAttendanceGrid), _Parent, ref objForm);

        }

        private void btnDashTecDailyAttendance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageTechDailyAttendanceGrid), _Parent, ref objForm);
        }

        private void btnTecPeriodAttendance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageTechSubjectAttendanceGrid), _Parent, ref objForm);
        }

        private void btnDashEmpDailyAttendance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmpDailyAttendanceGrid), _Parent, ref objForm);
        }

       

      

       

       
    }
}
