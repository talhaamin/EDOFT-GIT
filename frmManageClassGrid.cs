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
    public partial class frmManageClassGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageClassGrid()
        {
            InitializeComponent();
        }

        private void frmManageClassGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 3;
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Classes";
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES);
            
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 3 && i != 4 && i != 5 && i != 6 && i != 7 && i != 8 )
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 876 / 6;
                }
            }
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,Class,No of Student/Class";
            objForm.cmbFind.Items.Add("               ---Select One---     ");
            objForm.cmbFind.Items.Add("Institute Name");
            objForm.cmbFind.Items.Add("No of Student/Class");
            objForm.cmbFind.SelectedIndex = 0;
            if (grdMain.RowCount > 0)
            {
                objForm.numUpDownMax.Maximum = grdMain[10, 0].Value.ConvertDecimal();
                objForm.numUpDownMin.Minimum = grdMain[11, 0].Value.ConvertDecimal();
                objForm.numUpDownMax.Value = grdMain[10, 0].Value.ConvertDecimal();
                objForm.numUpDownMin.Value = grdMain[11, 0].Value.ConvertDecimal();
            }
               this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageClassGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
