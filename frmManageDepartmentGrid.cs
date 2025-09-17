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
    public partial class frmManageDepartmentGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageDepartmentGrid()
        {
            InitializeComponent();
        }

        private void frmManageDepartmentGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 17;
           
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Department";
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENTS);
            
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 3 && i != 4 )
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 878 / 2;
                }
            }
            this.ParentForm.Tag = "Institute Name,Branch Name,Department Name,Departmental Head";
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageDepartmentGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
           
        }
    }
}
