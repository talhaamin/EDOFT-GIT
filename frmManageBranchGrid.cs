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
    public partial class frmManageBranchGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageBranchGrid()
        {
            InitializeComponent();
        }

        private void frmManageBranchGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 2;
            //MainWindow objForm = (MainWindow)this.ParentForm;
            //objForm.spltPanelMiddle.Panel2Collapsed = false;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            btnMainBar.Text = "Branch";
            _Parent = this.MdiParent;
            _FormName = this.Name;
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCHES);
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 1 && i != 2 && i != 8 && i != 10)
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 876 / 4;
                }
            }
           //grdMain.Columns[0].DisplayIndex = 1;
          // grdMain.Columns[1].DisplayIndex = 0;

            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,Website";
           objForm1.cmbFind.Items.Add("               ---Select One---     ");
           objForm1.cmbFind.SelectedIndex = 0;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageBranchGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
