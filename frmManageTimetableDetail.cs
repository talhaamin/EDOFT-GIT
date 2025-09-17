using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmManageTimetableDetail : EdoftExpress.frmTemplateDetail
    {
        public frmManageTimetableDetail()
        {
            InitializeComponent();
        }

        private void frmManageTimetableDetail_Load(object sender, EventArgs e)
        {
            MainWindow objForm = (MainWindow)this.ParentForm;
            EdoftExpress.Utility.GUIUtility.IsDetailOpen = 1;
            objForm.spltPanelMiddle.SplitterDistance = 250;

            btnMainBar.Text = "Timetable";
        }

        private void frmManageTimetableDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want save?", "Edoft SaveDialogBox", MessageBoxButtons.YesNoCancel) == DialogResult.Cancel)
            {
                e.Cancel = true;
                EdoftExpress.Utility.GUIUtility.result = DialogResult.Cancel;
            }
            else
            {
                EdoftExpress.Utility.GUIUtility.result = DialogResult.No;
                EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
            }
        }
    }
}
