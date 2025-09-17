using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using System.Text.RegularExpressions;
using System.Linq;
using DomainLayer;
using DataLayer;
using Utility;
using Microsoft.Reporting.WinForms;

namespace EdoftExpress
{
    public partial class frmFeesManagement : EdoftExpress.frmTemplateDetail
    {
        public frmFeesManagement()
        {
            InitializeComponent();
        }
        DALDataContext Context = new DALDataContext();
        int Total;
        int Id = -1;
        private void grdVoucherIssue_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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

        private void frmFeesManagement_Load(object sender, EventArgs e)
        {

            try
            {
                this.WindowState = FormWindowState.Maximized;
                cmbInstitute.DataSource = Context.Schools.Select(t => t).ToList();
                cmbBranch.DataSource = Context.Branches.Where(s => s.SchoolId == Convert.ToInt32(cmbInstitute.SelectedValue)).Select(t => t).ToList();
                cmbClass.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();

                cmbClassD.DataSource = Context.Classes.Where(s => s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.ClassName, s.ClassesId }).ToList();
                cmbClassV.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassR.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassH.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassO.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassRe.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbMonth.SelectedIndex = DateTime.Today.Month - 1;
                cmbMonthR.SelectedIndex = DateTime.Today.Month - 1;
                numUDYear.Value = Convert.ToDecimal(DateTime.Today.Year);
                cmbMonthR.SelectedIndex = DateTime.Today.Month - 1;
                cmbMonthM.SelectedIndex = DateTime.Today.Month - 1;
                numUDR.Value = Convert.ToDecimal(DateTime.Today.Year);
                dtpkDueDate.Value = DateTime.Today.AddDays(9);
                cmbFeesType.SelectedIndex = 0;

                LoadGrid();
                LoadVoucherGrid();
                LoadTutionFeesGrid();
                LoadDiscountGrid();
                LoadRecieveGrid();
                var result = Context.Notices.Where(s => s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => s).ToList();
                if (result.Count > 0)
                {
                    cmbTitle.DataSource = result;
                    rtxtBody.Text = Convert.ToString(result[0].Body);
                    Id = Convert.ToInt32(result[0].NoticeId);
                    txtLetter.Text = Convert.ToString(result[0].Title);
                }
                cmbFeesTypeR.SelectedIndex = 0;
                cmbFrom.SelectedIndex = DateTime.Today.Month - 1;
                if (cmbFrom.SelectedIndex == 11)
                {
                    cmbTo.SelectedIndex = 0;
                }
                else
                {
                    cmbTo.SelectedIndex = DateTime.Today.Month;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
            this.rptFeesCollection.RefreshReport();
            this.rptOutStanding.RefreshReport();
            this.rptOutStanding.RefreshReport();
        }

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                cmbBranch.DataSource = Context.Branches.Where(s => s.SchoolId == Convert.ToInt32(cmbInstitute.SelectedValue)).Select(t => t).ToList();
                var result = Context.Notices.Where(s => s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => s).ToList();

                if (result.Count > 0)
                {
                    cmbTitle.DataSource = result;
                    rtxtBody.Text = Convert.ToString(result[0].Body);
                    Id = Convert.ToInt32(result[0].NoticeId);
                    txtLetter.Text = Convert.ToString(result[0].Title);
                }
                else
                {
                    cmbTitle.DataSource = null;
                    rtxtBody.Text = "";
                    Id = -1;
                    txtLetter.Text = "";
                }


                cmbClass.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassV.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassD.DataSource = Context.Classes.Where(s => s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.ClassName, s.ClassesId }).ToList();
                cmbClassR.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassH.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassO.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassRe.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                LoadGrid();
                LoadVoucherGrid();
                LoadTutionFeesGrid();
                LoadDiscountGrid();
                LoadRecieveGrid();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                var result = Context.Notices.Where(s => s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => s).ToList();
                if (result.Count > 0)
                {
                    cmbTitle.DataSource = result;
                    rtxtBody.Text = Convert.ToString(result[0].Body);
                    Id = Convert.ToInt32(result[0].NoticeId);
                    txtLetter.Text = Convert.ToString(result[0].Title);
                }
                else
                {
                    cmbTitle.DataSource = null;
                    rtxtBody.Text = "";
                    Id = -1;
                    txtLetter.Text = "";
                }
                cmbClass.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassV.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassD.DataSource = Context.Classes.Where(s => s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.ClassName, s.ClassesId }).ToList();
                cmbClassR.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassH.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassO.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                cmbClassRe.DataSource = Context.Sections.Where(s => s.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { ClassName = s.Class.ClassName + s.SectionName, s.SectionId }).ToList();
                LoadGrid();
                LoadVoucherGrid();
                LoadTutionFeesGrid();
                LoadDiscountGrid();
                LoadRecieveGrid();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }


        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbClassD_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDiscountGrid();
        }

        private void grdVoucherIssue_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void rdbtnClass_CheckedChanged(object sender, EventArgs e)
        {

            if (rdbtnClass.Checked)
            {
                cmbClass.Enabled = true;
                txtGRno.Enabled = false;
                rdbtnGRno.Checked = false;
                LoadGrid();

            }
        }

        private void rdbtnGRno_CheckedChanged(object sender, EventArgs e)
        {

            if (rdbtnGRno.Checked)
            {
                cmbClass.Enabled = false;
                txtGRno.Enabled = true;
                rdbtnClass.Checked = false;
                grdVoucherIssue.Rows.Clear();
            }

        }
        private void rdtClass_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtClass.Checked)
            {
                cmbClassD.Enabled = true;
                txtGRD.Enabled = false;
                rdtGR.Checked = false;
                LoadDiscountGrid();

            }
        }

        private void rdtGR_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtGR.Checked)
            {
                txtGRD.Enabled = true;
                cmbClassD.Enabled = false;
                rdtClass.Checked = false;
                grdFeesDiscount.Rows.Clear();
            }
        }




        private void txtGRno_TextChanged(object sender, EventArgs e)
        {
            try
            {

                grdVoucherIssue.Rows.Clear();
                if (txtGRno.Text != string.Empty)
                {
                    var result = Context.V_FeesManagements.Where(t => t.G_R__No_.ToString() == txtGRno.Text).Select(s => s).ToList();
                    for (int iCount = 0; iCount < result.Count; iCount++)
                    {

                        grdVoucherIssue.Rows.Add("Checked", result[iCount].StudentId, result[iCount].ClassesId, result[iCount].Student
                            , result[iCount].FatherName, result[iCount].Class, result[iCount].G_R__No_
                            , result[iCount].Discount, result[iCount].Amount, result[iCount].Payable, result[iCount].Arrears, result[iCount].AnnualCharges
                            , result[iCount].Total, result[iCount].After_DueDate);
                    }
                    lblCountValue.Text = grdVoucherIssue.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtGRD_TextChanged(object sender, EventArgs e)
        {

            try
            {
                grdFeesDiscount.Rows.Clear();
                if (txtGRD.Text != string.Empty)
                {
                    var result = Context.FeesAccounts.Where(s => s.StudentProfile.GeneralRegistrationNo == Convert.ToInt32(txtGRD.Text)).Select(t => new { Student = t.StudentProfile.FirstName, Father = t.StudentProfile.FatherName, Class = t.StudentProfile.Section.Class.ClassName + t.StudentProfile.Section.SectionName, t.StudentProfile.GeneralRegistrationNo, t.StudentProfile.RollNo, t.FeesType.Amount, t.Discount, t.StudentId }).ToList();
                    for (int iRow = 0; iRow < result.Count; iRow++)
                    {
                        grdFeesDiscount.Rows.Add(result[iRow].Student, result[iRow].Father, result[iRow].Class, result[iRow].GeneralRegistrationNo, result[iRow].RollNo, result[iRow].Amount, result[iRow].Discount, result[iRow].StudentId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }


        private void btnSaveTutionFees_Click(object sender, EventArgs e)
        {
            try
            {
                for (int iRow = 0; iRow < grdFeesType.RowCount; iRow++)
                {
                    var result = Context.FeesTypes.Where(t => t.FeesTypeId == Convert.ToInt32(grdFeesType[5, iRow].Value)).Select(s => s).ToList();
                    if (result.Count > 0)
                    {

                        result[0].Amount = Convert.ToDecimal(grdFeesType[3, iRow].Value);
                        result[0].Penalty = Convert.ToDecimal(grdFeesType[4, iRow].Value);
                        Context.SubmitChanges();
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnSaveDiscount_Click(object sender, EventArgs e)
        {
            try
            {
                for (int iRow = 0; iRow < grdFeesDiscount.RowCount; iRow++)
                {
                    var result = Context.FeesAccounts.Where(t => t.StudentId == Convert.ToInt32(grdFeesDiscount[7, iRow].Value)).Select(s => s).ToList();
                    if (result.Count > 0)
                    {
                        result[0].Discount = Convert.ToDecimal(grdFeesDiscount[6, iRow].Value);
                        Context.SubmitChanges();

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkTwoMonth.Checked)
                {
                    string str = cmbMonth.Text + "," + cmbMonth1.Text;

                    string[] months = str.Split(',');
                    foreach (string mon in months)
                    {
                        for (int iRow = 0; iRow < grdVoucherIssue.RowCount; iRow++)
                        {
                            if (grdVoucherIssue[0, iRow].Value.ToString() == "Checked")
                            {

                                var resIssue = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(grdVoucherIssue[1, iRow].Value) && t.FeesForMonth == Convert.ToString(mon) && t.FeesForYear == Convert.ToInt32(numUDYear.Value)).Select(s => s).ToList();
                                if (resIssue.Count == 0)
                                {
                                    DALDataContext Context1 = new DALDataContext();
                                    Voucher objVoucher1 = new Voucher();
                                    objVoucher1.StudentId = Convert.ToInt32(grdVoucherIssue[1, iRow].Value);
                                    objVoucher1.GRNo = Convert.ToInt32(grdVoucherIssue[6, iRow].Value);
                                    objVoucher1.Paid = "Paid";
                                    objVoucher1.RollNo = Convert.ToInt32(grdVoucherIssue[6, iRow].Value);
                                    objVoucher1.FeesForYear = Convert.ToInt32(DateTime.Today.Year);
                                    objVoucher1.FeesForMonth = mon;
                                    Context1.Vouchers.InsertOnSubmit(objVoucher1);

                                    //}
                                    Context1.SubmitChanges();
                                }
                            }
                        }
                    }
                            lblMonth.Focus();
                            var BankAccountNo = Context.Schools.Where(u => u.SchoolId == Convert.ToInt32(cmbInstitute.SelectedValue)).Select(f => f).ToList();
                            string BNo = BankAccountNo[0].BankAccountNo.ToString();
                            var VoucherNo = Context.Branches.Where(t => t.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => s).ToList();
                            int VNo = Convert.ToInt32(VoucherNo[0].Serial);
                            Voucher objVoucher;
                            Utility.GUIUtility.lstVoucher = new List<Voucher>();
                            for (int iRow = 0; iRow < grdVoucherIssue.RowCount; iRow++)
                            {
                                if (grdVoucherIssue[0, iRow].Value.ToString() == "Checked")
                                {

                                    var resIssue = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(grdVoucherIssue[1, iRow].Value) && t.FeesForMonth == "*" + Convert.ToString(cmbMonth.Text) + "-" + Convert.ToString(cmbMonth1.Text) && t.FeesForYear == Convert.ToInt32(numUDYear.Value)).Select(s => s).ToList();
                                    if (resIssue.Count == 0)
                                    {


                                        objVoucher = new Voucher();
                                        objVoucher.Active = true;
                                        objVoucher.AfterDueDate = Convert.ToDecimal(grdVoucherIssue[13, iRow].Value);
                                        objVoucher.Arrears = Convert.ToDecimal(grdVoucherIssue[10, iRow].Value);
                                        objVoucher.AnnualCharges = Convert.ToInt32(grdVoucherIssue[11, iRow].Value);
                                        objVoucher.BranchName = Convert.ToString(cmbBranch.Text);
                                        objVoucher.Class = Convert.ToString(cmbClass.Text);
                                        objVoucher.Discount = Convert.ToDecimal(grdVoucherIssue[7, iRow].Value);
                                        objVoucher.FatherName = Convert.ToString(grdVoucherIssue[4, iRow].Value);
                                        objVoucher.FeesForMonth = "*" + Convert.ToString(cmbMonth.Text) + "-" + Convert.ToString(cmbMonth1.Text);
                                        objVoucher.FeesForYear = Convert.ToInt32(numUDYear.Value);
                                        objVoucher.GRNo = Convert.ToInt32(grdVoucherIssue[6, iRow].Value);
                                        objVoucher.Paid = "Not Paid";
                                        objVoucher.RollNo = Convert.ToInt32(grdVoucherIssue[6, iRow].Value);
                                        objVoucher.SchoolName = Convert.ToString(cmbInstitute.Text);
                                        objVoucher.SectionId = Convert.ToInt32(cmbClass.SelectedValue);
                                        objVoucher.StudentId = Convert.ToInt32(grdVoucherIssue[1, iRow].Value);
                                        objVoucher.StudentName = Convert.ToString(grdVoucherIssue[3, iRow].Value);
                                        objVoucher.Total = Convert.ToDecimal(grdVoucherIssue[12, iRow].Value);
                                        objVoucher.TutionFees = Convert.ToDecimal(grdVoucherIssue[8, iRow].Value);
                                        objVoucher.Comments = Convert.ToString(txtComments.Text);
                                        objVoucher.IssueDate = Convert.ToDateTime(dtpkIssueDate.Value.Date.ToShortDateString());
                                        objVoucher.DueDate = Convert.ToDateTime(dtpkDueDate.Value.Date.ToShortDateString());
                                        objVoucher.BankAccountNo = BNo;

                                        objVoucher.VoucherNumber = VNo;
                                        VNo++;


                                        Context.Vouchers.InsertOnSubmit(objVoucher);
                                        var student = Context.StudentProfiles.Where(t => t.StudentId == objVoucher.StudentId).Select(s => s).ToList();
                                        student[0].Balance = objVoucher.Total;


                                        Utility.GUIUtility.lstVoucher.Add(objVoucher);
                                    }
                                    else
                                    {
                                        if (resIssue[0].Paid != "Paid")
                                        {
                                            resIssue[0].Comments = "[Dupplicate of Voucher# " + resIssue[0].VoucherNumber + "] " + txtComments.Text;
                                            resIssue[0].VoucherNumber = VNo;
                                            VNo++;
                                            Utility.GUIUtility.lstVoucher.Add(resIssue[0]);
                                        }

                                    }
                                }
                            }

                            VoucherNo[0].Serial = VNo;
                            Context.SubmitChanges();
                            
                    
                }
                else
                {
                    lblMonth.Focus();
                    var BankAccountNo = Context.Schools.Where(u => u.SchoolId == Convert.ToInt32(cmbInstitute.SelectedValue)).Select(f => f).ToList();
                    string BNo = BankAccountNo[0].BankAccountNo.ToString();
                    var VoucherNo = Context.Branches.Where(t => t.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => s).ToList();
                    int VNo = Convert.ToInt32(VoucherNo[0].Serial);
                    Voucher objVoucher;
                    Utility.GUIUtility.lstVoucher = new List<Voucher>();
                    for (int iRow = 0; iRow < grdVoucherIssue.RowCount; iRow++)
                    {
                        if (grdVoucherIssue[0, iRow].Value.ToString() == "Checked")
                        {

                            var resIssue = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(grdVoucherIssue[1, iRow].Value) && t.FeesForMonth == Convert.ToString(cmbMonth.Text) && t.FeesForYear == Convert.ToInt32(numUDYear.Value)).Select(s => s).ToList();
                            if (resIssue.Count == 0)
                            {

                                objVoucher = new Voucher();
                                objVoucher.Active = true;
                                objVoucher.AfterDueDate = Convert.ToDecimal(grdVoucherIssue[13, iRow].Value);
                                objVoucher.Arrears = Convert.ToDecimal(grdVoucherIssue[10, iRow].Value);
                                objVoucher.AnnualCharges = Convert.ToInt32(grdVoucherIssue[11, iRow].Value);
                                objVoucher.BranchName = Convert.ToString(cmbBranch.Text);
                                objVoucher.Class = Convert.ToString(cmbClass.Text);
                                objVoucher.Discount = Convert.ToDecimal(grdVoucherIssue[7, iRow].Value);
                                objVoucher.FatherName = Convert.ToString(grdVoucherIssue[4, iRow].Value);
                                objVoucher.FeesForMonth = Convert.ToString(cmbMonth.Text);
                                objVoucher.FeesForYear = Convert.ToInt32(numUDYear.Value);
                                objVoucher.GRNo = Convert.ToInt32(grdVoucherIssue[6, iRow].Value);
                                objVoucher.Paid = "Not Paid";
                                objVoucher.RollNo = Convert.ToInt32(grdVoucherIssue[6, iRow].Value);
                                objVoucher.SchoolName = Convert.ToString(cmbInstitute.Text);
                                objVoucher.SectionId = Convert.ToInt32(cmbClass.SelectedValue);
                                objVoucher.StudentId = Convert.ToInt32(grdVoucherIssue[1, iRow].Value);
                                objVoucher.StudentName = Convert.ToString(grdVoucherIssue[3, iRow].Value);
                                objVoucher.Total = Convert.ToDecimal(grdVoucherIssue[12, iRow].Value);
                                objVoucher.TutionFees = Convert.ToDecimal(grdVoucherIssue[8, iRow].Value);
                                objVoucher.Comments = Convert.ToString(txtComments.Text);
                                objVoucher.IssueDate = Convert.ToDateTime(dtpkIssueDate.Value.Date.ToShortDateString());
                                objVoucher.DueDate = Convert.ToDateTime(dtpkDueDate.Value.Date.ToShortDateString());
                                objVoucher.BankAccountNo = BNo;

                                objVoucher.VoucherNumber = VNo;
                                VNo++;


                                Context.Vouchers.InsertOnSubmit(objVoucher);
                                var student = Context.StudentProfiles.Where(t => t.StudentId == objVoucher.StudentId).Select(s => s).ToList();
                                student[0].Balance = objVoucher.Total;


                                Utility.GUIUtility.lstVoucher.Add(objVoucher);
                            }
                            else
                            {
                                if (resIssue[0].Paid != "Paid")
                                {
                                    resIssue[0].Comments = "[Dupplicate of Voucher# " + resIssue[0].VoucherNumber + "] " + txtComments.Text;
                                    resIssue[0].VoucherNumber = VNo;
                                    VNo++;
                                    Utility.GUIUtility.lstVoucher.Add(resIssue[0]);
                                }

                            }
                        }
                    }

                    VoucherNo[0].Serial = VNo;
                    Context.SubmitChanges();

                }
                
                
                
                frmPrintVoucher objForm = new frmPrintVoucher();
                objForm.ShowDialog();
                LoadGrid();
                LoadRecieveGrid();
                LoadVoucherGrid();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void LoadGrid()
        {
            try
            {

                grdVoucherIssue.Rows.Clear();
                var result = Context.V_FeesManagements.Where(t => t.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && Convert.ToInt32(t.Active) == 0).Select(s => s).OrderBy(o => o.G_R__No_).ToList();
                for (int iCount = 0; iCount < result.Count; iCount++)
                {
                    DALDataContext Context1 = new DALDataContext();
                    if(chkTwoMonth.Checked)
                    {
                        var result2 = Context1.Vouchers.Where(g => g.GRNo == Convert.ToInt32(result[iCount].G_R__No_) && g.Paid == "Paid" && g.FeesForMonth == Convert.ToString(cmbMonth.Text) && g.FeesForMonth == Convert.ToString(cmbMonth1.Text) && g.FeesForYear.ToString() == Convert.ToString(numUDYear.Value)).Select(s => s).ToList();
                        if (result2.Count <= 0)
                        {
                            grdVoucherIssue.Rows.Add("Checked", result[iCount].StudentId, result[iCount].ClassesId, result[iCount].Student
                                , result[iCount].FatherName, result[iCount].Class, result[iCount].G_R__No_
                                , result[iCount].Discount*2, result[iCount].Amount*2, result[iCount].Payable*2, result[iCount].Arrears, result[iCount].AnnualCharges
                                , result[iCount].Total*2, (result[iCount].After_DueDate*2)-200);
                        }
                    }
                    else
                    {
                       var result1 = Context1.Vouchers.Where(g => g.GRNo == Convert.ToInt32(result[iCount].G_R__No_) && g.Paid == "Paid" && g.FeesForMonth == Convert.ToString(cmbMonth.Text) && g.FeesForYear.ToString() == Convert.ToString(numUDYear.Value)).Select(s => s).ToList();
                        if (result1.Count <= 0)
                        {
                            grdVoucherIssue.Rows.Add("Checked", result[iCount].StudentId, result[iCount].ClassesId, result[iCount].Student
                                , result[iCount].FatherName, result[iCount].Class, result[iCount].G_R__No_
                                , result[iCount].Discount, result[iCount].Amount, result[iCount].Payable, result[iCount].Arrears, result[iCount].AnnualCharges
                                , result[iCount].Total, result[iCount].After_DueDate);
                        }
                    }
                    
                }

                lblCountValue.Text = grdVoucherIssue.Rows.Count.ToString();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        void LoadVoucherGrid()
        {
            try
            {

                dgVoucher.Rows.Clear();
                txtVStu.Text = "";
                txtVFat.Text = "";
                txtVDis.Text = "";
                txtVFee.Text = "";
                txtVArr.Text = "";
                txtVTot.Text = "";
                txtVADD.Text = "";
                

                var result = Context.Vouchers.Where(g => g.SectionId == Convert.ToInt32(cmbClassV.SelectedValue) && g.Paid == "Not Paid").Select(s => s).ToList();

                for (int iCount = 0; iCount < result.Count; iCount++)
                {
                    dgVoucher.Rows.Add(result[iCount].VoucherId, result[iCount].VoucherNumber, result[iCount].StudentName
                       , result[iCount].FatherName, result[iCount].Class, result[iCount].GRNo
                       , result[iCount].Discount, result[iCount].TutionFees, result[iCount].Arrears
                       , result[iCount].Total, result[iCount].AfterDueDate);
                }


                lblVCount.Text = dgVoucher.Rows.Count.ToString();
                if (lblVCount.Text == "0")
                {
                    btnVUpdate.Enabled = false;
                    btnPrn.Enabled = false;
                }
                else
                {
                    btnVUpdate.Enabled = true;
                    btnPrn.Enabled = true;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        void LoadTutionFeesGrid()
        {

            try
            {
                grdFeesType.Rows.Clear();
                var result = Context.FeesTypes.Where(t => t.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { Class = s.Class.ClassName, s.Penalty, s.Amount, s.FeesTypeId, s.ClassId, s.Description }).OrderBy(o => o.Class).ToList();
                for (int iCount = 0; iCount < result.Count; iCount++)
                {

                    grdFeesType.Rows.Add(result[iCount].ClassId, result[iCount].Class, result[iCount].Description, result[iCount].Amount, result[iCount].Penalty, result[iCount].FeesTypeId);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        void LoadDiscountGrid()
        {
            try
            {
                grdFeesDiscount.Rows.Clear();
                var result = Context.FeesAccounts.Where(s => s.FeesType.ClassId == Convert.ToInt32(cmbClassD.SelectedValue)).Select(t => new { Student = t.StudentProfile.FirstName, Father = t.StudentProfile.FatherName, Class = t.StudentProfile.Section.Class.ClassName + t.StudentProfile.Section.SectionName, t.StudentProfile.GeneralRegistrationNo, t.StudentProfile.RollNo, t.FeesType.Amount, t.Discount, t.StudentId }).OrderBy(o => o.GeneralRegistrationNo).ToList();
                for (int iRow = 0; iRow < result.Count; iRow++)
                {
                    grdFeesDiscount.Rows.Add(result[iRow].Student, result[iRow].Father, result[iRow].Class, result[iRow].GeneralRegistrationNo, result[iRow].RollNo, result[iRow].Amount, result[iRow].Discount, result[iRow].StudentId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        void LoadRecieveGrid()
        {

            try
            {
                grdVoucherRecieve.Rows.Clear();

                if (cmbFeesTypeR.Text == "Normal")
                {
                    decimal Total;
                    var result = Context.Vouchers.Where(t => t.SectionId == Convert.ToInt32(cmbClassR.SelectedValue) && t.FeesForMonth == cmbMonthR.Text && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).OrderBy(o => o.GRNo).ToList();
                    if (result.Count > 0)
                    {
                        if (result[0].DueDate < DateTime.Today.Date)
                        {
                            lblMessage.Text = "After Due Date";
                            for (int iRow = 0; iRow < result.Count; iRow++)
                            {
                                if (result[iRow].Paid == "Not Paid")
                                {
                                    Total = Convert.ToDecimal(result[iRow].AfterDueDate);
                                    var result1 = Context.StudentProfiles.Where(t => t.StudentId == Convert.ToInt32(result[iRow].StudentId)).Select(s => s).ToList();

                                    result1[0].Balance = Total;
                                    grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, Total, result[iRow].StudentId, result[iRow].SectionId);
                                }
                                else
                                {
                                    grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);
                                }
                            }

                            lblRecvCountValue.Text = grdVoucherRecieve.Rows.Count.ToString();


                        }
                        else
                        {
                            lblMessage.Text = "Within Due Date";
                            for (int iRow = 0; iRow < result.Count; iRow++)
                            {
                                grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);

                            }

                            lblRecvCountValue.Text = grdVoucherRecieve.Rows.Count.ToString();

                        }

                        Context.SubmitChanges();
                    }
                }
                else if (cmbFeesTypeR.Text == "Advance")
                {
                    grdVoucherRecieve.Rows.Clear();
                    var result = Context.Vouchers.Where(t => t.SectionId == Convert.ToInt32(cmbClassR.SelectedValue) && t.FeesForMonth.StartsWith("*") && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                    for (int iRow = 0; iRow < result.Count; iRow++)
                    {
                        if (result[iRow].Paid == "Not Paid")
                        {
                            grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);
                        }
                    }
                    lblRecvCountValue.Text = grdVoucherRecieve.Rows.Count.ToString();

                }

                else if (cmbFeesTypeR.Text == "Custom")
                {
                    grdVoucherRecieve.Rows.Clear();
                    var result = Context.Vouchers.Where(t => t.SectionId == Convert.ToInt32(cmbClassR.SelectedValue) && t.FeesForMonth.StartsWith("-") && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                    for (int iRow = 0; iRow < result.Count; iRow++)
                    {

                        grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);

                    }
                    lblRecvCountValue.Text = grdVoucherRecieve.Rows.Count.ToString();

                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dtpkIssueDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                dtpkDueDate.Value = dtpkIssueDate.Value.AddDays(9);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbClassR_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadRecieveGrid();
        }

        private void grdVoucherRecieve_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                rdtClassR.Focus();
                if (e.ColumnIndex == 0)
                {
                    if (cmbFeesTypeR.Text == "Normal")
                    {
                        var result = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(grdVoucherRecieve[7, e.RowIndex].Value) && t.FeesForMonth == cmbMonthR.Text && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                        var result2 = Context.StudentProfiles.Where(t => t.StudentId == Convert.ToInt32(grdVoucherRecieve[7, e.RowIndex].Value)).Select(s => s).ToList();

                        if (result.Count > 0)
                        {
                            if (grdVoucherRecieve[0, e.RowIndex].Value.ToString() == "Paid")
                            {
                                var result3 = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(grdVoucherRecieve[7, e.RowIndex].Value) && t.Paid == "Not Paid").Select(s => s).ToList();
                                for (int iLoop = 0; iLoop < result3.Count; iLoop++)
                                {
                                    result3[iLoop].Paid = Convert.ToString(result[0].VoucherNumber);
                                }
                                result[0].Paid = "Paid";
                                result[0].RecieveDate = DateTime.Today.Date;
                                if (result2[0].Balance > 0)
                                {
                                    result2[0].Balance -= Convert.ToDecimal(grdVoucherRecieve[6, e.RowIndex].Value);
                                }
                                else
                                {
                                    result2[0].Balance = 0;
                                }
                            }
                            else
                            {
                                result[0].Paid = "Not Paid";
                                result2[0].Balance = Convert.ToDecimal(grdVoucherRecieve[6, e.RowIndex].Value);
                            }
                            Context.SubmitChanges();
                        }

                    }
                    else if (cmbFeesTypeR.Text == "Advance")
                    {
                        var result = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(grdVoucherRecieve[7, e.RowIndex].Value) && t.FeesForMonth.StartsWith("*") && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                        var result2 = Context.StudentProfiles.Where(t => t.StudentId == Convert.ToInt32(grdVoucherRecieve[7, e.RowIndex].Value)).Select(s => s).ToList();

                        if (result.Count > 0)
                        {
                            if (grdVoucherRecieve[0, e.RowIndex].Value.ToString() == "Paid")
                            {
                                var result3 = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(grdVoucherRecieve[7, e.RowIndex].Value) && t.Paid == "Not Paid").Select(s => s).ToList();
                                for (int iLoop = 0; iLoop < result3.Count; iLoop++)
                                {
                                    result3[iLoop].Paid = Convert.ToString(result[0].VoucherNumber);
                                }
                                result[0].Paid = "Paid";
                                result[0].RecieveDate = DateTime.Today.Date;
                                if (result2[0].Balance > 0)
                                {
                                    result2[0].Balance -= Convert.ToDecimal(grdVoucherRecieve[6, e.RowIndex].Value);
                                }
                                else
                                {
                                    result2[0].Balance = 0;
                                }
                                
                                //  result2[0].Balance = -result2[0].Balance; // 
                            }
                            else
                            {
                                result[0].Paid = "Not Paid";
                                result2[0].Balance = Convert.ToDecimal(grdVoucherRecieve[6, e.RowIndex].Value);
                            }
                            Context.SubmitChanges();
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void rdtClassR_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtClassR.Checked)
            {
                cmbClassR.Enabled = true;
                txtGRR.Enabled = false;
                rdtGRR.Checked = false;
                LoadRecieveGrid();

            }
        }

        private void rdtGRR_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtGRR.Checked)
            {
                cmbClassR.Enabled = false;
                rdtClassR.Checked = false;
                txtGRR.Enabled = true;
                grdVoucherRecieve.Rows.Clear();
            }

        }

        private void txtGRR_TextChanged(object sender, EventArgs e)
        {

            try
            {
                if (cmbFeesTypeR.Text == "Normal")
                {
                    if (txtGRR.Text != string.Empty)
                    {
                        grdVoucherRecieve.Rows.Clear();
                        var result = Context.Vouchers.Where(t => t.GRNo == Convert.ToInt32(txtGRR.Text) && t.FeesForMonth == cmbMonthR.Text && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                        for (int iRow = 0; iRow < result.Count; iRow++)
                        {

                            grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);

                        }
                        lblRecvCountValue.Text = grdVoucherRecieve.Rows.Count.ToString();
                    }
                }
                else if (cmbFeesTypeR.Text == "Advance")
                {

                    grdVoucherRecieve.Rows.Clear();
                    var result = Context.Vouchers.Where(t => t.GRNo == Convert.ToInt32(txtGRR.Text) && t.FeesForMonth.StartsWith("*") && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                    for (int iRow = 0; iRow < result.Count; iRow++)
                    {

                        grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);

                    }
                    lblRecvCountValue.Text = grdVoucherRecieve.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefreshrptH_Click(object sender, EventArgs e)
        {
            try
            {

                ReportDataSource rptSource = new ReportDataSource();
                ReportParameter[] rptParam = new ReportParameter[5];

                rptParam[0] = new ReportParameter("School", Convert.ToString(cmbInstitute.Text));
                rptParam[1] = new ReportParameter("Branch", Convert.ToString(cmbBranch.Text));
                rptParam[2] = new ReportParameter("Address", "");
                rptParam[3] = new ReportParameter("FromDate", Convert.ToString(dtpkFromDateH.Value.Date.ToShortDateString()));
                rptParam[4] = new ReportParameter("ToDate", Convert.ToString(dtpkToDateH.Value.Date.ToShortDateString()));
                rptFeesCollection.LocalReport.DataSources.Clear();
                rptSource.Name = "DataSetVoucher_Voucher";
                if (rdtAllH.Checked)
                {
                    rptSource.Value = Context.Vouchers.Where(t => t.RecieveDate >= dtpkFromDateH.Value && t.RecieveDate <= dtpkToDateH.Value && t.Paid == "Paid").Select(s => s).ToList();
                }
                else if (rdtClassH.Checked)
                {
                    rptSource.Value = Context.Vouchers.Where(t => t.RecieveDate >= dtpkFromDateH.Value && t.RecieveDate <= dtpkToDateH.Value && t.Class == cmbClassH.Text && t.Paid == "Paid").Select(s => s).ToList();

                }
                else if (rdtGRH.Checked)
                {
                    rptSource.Value = Context.Vouchers.Where(t => t.RecieveDate >= dtpkFromDateH.Value && t.RecieveDate <= dtpkToDateH.Value && t.GRNo == Convert.ToInt32(txtGRH.Text) && t.Paid == "Paid").Select(s => s).ToList();

                }

                rptFeesCollection.LocalReport.DataSources.Add(rptSource);
                rptFeesCollection.LocalReport.SetParameters(rptParam);
                rptFeesCollection.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFeesCollectionHistory.rdlc";
                rptFeesCollection.RefreshReport();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grdVoucherRecieve_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                rptOutStanding.LocalReport.DataSources.Clear();
                ReportDataSource rptSource = new ReportDataSource();
                ReportParameter[] rptParam = new ReportParameter[3];
                rptSource.Name = "DataLayer_V_OutstandingList";


                if (rdtAllO.Checked)
                {
                    var result = Context.StudentProfiles.Where(t => t.Balance > 0 && t.Section.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { School = s.Section.Class.Branch.School.Name, BranchName = s.Section.Class.Branch.BranchName, ClassName = s.Section.Class.ClassName, SectionName = s.Section.SectionName, s.FirstName, s.FatherName, s.RollNo, s.GeneralRegistrationNo, s.Balance, Address = s.Section.Class.Branch.School.Address }).ToList();
                    if (result.Count > 0)
                    {
                        rptSource.Value = result;
                        rptParam[0] = new ReportParameter("School", result[0].School);
                        rptParam[1] = new ReportParameter("Branch", result[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result[0].Address);
                        rptOutStanding.LocalReport.SetParameters(rptParam);
                        rptOutStanding.LocalReport.DataSources.Add(rptSource);


                    }
                }
                else if (rdtClassO.Checked)
                {
                    var result = Context.StudentProfiles.Where(t => t.Balance > 0 && t.SectionId == Convert.ToInt32(cmbClassO.SelectedValue) && t.Section.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { School = s.Section.Class.Branch.School.Name, BranchName = s.Section.Class.Branch.BranchName, ClassName = s.Section.Class.ClassName, SectionName = s.Section.SectionName, s.FirstName, s.FatherName, s.RollNo, s.GeneralRegistrationNo, s.Balance, Address = s.Section.Class.Branch.School.Address }).ToList();
                    if (result.Count > 0)
                    {
                        rptSource.Value = result;
                        rptParam[0] = new ReportParameter("School", result[0].School);
                        rptParam[1] = new ReportParameter("Branch", result[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result[0].Address);
                        rptOutStanding.LocalReport.SetParameters(rptParam);
                        rptOutStanding.LocalReport.DataSources.Add(rptSource);


                    }
                }
                else if (rdtGRO.Checked)
                {
                    var result = Context.StudentProfiles.Where(t => t.Balance > 0 && t.GeneralRegistrationNo == Convert.ToInt32(txtGRO.Text) && t.Section.Class.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => new { School = s.Section.Class.Branch.School.Name, BranchName = s.Section.Class.Branch.BranchName, ClassName = s.Section.Class.ClassName, SectionName = s.Section.SectionName, s.FirstName, s.FatherName, s.RollNo, s.GeneralRegistrationNo, s.Balance, Address = s.Section.Class.Branch.School.Address }).ToList();
                    if (result.Count > 0)
                    {
                        rptSource.Value = result;
                        rptParam[0] = new ReportParameter("School", result[0].School);
                        rptParam[1] = new ReportParameter("Branch", result[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result[0].Address);
                        rptOutStanding.LocalReport.SetParameters(rptParam);
                        rptOutStanding.LocalReport.DataSources.Add(rptSource);


                    }
                }

                rptOutStanding.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.OutstandingList.rdlc";
                rptOutStanding.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtGRS_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                Regex regex = new Regex("^[0-9]+$");

                if (!regex.IsMatch(txtGRS.Text))
                {
                    errProvider.SetError(txtGRS, "Text must be number.");
                    txtGRS.BackColor = Color.AliceBlue;
                }
                else
                {
                    errProvider.SetError(txtGRS, "");
                    txtGRS.BackColor = Color.White;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbFeesType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {

                switch (cmbFeesType.Text)
                {

                    case "Advance":
                        {
                            btnIssueS.Enabled = true;
                            grpAdvanceFees.Enabled = true;
                            grpFeesClearnce.Enabled = false;
                            grpFeesCustom.Enabled = false;
                            break;
                        }
                    case "Custom":
                        {
                            btnIssueS.Enabled = true;
                            grpAdvanceFees.Enabled = false;
                            grpFeesClearnce.Enabled = false;
                            grpFeesCustom.Enabled = true;
                            break;
                        }
                    case "Fine":
                        {
                            btnIssueS.Enabled = true;
                            grpAdvanceFees.Enabled = false;
                            grpFeesClearnce.Enabled = true;
                            grpFeesCustom.Enabled = false;
                            break;
                        }

                }
            }
            catch (Exception ex)
            {
            }
        }

        private void txtGRS_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbFeesType.SelectedIndex == 0)
                {

                    if (cmbFrom.SelectedIndex > cmbTo.SelectedIndex)
                    {
                        btnIssueS.Enabled = false;
                        MessageBox.Show("From month can't be greater then To Month. Please select in a proper sequence.");
                        return;
                    }
                    else
                    {
                        btnIssueS.Enabled = true;
                    }
                    Regex regex = new Regex("^[0-9]+$");

                    if (!regex.IsMatch(txtGRS.Text))
                    {
                        errProvider.SetError(txtGRS, "Text must be number.");
                        txtGRS.BackColor = Color.Yellow;
                        btnIssueS.Enabled = false;
                        lblFirstName.Text = "";
                        lblFather.Text = "";
                        lblClass.Text = "";
                        txtArrears.Text = "";
                        txtDiscount.Text = "";
                        txtTotal.Text = "";
                        txtTutionFees.Text = "";
                        lblRollNo.Text = "";
                    }
                    else
                    {
                        errProvider.SetError(txtGRS, "");
                        txtGRS.BackColor = Color.White;
                        btnIssueS.Enabled = true;
                        var result = Context.StudentProfiles.Where(t => t.GeneralRegistrationNo == Convert.ToInt32(txtGRS.Text)).Select(s => s).ToList();
                        if (result.Count > 0)
                        {
                            int Discount = 0;
                            int Arrears = 0;
                            int i = 0;
                            Total = 0;
                            lblFirstName.Text = result[0].FirstName;
                            lblFather.Text = result[0].FatherName;
                            lblRollNo.Text = Convert.ToString(result[0].RollNo);
                            lblClass.Text = result[0].Section.Class.ClassName + result[0].Section.SectionName;
                            lblClass.Tag = Convert.ToString(result[0].SectionId);
                            txtGRS.Tag = Convert.ToString(result[0].StudentId);
                            Arrears = Convert.ToInt32(result[0].Balance);
                            txtArrears.Text = Convert.ToString(Arrears);
                            Discount = Convert.ToInt32(result[0].FeesAccounts.Select(s => s.Discount).Single());
                            txtTutionFees.Text = Convert.ToString(result[0].FeesAccounts.Select(s => s.FeesType.Amount).Single());
                            txtDiscount.Text = Convert.ToString(Discount);

                            if (cmbTo.SelectedIndex >= cmbFrom.SelectedIndex)
                            {
                                i = (cmbTo.SelectedIndex - cmbFrom.SelectedIndex) + 1;
                            }
                            else
                            {
                                i = 12 - (cmbFrom.SelectedIndex - cmbTo.SelectedIndex) + 1;
                            }
                            if (i < 0)
                            {
                                i = -1 * i;
                            }




                            if (Discount > 0)
                            {
                                Discount = i * Discount;
                            }
                            Total = Convert.ToInt32(Convert.ToDecimal(result[0].FeesAccounts.Select(s => s.FeesType.Amount).Single()) * i - Discount + Arrears);
                            txtTotal.Text = Convert.ToString(Total);
                            double AfterDueDate = Total + (200 * i);
                            txtDueDate.Text = AfterDueDate.ToString();

                        }
                        else
                        {
                            lblFirstName.Text = "";
                            lblFather.Text = "";
                            lblClass.Text = "";
                            txtArrears.Text = "";
                            txtDiscount.Text = "";
                            txtTotal.Text = "";
                            txtDueDate.Text = "";
                            txtTutionFees.Text = "";
                            lblRollNo.Text = "";
                        }


                    }

                    for (int iLoop = 0; iLoop < cmbTo.SelectedIndex; iLoop++)
                    {
                        DALDataContext Context2 = new DALDataContext();
                        var result1 = Context2.Vouchers.Where(g => g.GRNo == Convert.ToInt32(txtGRS.Text) && g.Paid == "Paid" && g.FeesForMonth == Convert.ToString(cmbFrom.Text) && g.FeesForYear.ToString() == Convert.ToString(DateTime.Today.Year)).Select(s => s).ToList();

                        if (result1.Count > 0)
                        {
                            btnIssueS.Enabled = false;
                            MessageBox.Show("Some selected months voucher has already been issued to G.R No. = " + txtGRS.Text + " Please check and select months again.");
                            break;
                        }
                        else
                        {
                            btnIssueS.Enabled = true;
                        }
                    }

                }



            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }

        private void cmbFrom_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {

                txtGRS_TextChanged(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int iFrom, iTo;

            try
            {

                if (txtGRS.Text != "" || txtGRS.Text.Length > 0)
                {
                    // btnIssueS.Enabled = false;
                    lblMonth.Focus();
                    var BankAccountNo = Context.Schools.Where(u => u.SchoolId == Convert.ToInt32(cmbInstitute.SelectedValue)).Select(f => f).ToList();
                    string BNo = BankAccountNo[0].BankAccountNo.ToString();

                    var VoucherNo = Context.Branches.Where(t => t.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => s).ToList();
                    int VNo = Convert.ToInt32(VoucherNo[0].Serial);
                    Voucher objVoucher;
                    Utility.GUIUtility.lstVoucher = new List<Voucher>();

                    var resIssue = Context.Vouchers.Where(t => t.GRNo == Convert.ToInt32(txtGRS.Text) && t.FeesForMonth == Convert.ToString(cmbFrom.Text) && t.FeesForYear == Convert.ToInt32(DateTime.Now.Year)).Select(s => s).ToList();
                    if (resIssue.Count == 0)
                    {

                        objVoucher = new Voucher();
                        objVoucher.Active = true;
                        objVoucher.BranchName = Convert.ToString(cmbBranch.Text);
                        objVoucher.Class = Convert.ToString(lblClass.Text);
                        objVoucher.FatherName = Convert.ToString(lblFather.Text);
                        objVoucher.FeesForYear = Convert.ToInt32(DateTime.Today.Year);
                        objVoucher.GRNo = Convert.ToInt32(txtGRS.Text);
                        objVoucher.Paid = "Not Paid";
                        objVoucher.RollNo = Convert.ToInt32(lblRollNo.Text);
                        objVoucher.SchoolName = Convert.ToString(cmbInstitute.Text);
                        objVoucher.SectionId = Convert.ToInt32(lblClass.Tag);
                        objVoucher.StudentId = Convert.ToInt32(txtGRS.Tag);
                        objVoucher.StudentName = Convert.ToString(lblFirstName.Text);
                        objVoucher.IssueDate = Convert.ToDateTime(dtpkIssueDateS.Value.Date.ToShortDateString());
                        objVoucher.DueDate = Convert.ToDateTime(dtpkDueDateS.Value.Date.ToShortDateString());
                        objVoucher.BankAccountNo = BNo;

                        objVoucher.VoucherNumber = VNo;
                        switch (cmbFeesType.Text)
                        {

                            case "Advance":
                                {
                                    objVoucher.FeesForMonth = "*" + Convert.ToString(cmbFrom.Text + "-" + cmbTo.Text);

                                    if (cmbFrom.SelectedIndex < cmbTo.SelectedIndex)
                                    {
                                        DALDataContext Context1 = new DALDataContext();
                                        iFrom = cmbFrom.SelectedIndex;
                                        iTo = cmbTo.SelectedIndex;
                                        for (int i = iFrom; i <= iTo; i++)
                                        {

                                            Voucher objVoucher1 = new Voucher();
                                            objVoucher1.StudentId = Convert.ToInt32(txtGRS.Tag);
                                            objVoucher1.GRNo = Convert.ToInt32(txtGRS.Text);
                                            objVoucher1.Paid = "Paid";
                                            objVoucher1.RollNo = Convert.ToInt32(lblRollNo.Text);
                                            objVoucher1.FeesForYear = Convert.ToInt32(DateTime.Today.Year);
                                            cmbFrom.SelectedIndex = i;
                                            objVoucher1.FeesForMonth = cmbFrom.Text;
                                            Context1.Vouchers.InsertOnSubmit(objVoucher1);

                                        }
                                        Context1.SubmitChanges();
                                        cmbFrom.SelectedIndex = iFrom;
                                    }
                                    else if (cmbFrom.SelectedIndex == cmbTo.SelectedIndex)
                                    {
                                        DALDataContext Context1 = new DALDataContext();
                                        //iFrom = cmbFrom.SelectedIndex;
                                        //iTo = cmbTo.SelectedIndex;
                                        //for (int i = iFrom; i <= iTo; i++)
                                        //{

                                            Voucher objVoucher1 = new Voucher();
                                            objVoucher1.StudentId = Convert.ToInt32(txtGRS.Tag);
                                            objVoucher1.GRNo = Convert.ToInt32(txtGRS.Text);
                                            objVoucher1.Paid = "Paid";
                                            objVoucher1.RollNo = Convert.ToInt32(lblRollNo.Text);
                                            objVoucher1.FeesForYear = Convert.ToInt32(DateTime.Today.Year);
                                            objVoucher1.FeesForMonth = cmbFrom.Text;
                                            Context1.Vouchers.InsertOnSubmit(objVoucher1);

                                        //}
                                        Context1.SubmitChanges();
 
                                    }
                                    else if (cmbFrom.SelectedIndex > cmbTo.SelectedIndex)
                                    {
                                        DALDataContext Context1 = new DALDataContext();
                                        iFrom = cmbFrom.SelectedIndex;
                                        iTo = cmbTo.SelectedIndex;
                                        for (int i = iFrom; i < 12; i++)
                                        {
                                            Voucher objVoucher1 = new Voucher();
                                            objVoucher1.StudentId = Convert.ToInt32(txtGRS.Tag);
                                            objVoucher1.GRNo = Convert.ToInt32(txtGRS.Text);
                                            objVoucher1.Paid = "Paid";
                                            objVoucher1.RollNo = Convert.ToInt32(lblRollNo.Text);
                                            objVoucher1.FeesForYear = Convert.ToInt32(DateTime.Today.Year);
                                            cmbFrom.SelectedIndex = i;
                                            objVoucher1.FeesForMonth = cmbFrom.Text;
                                            Context1.Vouchers.InsertOnSubmit(objVoucher1);

                                        }

                                        for (int i = 0; i <= iTo; i++)
                                        {

                                            Voucher objVoucher1 = new Voucher();
                                            objVoucher1.StudentId = Convert.ToInt32(txtGRS.Tag);
                                            objVoucher1.GRNo = Convert.ToInt32(txtGRS.Text);
                                            objVoucher1.Paid = "Paid";
                                            objVoucher1.RollNo = Convert.ToInt32(lblRollNo.Text);
                                            objVoucher1.FeesForYear = Convert.ToInt32(DateTime.Today.Year) + 1;
                                            cmbTo.SelectedIndex = i;
                                            objVoucher1.FeesForMonth = cmbTo.Text;
                                            Context1.Vouchers.InsertOnSubmit(objVoucher1);

                                        }

                                        Context1.SubmitChanges();
                                        cmbFrom.SelectedIndex = iFrom;
                                        cmbTo.SelectedIndex = iTo;
                                    }


                                    objVoucher.TutionFees = Convert.ToDecimal(txtTutionFees.Text);
                                    objVoucher.Total = Convert.ToDecimal(txtTotal.Text);
                                    objVoucher.Discount = Convert.ToDecimal(txtDiscount.Text);
                                    objVoucher.Arrears = Convert.ToDecimal(txtArrears.Text);
                                    objVoucher.AfterDueDate = Convert.ToDecimal(txtDueDate.Text);
                                    objVoucher.Comments = Convert.ToString(txtCommentsS.Text);
                                    break;
                                }
                            //case "Clearance":
                            //    {

                            //        objVoucher.TutionFees = Convert.ToDecimal(txtAmount.Text);
                            //        objVoucher.Total = Convert.ToDecimal(txtAmount.Text);
                            //        objVoucher.AfterDueDate = Convert.ToDecimal(txtAmount.Text);
                            //        objVoucher.Comments = "Fees Clearance";
                            //        break;
                            //    }
                            //case "Fine":
                            //    {

                            //        objVoucher.TutionFees = Convert.ToDecimal(txtAmount.Text);
                            //        objVoucher.Total = Convert.ToDecimal(txtAmount.Text);
                            //        objVoucher.AfterDueDate = Convert.ToDecimal(txtAmount.Text);
                            //        objVoucher.Comments = "Fine";
                            //        break;
                            //    }

                        }

                        VNo++;
                        Context.Vouchers.InsertOnSubmit(objVoucher);
                        var student = Context.StudentProfiles.Where(t => t.StudentId == objVoucher.StudentId).Select(s => s).ToList();
                        student[0].Balance = objVoucher.Total;
                        Utility.GUIUtility.lstVoucher.Add(objVoucher);
                    }

                    else
                    {
                        //On special request of Mr Amin.
                        if (cmbFeesType.Text == "Advance") //for advance
                        {
                            MessageBox.Show("Fees voucher has already issued for the selected period.");
                            return;
                        }
                        else if (cmbFeesType.Text == "Custom") //for clearance
                        {
                            objVoucher = new Voucher();
                            objVoucher.Active = true;
                            objVoucher.BranchName = Convert.ToString(cmbBranch.Text);
                            objVoucher.Class = Convert.ToString(lblClass.Text);
                            objVoucher.FatherName = Convert.ToString(lblFather.Text);
                            objVoucher.FeesForYear = Convert.ToInt32(DateTime.Today.Year);
                            objVoucher.FeesForMonth = cmbFeesMonth.Text;
                            objVoucher.GRNo = Convert.ToInt32(txtGRS.Text);
                            objVoucher.Paid = "Paid";
                            objVoucher.RollNo = Convert.ToInt32(lblRollNo.Text);
                            objVoucher.SchoolName = Convert.ToString(cmbInstitute.Text);
                            objVoucher.SectionId = Convert.ToInt32(lblClass.Tag);
                            objVoucher.StudentId = Convert.ToInt32(txtGRS.Tag);
                            objVoucher.StudentName = Convert.ToString(lblFirstName.Text);
                            objVoucher.IssueDate = Convert.ToDateTime(dtpkIssueDateS.Value.Date.ToShortDateString());
                            objVoucher.DueDate = Convert.ToDateTime(dtpkIssueDateS.Value.Date.ToShortDateString());
                            objVoucher.BankAccountNo = BNo;
                            objVoucher.VoucherNumber = VNo;
                            objVoucher.TutionFees = Convert.ToDecimal(txtTutionFeesC.Text);
                            objVoucher.Total = Convert.ToDecimal(txtTotalC.Text);
                            objVoucher.AfterDueDate = Convert.ToDecimal(txtAfterDueDateC.Text);
                            objVoucher.Arrears = Convert.ToDecimal(txtArrearC.Text);
                            objVoucher.Discount = Convert.ToDecimal(txtDiscountC.Text);
                            objVoucher.Comments = txtCommentsS.Text;

                            VNo++;
                            Context.Vouchers.InsertOnSubmit(objVoucher);
                            var student = Context.StudentProfiles.Where(t => t.StudentId == objVoucher.StudentId).Select(s => s).ToList();
                            student[0].Balance = student[0].Balance + objVoucher.Total;
                            Utility.GUIUtility.lstVoucher.Add(objVoucher);

                        }
                        else if (cmbFeesType.Text == "Fine") // for fine
                        {
                            objVoucher = new Voucher();
                            objVoucher.Active = true;
                            objVoucher.BranchName = Convert.ToString(cmbBranch.Text);
                            objVoucher.Class = Convert.ToString(lblClass.Text);
                            objVoucher.FatherName = Convert.ToString(lblFather.Text);
                            objVoucher.FeesForYear = Convert.ToInt32(DateTime.Today.Year);
                            objVoucher.FeesForMonth = cmbFeesMonth.Text;
                            objVoucher.GRNo = Convert.ToInt32(txtGRS.Text);
                            objVoucher.Paid = "Paid";
                            objVoucher.RollNo = Convert.ToInt32(lblRollNo.Text);
                            objVoucher.SchoolName = Convert.ToString(cmbInstitute.Text);
                            objVoucher.SectionId = Convert.ToInt32(lblClass.Tag);
                            objVoucher.StudentId = Convert.ToInt32(txtGRS.Tag);
                            objVoucher.StudentName = Convert.ToString(lblFirstName.Text);
                            objVoucher.IssueDate = Convert.ToDateTime(dtpkIssueDateS.Value.Date.ToShortDateString());
                            objVoucher.DueDate = Convert.ToDateTime(dtpkIssueDateS.Value.Date.ToShortDateString());
                            objVoucher.BankAccountNo = BNo;

                            objVoucher.VoucherNumber = VNo;
                            objVoucher.TutionFees = Convert.ToDecimal(txtAmount.Text);
                            objVoucher.Total = Convert.ToDecimal(txtAmount.Text);
                            objVoucher.AfterDueDate = Convert.ToDecimal(txtAmount.Text);
                            objVoucher.Comments = txtCommentsS.Text;
                            VNo++;
                            Context.Vouchers.InsertOnSubmit(objVoucher);
                            var student = Context.StudentProfiles.Where(t => t.StudentId == objVoucher.StudentId).Select(s => s).ToList();
                            student[0].Balance = student[0].Balance + objVoucher.Total;
                            Utility.GUIUtility.lstVoucher.Add(objVoucher);


                        }
                    }

                    //else
                    //{
                    //    if (resIssue[0].Paid == "Not Paid" && (cmbMonth.SelectedIndex == DateTime.Today.Month - 1) && numUDYear.Value == Convert.ToDecimal(DateTime.Today.Year))
                    //    {
                    //        resIssue[0].Comments += "   Dupplicate of Voucher# " + resIssue[0].VoucherNumber;
                    //        resIssue[0].VoucherNumber = VNo;
                    //        Utility.GUIUtility.lstVoucher.Add(resIssue[0]);
                    //    }

                    //}



                    VoucherNo[0].Serial += grdVoucherIssue.RowCount;
                    Context.SubmitChanges();
                    frmPrintVoucher objForm = new frmPrintVoucher();
                    if (cmbFeesType.Text == "Fine") // for fine
                    {
                        objForm.ReportType = "Fine";
                    }
                    else if (cmbFeesType.Text == "Custom") // for custom
                    {
                        objForm.ReportType = "Custom";
                    }

                    objForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Please enter G.R No.");
                    btnIssueS.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                btnIssueS.Enabled = true;
                MessageBox.Show(ex.Message);
            }

        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {

                if (openFileDialog1.ShowDialog() != DialogResult.Cancel)
                {

                    richTextBoxPrintCtrl1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (saveFileDialog1.ShowDialog() != DialogResult.Cancel)
                {

                    richTextBoxPrintCtrl1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPageSetup_Click(object sender, EventArgs e)
        {
            try
            {
                pageSetupDialog1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            try
            {
                printPreviewDialog1.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (printDialog1.ShowDialog() == DialogResult.OK)
                    printDocument1.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            try
            {
                fontDialog1.ShowDialog();
                richTextBoxPrintCtrl1.SelectionFont = fontDialog1.Font;
                richTextBoxPrintCtrl1.SelectionColor = fontDialog1.Color;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private int checkPrint;

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            checkPrint = 0;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            try
            {
                // Print the content of RichTextBox. Store the last character printed.
                checkPrint = richTextBoxPrintCtrl1.Print(checkPrint, richTextBoxPrintCtrl1.TextLength, e);

                // Check for more pages
                if (checkPrint < richTextBoxPrintCtrl1.TextLength)
                    e.HasMorePages = true;
                else
                    e.HasMorePages = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbTitle_SelectionChangeCommitted(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                objContext.AddField(EntityMapper.Notice.NOTICEID, Convert.ToInt32(cmbTitle.SelectedValue));
                objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_ID);
                if (objContext.BusinessObject.DataList.Count > 0)
                {
                    rtxtBody.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertNotice().Body);
                    Id = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertNotice().NoticeId);
                    txtLetter.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertNotice().Title);
                }
                else
                {
                    rtxtBody.Text = "";
                    txtLetter.Text = "";
                    Id = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnSaveA_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                if (cmbInstitute.SelectedValue == null)
                {
                    MessageBox.Show("School is requried field.");
                    cmbInstitute.BackColor = Color.AliceBlue;

                    return;
                }
                if (cmbBranch.SelectedValue == null)
                {
                    MessageBox.Show("Branch is requried field.");
                    cmbBranch.BackColor = Color.AliceBlue;

                    return;
                }
                if (txtLetter.Text == "" || txtLetter.Text.Length == 0)
                {

                    errProvider.SetError(txtLetter, "Title is requried field.");
                    txtLetter.BackColor = Color.AliceBlue;
                    return;
                }


                objContext.AddField(EntityMapper.Notice.ACTIVE, true);
                objContext.AddField(EntityMapper.Notice.CREATEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Notice.CREATEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Notice.MODIFIEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Notice.MODIFIEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Notice.BODY, rtxtBody.Text);
                objContext.AddField(EntityMapper.Notice.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                objContext.AddField(EntityMapper.Notice.TITLE, txtLetter.Text);
                objContext.AddField(EntityMapper.Notice.NAME, txtLetter.Text);

                if (Id != -1)
                {
                    objContext.AddField(EntityMapper.Notice.NOTICEID, Id);
                    objContext.AddRecord(EntityMapper.Entities.NOTICE);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);

                }
                else
                {
                    objContext.AddRecord(EntityMapper.Entities.NOTICE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    MessageBox.Show("Record saved successfully.");
                    Id = Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID);

                }

                objContext.AddField(EntityMapper.Notice.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbTitle.DataSource = objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_BRANCHID);
                if (Id != -1)
                {
                    cmbTitle.SelectedValue = Id;
                    cmbTitle_SelectionChangeCommitted(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                objContext = null;
            }
        }

        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            Id = -1;
            btnSaveA_Click(sender, e);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Id = -1;
            rtxtBody.Text = "";
            txtLetter.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            if (Id != -1)
            {
                if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    try
                    {
                        objContext.AddField(EntityMapper.Notice.NOTICEID, Id);
                        objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_ID);
                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertNotice());
                        objContext.Submit();
                        objContext.Delete(UseTransaction.YES);
                        MessageBox.Show("Deleted successfully");
                        cmbBranch_SelectionChangeCommitted(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        objContext = null;
                    }
                }

            }

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {
            try
            {
                fontDialog1.ShowDialog();
                rtxtBody.SelectionFont = fontDialog1.Font;
                rtxtBody.SelectionColor = fontDialog1.Color;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            try
            {
                frmIssueLetter obj = new frmIssueLetter();
                Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                Utility.GUIUtility.strBody = rtxtBody.Text;

                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReefreshGrid_Click(object sender, EventArgs e)
        {
            try
            {
                grdRemoveError.Rows.Clear();
                if (rdtClassRe.Checked)
                {

                    var result = Context.StudentProfiles.Where(t => t.SectionId == Convert.ToInt32(cmbClassRe.SelectedValue) && Convert.ToInt32(t.Active)==0).Select(s => new { s.StudentId, Student = s.FirstName, Father = s.FatherName, Class = s.Section.Class.ClassName + s.Section.SectionName, GRNo = s.GeneralRegistrationNo, s.RollNo, Arrears = s.Balance }).ToList();
                    for (int i = 0; i < result.Count; i++)
                    {
                        grdRemoveError.Rows.Add(result[i].StudentId, result[i].Student, result[i].Father, result[i].Class, result[i].GRNo, result[i].RollNo, result[i].Arrears);
                    }
                }
                else if (rdtGRRe.Checked)
                {
                    var result = Context.StudentProfiles.Where(t => t.GeneralRegistrationNo == Convert.ToInt32(txtGRRe.Text)).Select(s => new { s.StudentId, Student = s.FirstName, Father = s.FatherName, Class = s.Section.Class.ClassName + s.Section.SectionName, GRNo = s.GeneralRegistrationNo, s.RollNo, Arrears = s.Balance }).ToList();
                    for (int i = 0; i < result.Count; i++)
                    {
                        grdRemoveError.Rows.Add(result[i].StudentId, result[i].Student, result[i].Father, result[i].Class, result[i].GRNo, result[i].RollNo, result[i].Arrears);
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnSaveArrears_Click(object sender, EventArgs e)
        {
            DALDataContext ContextS = new DALDataContext();
            try
            {
                for (int iRow = 0; iRow < grdRemoveError.RowCount; iRow++)
                {

                    var result = ContextS.StudentProfiles.Where(t => t.StudentId == Convert.ToInt32(grdRemoveError[0, iRow].Value)).Select(s => s).ToList();
                    if (result.Count > 0)
                    {
                        result[0].Balance = Convert.ToDecimal(grdRemoveError[6, iRow].Value);
                        ContextS.SubmitChanges();

                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbFeesTypeR_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnRefreshR_Click(sender, e);
        }

        private void btnRefreshR_Click(object sender, EventArgs e)
        {
            try
            {
                if (rdtClassR.Checked)
                {


                    LoadRecieveGrid();


                }

                else
                {
                    if (txtGRR.Text != string.Empty)
                    {
                        if (cmbFeesTypeR.Text == "Normal")
                        {
                            grdVoucherRecieve.Rows.Clear();
                            var result = Context.Vouchers.Where(t => t.GRNo == Convert.ToInt32(txtGRR.Text) && t.FeesForMonth == cmbMonthR.Text && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                            for (int iRow = 0; iRow < result.Count; iRow++)
                            {

                                grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);

                            }
                        }
                        else if (cmbFeesTypeR.Text == "Advance")
                        {

                            grdVoucherRecieve.Rows.Clear();
                            var result = Context.Vouchers.Where(t => t.GRNo == Convert.ToInt32(txtGRR.Text) && t.FeesForMonth.StartsWith("*") && t.FeesForYear == Convert.ToInt32(numUDR.Value)).Select(s => s).ToList();
                            for (int iRow = 0; iRow < result.Count; iRow++)
                            {
                                if (result[iRow].Paid == "Not Paid")
                                {
                                    grdVoucherRecieve.Rows.Add(result[iRow].Paid, result[iRow].StudentName, result[iRow].FatherName, result[iRow].Class, result[iRow].GRNo, result[iRow].RollNo, result[iRow].Total, result[iRow].StudentId, result[iRow].SectionId);
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnIssueM_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtGRNOM.Text != "" || txtGRNOM.Text.Length > 0)
                {
                    var result = Context.StudentProfiles.Where(t => t.GeneralRegistrationNo == Convert.ToInt32(txtGRNOM.Text)).Select(s => new { s.StudentId, s.SectionId }).ToList();
                    if (result.Count > 0)
                    {

                        Voucher objVoucher;

                        objVoucher = new Voucher();
                        objVoucher.Active = true;
                        objVoucher.BranchName = Convert.ToString(cmbBranch.Text);
                        objVoucher.Class = Convert.ToString(txtClassM.Text);
                        objVoucher.FatherName = Convert.ToString(txtFatherNameM.Text);
                        objVoucher.FeesForYear = Convert.ToInt32(nupYear.Value);
                        objVoucher.GRNo = Convert.ToInt32(txtGRNOM.Text);
                        objVoucher.Paid = "Not Paid";
                        objVoucher.RollNo = Convert.ToInt32(txtRollNoM.Text);
                        objVoucher.SchoolName = Convert.ToString(cmbInstitute.Text);
                        objVoucher.SectionId = Convert.ToInt32(result[0].SectionId);
                        objVoucher.StudentId = result[0].StudentId;
                        objVoucher.StudentName = Convert.ToString(txtFirstNameM.Text);
                        objVoucher.IssueDate = Convert.ToDateTime(dtpkIssueDateM.Value.Date.ToShortDateString());
                        objVoucher.DueDate = Convert.ToDateTime(dtpkDueDateM.Value.Date.ToShortDateString());
                        objVoucher.VoucherNumber = Convert.ToInt32(txtVoucherNo.Text);
                        objVoucher.FeesForMonth = cmbMonthM.Text;
                        Context.Vouchers.InsertOnSubmit(objVoucher);
                        Context.SubmitChanges();
                        var student = Context.StudentProfiles.Where(t => t.StudentId == objVoucher.StudentId).Select(s => s).ToList();
                        student[0].Balance = objVoucher.Total;


                        Utility.GUIUtility.lstVoucher.Add(objVoucher);
                    }


                    frmPrintVoucher objForm = new frmPrintVoucher();
                    objForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Student not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rdtClassH_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtClassH.Checked)
            {
                cmbClassH.Enabled = true;
                txtGRH.Enabled = false;
                rdtGRH.Checked = false;
                rdtAllH.Checked = false;
            }
        }

        private void rdtClassO_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtClassO.Checked)
            {
                cmbClassO.Enabled = true;
                rdtGRO.Checked = false;
                txtGRO.Enabled = false;
                rdtAllO.Checked = false;
            }
        }

        private void txtGRH_TextChanged(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rdtGRH_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtGRH.Checked)
            {
                cmbClassH.Enabled = false;
                txtGRH.Enabled = true;
                rdtClassH.Checked = false;
                rdtAllH.Checked = false;
            }
        }

        private void rdtAllH_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtAllH.Checked)
            {
                cmbClassH.Enabled = false;
                txtGRH.Enabled = false;
                rdtGRH.Checked = false;
                rdtClassH.Checked = false;
            }
        }

        private void rdtGRO_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtGRO.Checked)
            {
                cmbClassO.Enabled = false;
                rdtClassO.Checked = false;
                txtGRO.Enabled = true;
                rdtAllO.Checked = false;
            }
        }

        private void rdtAllO_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtAllO.Checked)
            {
                cmbClassO.Enabled = false;
                rdtGRO.Checked = false;
                txtGRO.Enabled = false;
                rdtAllO.Checked = true;
            }
        }

        private void rdtClassRe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtClassRe.Checked)
            {
                rdtGRRe.Checked = false;
                cmbClassRe.Enabled = true;
                txtGRRe.Enabled = false;
            }
        }

        private void rdtGRRe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdtGRRe.Checked)
            {
                rdtClassRe.Checked = false;
                cmbClassRe.Enabled = false;
                txtGRRe.Enabled = true;
            }
        }

        private void cmbFeesType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFeesType.SelectedIndex == 0)
            {

            }
            else if (cmbFeesType.SelectedIndex == 1)
            {

            }
            else if (cmbFeesType.SelectedIndex == 2)
            {

            }
        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbClassR_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTutionFees_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void cmbMonth_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbMonthR_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                LoadRecieveGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void numUDYear_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void numUDR_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                LoadRecieveGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtChallan_TextChanged(object sender, EventArgs e)
        {
            try
            {

                dgVoucher.Rows.Clear();
                if (txtChallan.Text != string.Empty)
                {
                    var result = Context.Vouchers.Where(t => t.VoucherNumber.ToString() == txtChallan.Text).Select(s => s).ToList();
                    for (int iCount = 0; iCount < result.Count; iCount++)
                    {

                        dgVoucher.Rows.Add(result[iCount].VoucherId, result[iCount].VoucherNumber, result[iCount].StudentName
                            , result[iCount].FatherName, result[iCount].Class, result[iCount].GRNo
                            , result[iCount].Discount, result[iCount].TutionFees, result[iCount].Arrears
                            , result[iCount].Total, result[iCount].AfterDueDate);
                    }
                    lblVCount.Text = dgVoucher.Rows.Count.ToString();
                    if (lblVCount.Text == "0")
                    {
                        btnVUpdate.Enabled = false;
                        btnPrn.Enabled = false;
                    }
                    else
                    {
                        btnVUpdate.Enabled = true;
                        btnPrn.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void rdClass_CheckedChanged(object sender, EventArgs e)
        {
            if (rdClass.Checked)
            {
                cmbClassV.Enabled = true;
                txtChallan.Enabled = false;
                rdChallan.Checked = false;
                LoadVoucherGrid();

            }
        }

        private void rdChallan_CheckedChanged(object sender, EventArgs e)
        {
            if (rdChallan.Checked)
            {
                txtVStu.Text = "";
                txtVFat.Text = "";
                txtVDis.Text = "";
                txtVFee.Text = "";
                txtVArr.Text = "";
                txtVTot.Text = "";
                txtVADD.Text = "";

                cmbClassV.Enabled = false;
                txtChallan.Enabled = true;
                rdClass.Checked = false;
                dgVoucher.Rows.Clear();
            }

        }

        private void cmbClassV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbClassV_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                LoadVoucherGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVUpdate_Click(object sender, EventArgs e)
        {
            txtVStu.BackColor = Color.White;
            txtVFat.BackColor = Color.White;
            txtVDis.BackColor = Color.White;
            txtVFee.BackColor = Color.White;
            txtVArr.BackColor = Color.White;
            txtVTot.BackColor = Color.White;
            txtVADD.BackColor = Color.White;

            if (txtVStu.Text == "")
            {
                txtVStu.BackColor = Color.Yellow;
                txtVStu.Focus();
                MessageBox.Show("Please input student name.");
                return;
            }
            if (txtVFat.Text == "")
            {
                txtVFat.BackColor = Color.Yellow;
                txtVFat.Focus();
                MessageBox.Show("Please input father name.");
                return;
            }
            if (txtVDis.Text == "")
            {
                txtVDis.BackColor = Color.Yellow;
                txtVDis.Focus();
                MessageBox.Show("Please input discount amount.");
                return;
            }
            if (txtVFee.Text == "")
            {
                txtVFee.BackColor = Color.Yellow;
                txtVFee.Focus();
                MessageBox.Show("Please input fees amount.");
                return;
            }
            if (txtVArr.Text == "")
            {
                txtVArr.BackColor = Color.Yellow;
                txtVArr.Focus();
                MessageBox.Show("Please input arrears amount.");
                return;
            }
            if (txtVTot.Text == "")
            {
                txtVTot.BackColor = Color.Yellow;
                txtVTot.Focus();
                MessageBox.Show("Please input total amount.");
                return;
            }
            if (txtVADD.Text == "")
            {
                txtVADD.BackColor = Color.Yellow;
                txtVADD.Focus();
                MessageBox.Show("Please input after due date amount.");
                return;
            }


            var result = Context.Vouchers.Where(t => t.VoucherId == Convert.ToInt32(lblVId.Text)).Select(s => s).ToList();
            if (result.Count > 0)
            {
                result[0].Discount = txtVDis.Text.ConvertDecimal();
                result[0].TutionFees = txtVFee.Text.ConvertDecimal();
                result[0].Arrears = txtVArr.Text.ConvertDecimal();
                result[0].Total = txtVTot.Text.ConvertDecimal();
                result[0].AfterDueDate = txtVADD.Text.ConvertDecimal();
                result[0].StudentName = txtVStu.Text;
                result[0].FatherName = txtVFat.Text;

                Context.SubmitChanges();

                var result1 = Context.StudentProfiles.Where(t => t.GeneralRegistrationNo == Convert.ToInt32(lblGRN.Text)).Select(s => s).ToList();
                if (result1.Count > 0)
                {
                    result1[0].Balance = txtVTot.Text.ConvertDecimal();

                    Context.SubmitChanges();
                    MessageBox.Show("Voucher updated successfully.");
                    txtVDis.Text = "";
                    txtVFee.Text = "";
                    txtVArr.Text = "";
                    txtVTot.Text = "";
                    txtVADD.Text = "";
                    txtVStu.Text = "";
                    txtVFat.Text = "";

                }
            }

            LoadVoucherGrid();
        }

        private void dgVoucher_RowEnter(object sender, DataGridViewCellEventArgs e)
        {

            lblVId.Text = dgVoucher[0, e.RowIndex].Value.ToString();
            lblGRN.Text = dgVoucher[5, e.RowIndex].Value.ToString();
            txtVStu.Text = dgVoucher[2, e.RowIndex].Value.ToString();
            txtVFat.Text = dgVoucher[3, e.RowIndex].Value.ToString();
            txtVDis.Text = dgVoucher[6, e.RowIndex].Value.ToString();
            txtVFee.Text = dgVoucher[7, e.RowIndex].Value.ToString();
            txtVArr.Text = dgVoucher[8, e.RowIndex].Value.ToString();
            txtVTot.Text = dgVoucher[9, e.RowIndex].Value.ToString();
            txtVADD.Text = dgVoucher[10, e.RowIndex].Value.ToString();

        }

        private void dgVoucher_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnPrn_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.GUIUtility.lstVoucher = new List<Voucher>();
                var VoucherNo = Context.Branches.Where(t => t.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(s => s).ToList();
                int VNo = Convert.ToInt32(VoucherNo[0].Serial);

                var resIssue = Context.Vouchers.Where(t => t.VoucherId == Convert.ToInt32(lblVId.Text)).Select(s => s).ToList();
                if (resIssue.Count > 0)
                {
                    if (resIssue[0].Paid != "Paid")
                    {
                        resIssue[0].Comments = "[Dupplicate of Voucher# " + resIssue[0].VoucherNumber + "] " + txtComments.Text;
                        resIssue[0].VoucherNumber = VNo;
                        VNo++;
                        Utility.GUIUtility.lstVoucher.Add(resIssue[0]);

                        VoucherNo[0].Serial = VNo;
                        Context.SubmitChanges();
                        frmPrintVoucher objForm = new frmPrintVoucher();
                        objForm.ShowDialog();

                    }
                    else
                    {
                        MessageBox.Show("Duplicate printing is not allowed for Paid vouchers");
                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cmbFeesTypeR_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label34_Click(object sender, EventArgs e)
        {

        }

        private void grpFeesCustom_Enter(object sender, EventArgs e)
        {

        }

        private void txtTutionFeesC_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkTwoMonth_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTwoMonth.Checked)
            {
                cmbMonth1.Enabled = true; 
            }
            else
            {
                cmbMonth1.Enabled=false; 
            }
        }

        private void cmbMonth1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}
