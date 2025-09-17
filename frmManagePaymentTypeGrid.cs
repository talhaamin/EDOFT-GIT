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
    public partial class frmManagePaymentTypeGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManagePaymentTypeGrid()
        {
            InitializeComponent();
        }

        private void frmManagePaymentTypeGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 11;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Payment Type";
            DomainContext objContext = new DomainContext(new ManageEmployee());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPES);
            this.ParentForm.Tag = "               ---Select One---     ,Payment Type";
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 1)
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 895;
                }
            }
            objForm1.cmbFind.Items.Clear();
            objForm1.cmbFind.Items.Add("               ---Select One---     ");

            objForm1.cmbFind.SelectedIndex = 0;

            this.WindowState = FormWindowState.Maximized;

        }

        private void frmManagePaymentTypeGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
