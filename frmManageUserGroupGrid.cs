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
    public partial class frmManageUserGroupGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageUserGroupGrid()
        {
            InitializeComponent();
        }

        private void frmManageUserGroupGrid_Load(object sender, EventArgs e)
        {
            lblGrid.Text = "User Group";
            DomainContext objContext = new DomainContext(new ManageStudent());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.USERGROUP, DomainMapper.GET_USERGROUPS);
            this.ParentForm.Tag = GetColumns();
        }
    }
}
