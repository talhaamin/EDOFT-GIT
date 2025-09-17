using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageResultsGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageResultsGrid()
        {
            InitializeComponent();
        }

        private void frmManageResultsGrid_Load(object sender, EventArgs e)
        {
            btnMainBar.Text = "Results";
        }

        private void frmManageResultsGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
