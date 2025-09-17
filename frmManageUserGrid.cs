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
    public partial class frmManageUserGrid : EdoftExpress.frmTemplateGrid 
    {
        public frmManageUserGrid()
        {
            InitializeComponent();
        }

        private void frmManageUserGrid_Load(object sender, EventArgs e)
        {
           EdoftExpress.Utility.GUIUtility.FormOpen = 19;

            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "User";
            DomainContext objContext = new DomainContext(new ManageUser());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.USER, DomainMapper.GET_USERS);
            
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
               
                    grdMain.Columns[i].Width = 895 / 3;
               
            }
            this.ParentForm.Tag = "Institute Name,User Group Name,User Name,Email";
            this.WindowState = FormWindowState.Maximized;
           
            
        }

        private void frmManageUserGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
