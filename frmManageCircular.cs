using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageCircular : EdoftExpress.frmTemplateDetail
    {
        public frmManageCircular()
        {
            InitializeComponent();
        }

        private void frmManageCircular_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
