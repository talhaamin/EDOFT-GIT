using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmResultsDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"]; 
        
        public frmResultsDashBoard()
        {
            InitializeComponent();
        }

        private void frmResultsDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.lblUpHeading.Text = "Results";
            objfrm.penSubtask.Visible = false;
            objfrm.penSubtaskEmployee.BringToFront();
            objfrm.cmbFind.Items.Clear();
           // tlbDetail.Hide();
            objForm = new frmEmployeeDashBoard();
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Results";
            
            EdoftExpress.Utility.GUIUtility.Box = 0;
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnDashResult_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashResult.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashResult_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashResult.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashMarksheets_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashMarksheets.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashMarksheets_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashMarksheets.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashResultSheet_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashResultSheet.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashResultSheet_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashResultSheet.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashResult_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageResultDetail), _Parent, ref objForm);
        }
    }
}
