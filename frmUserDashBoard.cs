using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmUserDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        public frmUserDashBoard()
        {
            InitializeComponent();
        }

        private void frmUserDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.lblUpHeading.Text = "User";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubtaskUser.BringToFront();
            objfrm.cmbFind.Items.Clear();
           // tlbDetail.Hide(); 
            btnMainBar.Text = "User";
            this.WindowState = FormWindowState.Maximized;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            objForm = new frmUserDashBoard();
            EdoftExpress.Utility.GUIUtility.Box = 0;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
            
         
        }

        private void btnDashUser_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashUser.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashUser_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashUser.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashUserGroup_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashUserGroup.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashUserGroup_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashUserGroup.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashUserRights_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashUserRights.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashUserRights_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashUserRights.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashUser_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGrid), _Parent, ref objForm);
            
            objfrm.cmbFind.Items.AddRange(new object[] { "Institute Name","User Group Name","User Name","Email" }); 
        }

        private void btnDashUserGroup_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGroupGrid), _Parent, ref objForm);
            
            objfrm.cmbFind.Items.AddRange(new object[] { "Group Name"}); 
        }

        private void btnDashUserRights_Click(object sender, EventArgs e)
        {
           // EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageInstituteDetail), _Parent, ref objForm);
        }
    }
}
