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
    public partial class FrmManageFeesScheduleGrid : EdoftExpress.frmTemplateGrid
    {
        public FrmManageFeesScheduleGrid()
        {
            InitializeComponent();
        }

        private void FrmManageFeesScheduleGrid_Load(object sender, EventArgs e)
        {
           EdoftExpress.Utility.GUIUtility.FormOpen = 14;
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            btnMainBar.Text = "Fee Schedule";
            _Parent = this.MdiParent;
            _FormName = this.Name;
            DomainContext objContext = new DomainContext(new ManageFees());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULES);
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,Class,Year";

            grdMain.Columns[1].Width = 300;
            grdMain.Columns[2].Width =300;
            grdMain.Columns[3].Width = 175;
            grdMain.Columns[0].Visible = false;
            objForm.cmbFind.Items.Clear();
            objForm.cmbFind.Items.Add("               ---Select One---     ");
            objForm.cmbFind.Items.Add("Institute Name");
            objForm.cmbFind.Items.Add("Branch Name");
            objForm.cmbFind.Items.Add("Class");
            objForm.cmbFind.Items.Add("Year");
            objForm.cmbFind.SelectedIndex = 0;

           this.WindowState = FormWindowState.Maximized;
        }
    }
}
