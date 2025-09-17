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
    public partial class frmManageFloorGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageFloorGrid()
        {
            InitializeComponent();
        }

        private void frmManageFloorGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 7;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Floor";
            this.WindowState = FormWindowState.Maximized;
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOORS);
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
               
                 grdMain.Columns[0].Visible = false; 
              
                grdMain.Columns[i].Width = 880 / 4;
             


            }
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name, Building Name,Floor";
            objForm1.cmbFind.Items.Clear();
            objForm1.cmbFind.Items.Add("               ---Select One---     ");
            objForm1.cmbFind.Items.Add("Institute Name");
            objForm1.cmbFind.Items.Add("Branch Name");
            objForm1.cmbFind.Items.Add("Building Name");
            objForm1.cmbFind.Items.Add("Floor");
            objForm1.cmbFind.SelectedIndex = 0;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageFloorGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
