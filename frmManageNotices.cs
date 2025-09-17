using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageNotices : EdoftExpress.frmTemplateDetail
    {
        public frmManageNotices()
        {
            InitializeComponent();
        }

        private void frmManageNotices_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
