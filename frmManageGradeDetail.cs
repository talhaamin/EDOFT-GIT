using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageGradeDetail : EdoftExpress.frmTemplateDetail
    {
        public frmManageGradeDetail()
        {
            InitializeComponent();
        }

        private void frmManageGradeDetail_Load(object sender, EventArgs e)
        {
            btnMainBar.Text = "Grade";
            EdoftExpress.Utility.GUIUtility.IsDetailOpen = 1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (EdoftExpress.Utility.GUIUtility.popup == 1)
            {
                MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];
                this.Close();
                objForm.Enabled = true;
                EdoftExpress.Utility.GUIUtility.popup = 0;
            }
        }

        private void frmManageGradeDetail_FormClosing(object sender, FormClosingEventArgs e)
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
                EdoftExpress.Utility.GUIUtility.IsDetailOpen = 1;
            }
        }
    }
}
