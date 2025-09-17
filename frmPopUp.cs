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
    
    public partial class frmPopUp : Form
    {
        bool Saved = true;
        public frmPopUp()
        {
            InitializeComponent();
        }

        private void frmPopUp_Load(object sender, EventArgs e)
        {
           
        }

        private void frmPopUp_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];
            DialogResult result = new DialogResult();

            if (!Saved)
            {
              result =  MessageBox.Show("Do you want save?", "Edoft Save DialogBox", MessageBoxButtons.YesNoCancel) ;
                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }

                else if (result == DialogResult.Yes)
                {
                    EdoftExpress.GlobalVariabel.Item = txtAdd.Text;
                }
                else
                {
                    EdoftExpress.GlobalVariabel.Item = string.Empty;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAdd_TextChanged(object sender, EventArgs e)
        {
            Saved = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EdoftExpress.GlobalVariabel.Item = txtAdd.Text;
            this.Close();
        }
    }
}
