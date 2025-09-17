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
    public partial class frmManageInstituteGrid : EdoftExpress.frmTemplateGrid
    {
       
        
        public frmManageInstituteGrid()
        {
            InitializeComponent();
        }

        private void frmManageInstituteGrid_Load(object sender, EventArgs e)
        {
            
            //objForm.spltPanelMiddle.SplitterDistance = 102;
            EdoftExpress.Utility.GUIUtility.FormOpen = 1;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Institute";
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grdMain.DataSource=objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS);
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;


            grdMain.Columns[0].Visible = false;
             grdMain.Columns[1].Width =377;
             grdMain.Columns[2].Width = 200;
             grdMain.Columns[3].Width = 300;
             grdMain.Columns[3].Width = 200;
            
          


            this.WindowState = FormWindowState.Maximized;
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Website,Email,Phone";
                objForm1.cmbFind.Items.Add("               ---Select One---     ");
                objForm1.cmbFind.SelectedIndex = 0;
            
        }

        private void frmManageInstituteGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
           
        }
    }
}
