using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageUserGroupDetail : EdoftExpress.frmTemplateDetail
    {
        public frmManageUserGroupDetail()
        {
            InitializeComponent();
        }

        private void frmManageUserGroupDetail_Load(object sender, EventArgs e)
        {
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "User";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }
          
           

            btnMainBar.Text = "User Group";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           

        }

        private void frmManageUserGroupDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
           
        }
    }
}
