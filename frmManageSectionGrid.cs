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
    public partial class frmManageSectionGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageSectionGrid()
        {
            InitializeComponent();
        }

        private void frmManageSectionGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 4;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Sections";
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTIONS);
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 1 && i != 2 && i != 3 && i != 4)
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 878 / 4;
                }
            }
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,Class,Section";
            objForm1.cmbFind.Items.Add("               ---Select One---     ");
            objForm1.cmbFind.Items.Add("Institute Name");
            objForm1.cmbFind.Items.Add("Branch Name");
            objForm1.cmbFind.SelectedIndex = 0;
            this.WindowState = FormWindowState.Maximized;
           
        }

        private void frmManageSectionGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
