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
    public partial class frmManageSessionGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageSessionGrid()
        {
            InitializeComponent();
        }

        private void frmManageSessionGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 6;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            this.ParentForm.Tag = " ";
            btnMainBar.Text = "Session";
            this.WindowState = FormWindowState.Maximized;
            DomainContext objContext = new DomainContext(new ManageInstitute());
          grdMain.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSIONS);
           
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 2 && i != 3 && i != 4 && i != 5 && i != 6)
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 880 / 5;
                }
            }
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,Session,Staring Date,Ending Date";
            objForm1.cmbFind.Items.Clear();
            objForm1.cmbFind.Items.Add("               ---Select One---     ");
            objForm1.cmbFind.Items.Add("Institute Name");
            objForm1.cmbFind.Items.Add("Branch Name");
            objForm1.cmbFind.Items.Add("Session");
            objForm1.cmbFind.Items.Add("Starting Date");
            objForm1.cmbFind.Items.Add("Ending Date");
            objForm1.cmbFind.SelectedIndex = 0;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageSessionGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
