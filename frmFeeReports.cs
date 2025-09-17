using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmFeeReports : EdoftExpress.frmTemplateDetail
    {
        public frmFeeReports()
        {
            InitializeComponent();
        }

        private void frmFeeReports_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
