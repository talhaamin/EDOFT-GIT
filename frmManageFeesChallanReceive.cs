using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;
using System.Linq;
namespace EdoftExpress
{
    public partial class frmManageFeesChallanReceive : EdoftExpress.frmTemplateDetail
    { bool bLoad = false;
    DALDataContext Context = new DALDataContext();
        public frmManageFeesChallanReceive()
        {
            InitializeComponent();
        }
        ArrayList SerialList = new ArrayList();
      
        private void frmManageFeesChallanReceive_Load(object sender, EventArgs e)
        {

            try
            {
                this.WindowState = FormWindowState.Maximized;
                btnMainBar.Text = "Fees Challan Receiving";
                BindCombo();
                cmbIssueDate.DisplayMember = "IssueDate";
                cmbClassSec.DisplayMember = "ClassSection";
                cmbClassSec.ValueMember = "SectionId";
                cmbDate.DisplayMember = "ReceiveTime";

                grdReceiveFeesByS.Rows.Clear();

                cmbClassSec.DataSource = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue)).Select(t => new { ClassSection = t.StudentProfile.Section.Class.ClassName + t.StudentProfile.Section.SectionName, t.StudentProfile.Section.SectionId }).Distinct().ToList();
                cmbIssueDate.DataSource = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue)).Select(t => new { t.IssueDate }).Distinct().OrderByDescending(r => r.IssueDate).ToList();


                var result = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue) && s.IssueDate == Convert.ToDateTime(cmbIssueDate.Text) && s.Paid == "Not Paid").OrderByDescending(q => q.IssueDate).Distinct().ToList();

                for (int iRow = 0; iRow < result.Count; iRow++)
                {
                    grdReceiveFeesByS.Rows.Add();
                    grdReceiveFeesByS[1, iRow].Value = "Copy";
                    grdReceiveFeesByS[2, iRow].Value = result[iRow].Serial;
                    grdReceiveFeesByS[3, iRow].Value = result[iRow].IssueDate;
                    grdReceiveFeesByS[4, iRow].Value = result[iRow].StudentProfile.FirstName;
                    grdReceiveFeesByS[5, iRow].Value = result[iRow].StudentProfile.FatherName;
                    grdReceiveFeesByS[6, iRow].Value = result[iRow].StudentProfile.Section.Class.ClassName;
                    grdReceiveFeesByS[7, iRow].Value = result[iRow].StudentProfile.Section.SectionName;
                    grdReceiveFeesByS[8, iRow].Value = result[iRow].StudentProfile.RollNo;
                    var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                    grdReceiveFeesByS[9, iRow].Value = total[0].TotalAmount;

                }




                //  var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.Paid=="Paid").Distinct().ToList();
                // FillRecieveList(result1);


                bLoad = true;
            }

            catch (Exception ex)
            { 
            
            }
        }

        void BindCombo()
        {
            cmbInstituteH.DisplayMember = EntityMapper.School.NAME;
            cmbInstituteH.ValueMember = EntityMapper.School.SCHOOLID;
            cmbInstituteSec.DisplayMember = EntityMapper.School.NAME;
            cmbInstituteSec.ValueMember = EntityMapper.School.SCHOOLID;

            cmbBranchH.DisplayMember = EntityMapper.Branch.BRANCHNAME;
            cmbBranchH.ValueMember = EntityMapper.Branch.BRANCHID;
            cmbBranchSec.DisplayMember=EntityMapper.Branch.BRANCHNAME;
            cmbBranchSec.ValueMember = EntityMapper.Branch.BRANCHID;
                
            cmbSession.DisplayMember = EntityMapper.Session.DESCRIPTION;
           
            try
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());
                DomainContext objContext1 = new DomainContext(new ManageInstitute());
                             
                cmbInstituteH.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstituteH.SelectedValue));
                cmbBranchH.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                
                cmbInstituteSec.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstituteSec.SelectedValue));
                cmbBranchSec.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                
                objContext.AddField(EntityMapper.Session.BRANCHID,Convert.ToInt32(cmbBranchSec.SelectedValue));
                cmbSession.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_BRANCHID);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



            
        }

     

        private void grdReceiveFeesByRNo_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {

            if (e.RowIndex == -1)
            {
                // fill gradient background
                Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                e.CellBounds, Color.FromArgb(220, 235, 254), Color.FromArgb(177, 211, 255),
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                gradientBrush.Dispose();

                //// paint rest of cell
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                DataGridViewPaintParts.ContentForeground);
                e.Handled = true;

            }
        }

    

        private void btnDuplicate_Click(object sender, EventArgs e)
        {
            try
            {

                GlobalVariabel.SerialList = new ArrayList();
                GlobalVariabel.SerialList.AddRange(SerialList); 
                frmFeesChallanDuplicate objForm = new frmFeesChallanDuplicate();
                objForm.ShowDialog();

            }
            catch (Exception ex)
            {

            }
        }

      

     

      


       
        private void cmbClassSec_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                grdReceiveFeesByS.Rows.Clear();
                cmbIssueDate.DataSource = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue)).Select(t => new { t.IssueDate }).Distinct().OrderByDescending(r => r.IssueDate).ToList();
               // var result = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue)).OrderByDescending(q => q.IssueDate).ToList();
                var result = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue) && s.IssueDate == Convert.ToDateTime(cmbIssueDate.Text) && s.Paid == "Not Paid").OrderByDescending(q => q.IssueDate).Distinct().ToList();
                for (int iRow = 0; iRow < result.Count; iRow++)
                {
                    grdReceiveFeesByS.Rows.Add();
                    grdReceiveFeesByS[1, iRow].Value = "Copy";
                    grdReceiveFeesByS[2, iRow].Value = result[iRow].Serial;
                    grdReceiveFeesByS[3, iRow].Value = result[iRow].IssueDate;
                    grdReceiveFeesByS[4, iRow].Value = result[iRow].StudentProfile.FirstName;
                    grdReceiveFeesByS[5, iRow].Value = result[iRow].StudentProfile.FatherName;
                    grdReceiveFeesByS[6, iRow].Value = result[iRow].StudentProfile.Section.Class.ClassName;
                    grdReceiveFeesByS[7, iRow].Value = result[iRow].StudentProfile.Section.SectionName;
                    grdReceiveFeesByS[8, iRow].Value = result[iRow].StudentProfile.RollNo;
                    var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                    grdReceiveFeesByS[9, iRow].Value = total[0].TotalAmount;

                }
            }
            catch (Exception ex)
            {

            }

        }

     

        private void cmbIssueDate_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {

                grdReceiveFeesByS.Rows.Clear();
                var result = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue) && s.IssueDate == Convert.ToDateTime(cmbIssueDate.Text) && s.Paid == "Not Paid").OrderByDescending(q => q.IssueDate).Distinct().ToList();
                for (int iRow = 0; iRow < result.Count; iRow++)
                {
                    grdReceiveFeesByS.Rows.Add();
                    grdReceiveFeesByS[1, iRow].Value = "Copy";
                    grdReceiveFeesByS[2, iRow].Value = result[iRow].Serial;
                    grdReceiveFeesByS[3, iRow].Value = result[iRow].IssueDate;
                    grdReceiveFeesByS[4, iRow].Value = result[iRow].StudentProfile.FirstName;
                    grdReceiveFeesByS[5, iRow].Value = result[iRow].StudentProfile.FatherName;
                    grdReceiveFeesByS[6, iRow].Value = result[iRow].StudentProfile.Section.Class.ClassName;
                    grdReceiveFeesByS[7, iRow].Value = result[iRow].StudentProfile.Section.SectionName;
                    grdReceiveFeesByS[8, iRow].Value = result[iRow].StudentProfile.RollNo;
                    var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                    grdReceiveFeesByS[9, iRow].Value = total[0].TotalAmount;

                }
            }
            catch (Exception ex)
            {

            }
        }

        private void btnDuplicateS_Click(object sender, EventArgs e)
        {
            try
            {

                GlobalVariabel.SerialList = new ArrayList();
                GlobalVariabel.SerialList.AddRange(SerialList);
                frmFeesChallanDuplicate objForm = new frmFeesChallanDuplicate();
                objForm.ShowDialog();

            }
            catch (Exception ex)
            {

            }
        }

        private void grdReceiveFeesByS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                GlobalVariabel.SerialList = new ArrayList();
                GlobalVariabel.SerialList.Add(Convert.ToInt32(grdReceiveFeesByS[2, e.RowIndex].Value));
                frmFeesChallanDuplicate objForm = new frmFeesChallanDuplicate();
                objForm.ShowDialog();

            }

        }

        private void grdReceiveFeesByS_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            lblInstitute.Focus();
            if (bLoad)
            {
                if (e.ColumnIndex == 0)
                {
                    if (Convert.ToBoolean(grdReceiveFeesByS[0, e.RowIndex].Value))
                    {
                        if (!SerialList.Contains(Convert.ToInt32(grdReceiveFeesByS[2, e.RowIndex].Value)))
                        {
                            SerialList.Add(Convert.ToInt32(grdReceiveFeesByS[2, e.RowIndex].Value));
                        }

                    }

                    else if (!Convert.ToBoolean(grdReceiveFeesByS[0, e.RowIndex].Value))
                    {
                        if (SerialList.Contains(Convert.ToInt32(grdReceiveFeesByS[2, e.RowIndex].Value)))
                        {
                            SerialList.Remove(Convert.ToInt32(grdReceiveFeesByS[2, e.RowIndex].Value));
                        }

                    }

                }
            }
        }

        private void txtSerialS_TextChanged(object sender, EventArgs e)
        {
            grdReceiveFeesByS.Rows.Clear();
            var result = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.Serial.ToString().StartsWith(txtSerialS.Text) && s.Paid=="Not Paid").ToList();
            for (int iRow = 0; iRow < result.Count; iRow++)
            {
                grdReceiveFeesByS.Rows.Add();
                grdReceiveFeesByS[1, iRow].Value = "Copy";
                grdReceiveFeesByS[2, iRow].Value = result[iRow].Serial;
                grdReceiveFeesByS[3, iRow].Value = result[iRow].IssueDate;
                grdReceiveFeesByS[4, iRow].Value = result[iRow].StudentProfile.FirstName;
                grdReceiveFeesByS[5, iRow].Value = result[iRow].StudentProfile.FatherName;
                grdReceiveFeesByS[6, iRow].Value = result[iRow].StudentProfile.Section.Class.ClassName;
                grdReceiveFeesByS[7, iRow].Value = result[iRow].StudentProfile.Section.SectionName;
                grdReceiveFeesByS[8, iRow].Value = result[iRow].StudentProfile.RollNo;
                var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                grdReceiveFeesByS[9, iRow].Value = total[0].TotalAmount;

            }
            txtSerialS.Focus();
        }

        private void btnReceiveS_Click(object sender, EventArgs e)
        {
            lblInstitute.Focus();
            
            try
            {
                int[] Serials = new int[SerialList.Count];
                for (int iCount = 0; iCount < SerialList.Count; iCount++)
                {
                    Serials[iCount] = Convert.ToInt32(SerialList[iCount]);
                }

                var result = Context.FeesVouchers.Where(s => Serials.Contains(Convert.ToInt32(s.Serial))).ToList();
                for (int iLoop = 0; iLoop < result.Count; iLoop++)
                {
                    result[iLoop].Paid = "Paid";
                    result[iLoop].ReceiveTime = DateTime.Now.ToShortDateString();
                  
                }
                var result1 = Context.FeesVoucherSerials.Where(s => Serials.Contains(Convert.ToInt32(s.Serial))).ToList();
                for (int iLoop = 0; iLoop < result1.Count; iLoop++)
                {
                    var result2 = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result1[iLoop].Serial)).ToList();
                    var student = Context.StudentProfiles.Where(q => q.StudentId == Convert.ToInt32(result1[iLoop].StudentId)).Single();
                    student.Balance = student.Balance - result2[0].TotalAmount;
                    result1[iLoop].Paid = "Paid";
                    result1[iLoop].ReceiveTime = DateTime.Now.ToShortDateString();
                    result1[iLoop].Total = result2[0].TotalAmount;
                 
                }
                Context.SubmitChanges();
                txtSerialS_TextChanged(sender, e);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmManageFeesChallanReceive_FormClosing(object sender, FormClosingEventArgs e)
        {
            Context = null;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            grdRecieptList.Rows.Clear();
            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.Paid == "Paid").Distinct().OrderByDescending(t=>t.IssueDate).ToList();
            FillRecieveList(result1);
        }

        private void cmbDate_SelectionChangeCommitted(object sender, EventArgs e)
        {
            grdRecieptList.Rows.Clear();
            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.Paid == "Paid" && s.ReceiveTime== Convert.ToString(cmbDate.Text)).Distinct().ToList();
            for (int iRow = 0; iRow < result1.Count; iRow++)
            {
                grdRecieptList.Rows.Add();
                grdRecieptList[0, iRow].Value = result1[iRow].StudentProfile.Section.Class.ClassName;
                grdRecieptList[1, iRow].Value = result1[iRow].StudentProfile.Section.SectionName;
                grdRecieptList[2, iRow].Value = result1[iRow].Serial;
                grdRecieptList[3, iRow].Value = result1[iRow].IssueDate;
                grdRecieptList[4, iRow].Value = result1[iRow].StudentProfile.FirstName;
                grdRecieptList[5, iRow].Value = result1[iRow].StudentProfile.FatherName;
                grdRecieptList[6, iRow].Value = result1[iRow].StudentProfile.RollNo;

                var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result1[iRow].Serial)).ToList();
                grdRecieptList[7, iRow].Value = total[0].TotalAmount;
                grdRecieptList[8, iRow].Value = result1[iRow].ReceiveTime;

            }
        }


        void FillRecieveList(IList<FeesVoucherSerial> result1)
        {
            var r = result1.Select(t => new { t.ReceiveTime }).Distinct().ToList();
            cmbDate.DataSource = r;
            for (int iRow = 0; iRow < result1.Count; iRow++)
            {
                grdRecieptList.Rows.Add();
                grdRecieptList[0, iRow].Value = result1[iRow].StudentProfile.Section.Class.ClassName;
                grdRecieptList[1, iRow].Value = result1[iRow].StudentProfile.Section.SectionName;
                grdRecieptList[2, iRow].Value = result1[iRow].Serial;
                grdRecieptList[3, iRow].Value = result1[iRow].IssueDate;
                grdRecieptList[4, iRow].Value = result1[iRow].StudentProfile.FirstName;
                grdRecieptList[5, iRow].Value = result1[iRow].StudentProfile.FatherName;
                grdRecieptList[6, iRow].Value = result1[iRow].StudentProfile.RollNo;

                var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result1[iRow].Serial)).ToList();
                grdRecieptList[7, iRow].Value = total[0].TotalAmount;
                grdRecieptList[8, iRow].Value = result1[iRow].ReceiveTime;

            }
        
        }

        private void tbcFeesChallan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbcFeesChallan.SelectedIndex==1)
            {
            btnRefresh_Click(sender,e);
            }
        }

        private void cmbInstituteSec_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstituteSec.SelectedValue));
                cmbBranchSec.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                objContext.AddField(EntityMapper.Session.BRANCHID, Convert.ToInt32(cmbBranchSec.SelectedValue));
                cmbSession.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_BRANCHID);
                cmbClassSec_SelectionChangeCommitted(sender, e);

              //  BindReceieveList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cmbBranchSec_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

              
                objContext.AddField(EntityMapper.Session.BRANCHID, Convert.ToInt32(cmbBranchSec.SelectedValue));
                cmbSession.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_BRANCHID);
                cmbClassSec_SelectionChangeCommitted(sender, e);
                // BindReceieveList();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbInstituteH_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstituteH.SelectedValue));
                cmbBranchH.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                btnRefresh_Click(sender, e);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cmbBranchH_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnRefresh_Click(sender, e);
        }

        void BindReceieveList()
        {


            cmbClassSec.DataSource = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue)).Select(t => new { ClassSection = t.StudentProfile.Section.Class.ClassName + t.StudentProfile.Section.SectionName, t.StudentProfile.Section.SectionId }).Distinct().ToList();
            cmbIssueDate.DataSource = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue)).Select(t => new { t.IssueDate }).Distinct().OrderByDescending(r => r.IssueDate).ToList();


            var result = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClassSec.SelectedValue) && s.IssueDate == Convert.ToDateTime(cmbIssueDate.Text) && s.Paid == "Not Paid").OrderByDescending(q => q.IssueDate).Distinct().ToList();

            for (int iRow = 0; iRow < result.Count; iRow++)
            {
                grdReceiveFeesByS.Rows.Add();
                grdReceiveFeesByS[1, iRow].Value = "Copy";
                grdReceiveFeesByS[2, iRow].Value = result[iRow].Serial;
                grdReceiveFeesByS[3, iRow].Value = result[iRow].IssueDate;
                grdReceiveFeesByS[4, iRow].Value = result[iRow].StudentProfile.FirstName;
                grdReceiveFeesByS[5, iRow].Value = result[iRow].StudentProfile.FatherName;
                grdReceiveFeesByS[6, iRow].Value = result[iRow].StudentProfile.Section.Class.ClassName;
                grdReceiveFeesByS[7, iRow].Value = result[iRow].StudentProfile.Section.SectionName;
                grdReceiveFeesByS[8, iRow].Value = result[iRow].StudentProfile.RollNo;
                var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                grdReceiveFeesByS[9, iRow].Value = total[0].TotalAmount;

            }
        }
       

        

     
    }
}
