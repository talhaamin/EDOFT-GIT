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
    public partial class frmManageShiftTypeGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageShiftTypeGrid()
        {
            InitializeComponent();
        }

        private void frmManageShiftTypeGrid_Load(object sender, EventArgs e)
        {
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Shift Type";
           // DomainContext objContext = new DomainContext(new ManageEmployee());
         //   grdMain.DataSource = objContext.Load(EntityMapper.Entities.s, DomainMapper.GET_BONUSTYPES);
           // this.ParentForm.Tag = GetColumns();
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
