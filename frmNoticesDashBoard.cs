using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmNoticesDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        // Form frm = new MainWindow();
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        public frmNoticesDashBoard()
        {
            InitializeComponent();
        }

        private void frmNoticesDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Notices";
            objfrm.lblUpHeading.Text = "Notices";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubTaskNotice.BringToFront();
            objForm = new frmInstituteDashBoard();
            this.WindowState = FormWindowState.Maximized;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            //tlbDetail.Hide();
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }

        private void btnNotice_MouseEnter(object sender, EventArgs e)
        {
            this.btnNotice.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnNotice_MouseLeave(object sender, EventArgs e)
        {
            this.btnNotice.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnCircular_MouseEnter(object sender, EventArgs e)
        {
            this.btnCircular.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnCircular_MouseLeave(object sender, EventArgs e)
        {
            this.btnCircular.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnLetter_MouseEnter(object sender, EventArgs e)
        {
            this.btnLetter.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnLetter_MouseLeave(object sender, EventArgs e)
        {
            this.btnLetter.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnNotice_Click(object sender, EventArgs e)
        {
            try
            {
                frmFeeNotices objForm1 = new frmFeeNotices();
                objForm1.btnMainBar.Text = "Notices";
                objForm1.lblFeesNotice.Text = "Notices";
                objForm1.MdiParent = _Parent;
                objForm1.Show();
           
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCircular_Click(object sender, EventArgs e)
        {
            try
            {
                frmFeeNotices objForm1 = new frmFeeNotices();
                objForm1.btnMainBar.Text = "Circular";
                objForm1.lblFeesNotice.Text = "Circular";
                objForm1.tbpNotice1.Text = "Circular";
                objForm1.MdiParent = _Parent;
                objForm1.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLetter_Click(object sender, EventArgs e)
        {
            frmFeeReminderLetter objForm1 = new frmFeeReminderLetter();
            objForm1.btnMainBar.Text = "Letter";
            objForm1.lblAddNewLetter.Text = "Letter";
            objForm1.MdiParent = _Parent;
            objForm1.Show();
        }
    }
}
