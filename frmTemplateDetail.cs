using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmTemplateDetail : Form
    {
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
   

        protected Form _Parent;
        protected string _FormName;
        public frmTemplateDetail()
        {
            InitializeComponent(); //EdoftExpress.Utility.GUIUtility.Box = 1; 
           // objfrm.penDateFind.Visible = false;
        }

        private void frmTemplateDetail_FormClosing(object sender, FormClosingEventArgs e)
        {


            //if (MessageBox.Show("Do you want save?", "", MessageBoxButtons.YesNo) == DialogResult.No)
            //{
            //    e.Cancel = true; 
            //}
            

        }

        private void frmTemplateDetail_Load(object sender, EventArgs e)
        {

        }

        private void tlbDetail_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        
    }
}
