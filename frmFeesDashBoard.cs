using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmFeesDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        public frmFeesDashBoard()
        {
            InitializeComponent();
        }

        private void frmFeesDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Fees";
            objfrm.lblUpHeading.Text = "Fees";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubtaskFees.BringToFront();
            objForm = new frmFeesDashBoard();
            this.WindowState = FormWindowState.Maximized;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            //tlbDetail.Hide();
        
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }

        private void btnDashFees_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashFees.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashFees_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashFees.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashPaymentType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashPaymentType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashPaymentType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashPaymentType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashFeesType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashFeesType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashFeesType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashFeesType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashFees_Click(object sender, EventArgs e)
        {
            //EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesGrid), _Parent, ref objForm);
           // objfrm.cmbFind.Items.AddRange(new object[] { "Institute Name","Branch Name","Department Name","G.R No","Depositer Name","Payment Date","Reciept No","Bank Branch" }); 
        }

        private void btnDashPaymentType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManagePaymentTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Payment Type" }); 
        }

        private void btnDashFeesType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Fees Type" }); 
        }

        private void btnDashFeesGeneral_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 0;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesDetail), _Parent, ref objForm);
        }

        private void btnDashPayOrder_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 1;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesDetail), _Parent, ref objForm);
        }

        private void btnDashFeesSchedule_Click(object sender, EventArgs e)
        {
            //EdoftExpress.Utility.GUIUtility.ShowForm(typeof(FrmManageFeesScheduleGrid), _Parent, ref objForm);
        }

        
       
        private void btnDashFeesSchedule_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashFeesSchedule.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashFeesSchedule_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashFeesSchedule.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnFeesChallan_MouseEnter(object sender, EventArgs e)
        {
            this.btnFeesChallanDistribution.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnFeesChallan_MouseLeave(object sender, EventArgs e)
        {
            this.btnFeesChallanDistribution.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnFeesChallan_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(FrmFeesChallanDetail), _Parent, ref objForm);
        }

        private void btnFeesChallanReceiving_MouseEnter(object sender, EventArgs e)
        {
            this.btnFeesChallanReceiving.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnFeesChallanReceiving_MouseLeave(object sender, EventArgs e)
        {
            this.btnFeesChallanReceiving.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnFeesChallanHistory_MouseEnter(object sender, EventArgs e)
        {
            this.btnFeesChallanHistory.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnFeesChallanHistory_MouseLeave(object sender, EventArgs e)
        {
            this.btnFeesChallanHistory.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnFeesReport_MouseEnter(object sender, EventArgs e)
        {
            this.btnFeesReport.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnFeesReport_MouseLeave(object sender, EventArgs e)
        {
            this.btnFeesReport.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashFeesDiscount_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashFeesDiscount.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashFeesDiscount_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashFeesDiscount.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;

        }

        private void btnDashFeesReminder_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashFeesReminder.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashFeesReminder_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashFeesReminder.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashFeesNotices_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashFeesNotices.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashFeesNotices_MouseLeave(object sender, EventArgs e)
        {
            
            this.btnDashFeesNotices.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

       

        private void btnFeesChallanReceiving_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesChallanReceive), _Parent, ref objForm);
        }

        private void btnFeesChallanHistory_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesCollectionHistory), _Parent, ref objForm);
        }

        private void btnFeesReport_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeesReports), _Parent, ref objForm);
        }

        private void btnDashFeesDiscount_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmStudentFeesDiscount), _Parent, ref objForm);
        }

        private void btnDashFeesReminder_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeeReminderLetter), _Parent, ref objForm);
        }

        //private void btnDashFeesClearance_Click(object sender, EventArgs e)
        //{
        //    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeesClearanceLetter), _Parent, ref objForm);
        //}

        private void btnDashFeesNotices_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeeNotices), _Parent, ref objForm);
        }

      

      

       

      

      
    }
}
