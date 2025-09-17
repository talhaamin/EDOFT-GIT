using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageAppraisalTypeDetail : EdoftExpress.frmTemplateDetail
    {
        public frmManageAppraisalTypeDetail()
        {
            InitializeComponent();
        }

        private void frmManageAppraisalTypeDetail_Load(object sender, EventArgs e)
        {
            MainWindow objForm = (MainWindow)this.ParentForm;
            if (EdoftExpress.Utility.GUIUtility.popup != 1)
            {
                objForm.spltPanelMiddle.Panel2Collapsed = true;
                this.WindowState = FormWindowState.Maximized;
            }
            EdoftExpress.Utility.GUIUtility.IsDetailOpen = 1;
            btnMainBar.Text = "Appraisal Type";
        }

        private void frmManageAppraisalTypeDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];
            if (MessageBox.Show("Do you want save?", "Edoft SaveDialogBox", MessageBoxButtons.YesNoCancel) == DialogResult.Cancel)
            {
                e.Cancel = true;
                EdoftExpress.Utility.GUIUtility.result = DialogResult.Cancel;
            }
            else
            {
                EdoftExpress.Utility.GUIUtility.result = DialogResult.No;
                objForm.Enabled = true;
                EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
            }
        }
    }
}
