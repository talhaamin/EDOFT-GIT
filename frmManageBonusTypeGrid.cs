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
    public partial class frmManageBonusTypeGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageBonusTypeGrid()
        {
            InitializeComponent();
        }

        private void frmManageBonusTypeGrid_Load(object sender, EventArgs e)
        {
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Bonus Type";
            DomainContext objContext = new DomainContext(new ManageEmployee());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.BONUSTYPE, DomainMapper.GET_BONUSTYPES);
            this.ParentForm.Tag = "Bonus Type";
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 1)
                { grdMain.Columns[i].Visible = false; }
                else
                {                                           
                            grdMain.Columns[i].Width = 895 ;
                                        
                }
            }
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageBonusTypeGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
