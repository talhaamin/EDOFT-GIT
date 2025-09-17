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
    public partial class frmManageFeesTypeGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageFeesTypeGrid()
        {
            InitializeComponent();
        }

        private void frmManageFeesTypeGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 10;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Fees Type";
            DomainContext objContext = new DomainContext(new ManageEmployee());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPES);
            
            grdMain.Columns[0].Visible = false;
            grdMain.Columns[8].Visible = false;
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                
               
               
                    grdMain.Columns[i].Width = 895/5;
                
            }

            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,Class,Fees Type,Classification,Amount";
            objForm1.cmbFind.Items.Clear();
            objForm1.cmbFind.Items.Add("               ---Select One---     ");
            objForm1.cmbFind.Items.Add("Institute Name");
            objForm1.cmbFind.Items.Add("Branch Name");
            objForm1.cmbFind.Items.Add("Class");
            objForm1.cmbFind.Items.Add("Classification");
            objForm1.cmbFind.Items.Add("Amount");
            if (grdMain.RowCount > 0)
            {
                EdoftExpress.GlobalVariabel.MaxAmount = grdMain[8, 0].Value.ConvertDecimal();
            }
           
            objForm1.cmbFind.SelectedIndex = 0;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageFeesTypeGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
