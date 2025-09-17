using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmManageFeesGrid : EdoftExpress.frmTemplateGrid 
    {
        public frmManageFeesGrid()
        {
            InitializeComponent();
        }

        private void frmManageFeesGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 13;
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            btnMainBar.Text = "Fees";
            _Parent = this.MdiParent;
            _FormName = this.Name;
            DomainContext objContext = new DomainContext(new ManageFees());
            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
           
            chkCol.HeaderText = "Verify";
            chkCol.Width = 40;
           
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENTS);
            grdMain.Columns.Add(chkCol);
            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
            {
                grdMain[11, iLoop].Value = Convert.ToBoolean(grdMain[10, iLoop].Value);

            }

            grdMain.Columns[0].Visible = false;
            grdMain.Columns[10].Visible = false;
            grdMain.Columns[1].Width = 80;
            grdMain.Columns[4].Width = 50;
           



            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,G.R #,Depositer Name,Payment Date,Reciept No";
            objForm.cmbFind.Items.Clear();
            objForm.cmbFind.Items.Add("               ---Select One---     ");
            objForm.cmbFind.Items.Add("Institute Name");
            objForm.cmbFind.Items.Add("Branch Name");
            objForm.cmbFind.Items.Add("G.R #");
            objForm.cmbFind.Items.Add("Payment Date");
            objForm.cmbFind.Items.Add("Reciept No");
       
            //if (grdMain.RowCount > 0)
            //{
            //    EdoftExpress.GlobalVariabel.MaxGRNOF = grdMain[8, 0].Value.ConvertDecimal();
            //    EdoftExpress.GlobalVariabel.MaxRecieptNo = grdMain[10, 0].Value.ConvertDecimal();
            //}
            objForm.cmbFind.SelectedIndex = 0;
            this.WindowState = FormWindowState.Maximized;

           
        }

        private void frmManageFeesGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
