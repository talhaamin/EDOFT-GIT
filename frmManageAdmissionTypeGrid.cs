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
    public partial class frmManageAdmissionTypeGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageAdmissionTypeGrid()
        {
            InitializeComponent();
        }

        private void frmManageAdmissionTypeGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 12;
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Admission Type";
            DomainContext objContext = new DomainContext(new ManageStudent());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.ADMISSIONTYPE, DomainMapper.GET_ADMISSIONTYPES);
            this.ParentForm.Tag = "Admission Type";
            grdMain.Columns["Active"].Visible = false;
            grdMain.Columns["CreatedBy"].Visible = false;
            grdMain.Columns["CreatedOn"].Visible = false;
            grdMain.Columns["ModifiedBy"].Visible = false;
            grdMain.Columns["ModifiedOn"].Visible = false;
            this.WindowState = FormWindowState.Maximized;
            for (int i = 0; i < 2; i++)
            {

                {
                    grdMain.Columns[i].Width = 895 / 2;
                }
            }
        }

        private void frmManageAdmissionTypeGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
