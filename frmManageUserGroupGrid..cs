using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmManageUserGroupGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageUserGroupGrid()
        {
            InitializeComponent();
        }

        private void frmManageUserGroupGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 20;
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "User Group";
            DomainContext objContext = new DomainContext(new ManageUser());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.USERGROUP, DomainMapper.GET_USERGROUPS);
            this.ParentForm.Tag = "Group Name";
            this.WindowState = FormWindowState.Maximized;
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 1 && i != 2)
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 895 / 2;
                }
            }
          
        }

        private void frmManageUserGroupGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
