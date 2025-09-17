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
    public partial class frmManageEmployeeGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageEmployeeGrid()
        {
            InitializeComponent();
        }

        private void frmManageEmployeeGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 16;
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
           
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Employee";
            DomainContext objContext = new DomainContext(new ManageEmployee());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.EMPLOYEE, DomainMapper.GET_EMPLOYEES);
        this.ParentForm.Tag = "Institute Name,Branch,Department,Room,Employee Code,First Name,Middle Name,Last Name,Father Name,Gender,CNIC,Phone No,Cell No,Email,Designation,Supervisor Name,Hire Date";
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 1 && i != 7 && i != 8 && i != 9 && i != 11 && i != 12 && i != 13 && i != 14 && i != 17 && i != 18 && i != 21 && i != 32 )
                { grdMain.Columns[i].Visible = false; }
            }

            this.WindowState = FormWindowState.Maximized;
            
            
        }

        private void frmManageEmployeeGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
            objForm1.penDateFind.Visible = false;
        }
    }
}
