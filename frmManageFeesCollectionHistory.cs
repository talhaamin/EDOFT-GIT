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
    public partial class frmManageFeesCollectionHistory : EdoftExpress.frmTemplateDetail
    {
        DALDataContext Context = new DALDataContext();
        IList<FeesVoucherSerial> statusList;
        bool load = false;
        bool status = false;
        public frmManageFeesCollectionHistory()
        {
            InitializeComponent();
        }

        private void frmManageFeesCollectionHistory_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;


            try
            {

                cmbInstituteH.DisplayMember = "Name";
                cmbInstituteH.ValueMember = "SchoolId";
                cmbBranchH.DisplayMember = "BranchName";
                cmbBranchH.ValueMember = "Branchid";
                cmbInstituteH.DataSource = Context.Schools.ToList();
                cmbBranchH.DataSource = Context.Branches.Where(s => s.BranchId == Convert.ToInt32(cmbInstituteH.SelectedValue)).ToList();
                cmbClass.DisplayMember = "C";
                cmbClass.ValueMember = "SectionId";
                cmbClass.DataSource = Context.Sections.Where(s => s.Class.Branch.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { C = q.Class.ClassName + q.SectionName, q.SectionId }).ToList();
                cmbFrom.DisplayMember = "IssueDate";
                cmbTo.DisplayMember = "IssueDate";
                var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).OrderByDescending(t => t.IssueDate).Distinct().ToList();
                var result2 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
                var result3 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
                cmbFrom.DataSource = result2;
                cmbTo.DataSource = result3;
                FillGrid(result1);
                load = true;
                cmbStatus.SelectedIndex = 0;



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

        }

        private void chkClassSec_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkClassSec.CheckState == CheckState.Checked)
            {
                cmbClass.Enabled = true;
                cmbClass_SelectionChangeCommitted(sender, e);
            }
            if (chkClassSec.CheckState == CheckState.Unchecked)
            {
                cmbClass.Enabled = false;
                cmbClass_SelectionChangeCommitted(sender, e);
            }

        }

        private void chkDate_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkDate.CheckState == CheckState.Checked)
            {
                cmbTo.Enabled = true;
                cmbFrom.Enabled = true;
                cmbFrom_SelectionChangeCommitted(sender, e);

            }
            if (chkDate.CheckState == CheckState.Unchecked)
            {
                cmbTo.Enabled = false;
                cmbFrom.Enabled = false;
                cmbFrom_SelectionChangeCommitted(sender, e);
            }
        }



        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (load)
                {
                    if (chkDate.CheckState == CheckState.Unchecked)
                    {
                        grdRecieptList.Rows.Clear();
                        if (cmbClass.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Distinct().ToList();
                            status = false;
                            FillGrid(result1);
                        }
                        else if (!cmbClass.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Distinct().ToList();
                            status = false;
                            FillGrid(result1);
                        }
                    }


                    else if (chkDate.CheckState == CheckState.Checked)
                    {
                        grdRecieptList.Rows.Clear();
                        if (cmbClass.Enabled)
                        {

                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text) && s.IssueDate <= Convert.ToDateTime(cmbTo.Text))).Distinct().ToList();
                            status = false;
                            FillGrid(result1);

                        }

                        else if (!cmbClass.Enabled)
                        {

                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text) && s.IssueDate <= Convert.ToDateTime(cmbTo.Text))).Distinct().ToList();
                            status = false;
                            FillGrid(result1);

                        }
                    }




                }
            }
            catch (Exception ex)
            {



            }
        }

        private void cmbFrom_SelectionChangeCommitted(object sender, EventArgs e)
        {


            try
            {
                if (load)
                {
                    if (chkClassSec.CheckState == CheckState.Unchecked)
                    {
                        grdRecieptList.Rows.Clear();

                        if (cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text).Date && s.IssueDate <= Convert.ToDateTime(cmbTo.Text).Date) && s.Paid == cmbStatus.Text).Distinct().ToList();
                            status = false;
                            FillGrid(result1);
                        }
                        else if (!cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.Paid == cmbStatus.Text).Distinct().ToList();
                            status = false;
                            FillGrid(result1);
                        }

                    }


                    else if (chkClassSec.CheckState == CheckState.Checked)
                    {
                        grdRecieptList.Rows.Clear();

                        if (cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && s.Paid == cmbStatus.Text && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text) && s.IssueDate <= Convert.ToDateTime(cmbTo.Text)) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Distinct().ToList();
                            status = false;
                            FillGrid(result1);

                        }

                        else if (!cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && s.Paid == cmbStatus.Text && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Distinct().ToList();
                            status = false;
                            FillGrid(result1);
                        }
                    }




                }
            }
            catch (Exception ex)
            {



            }




        }


        void FillGrid(IList<FeesVoucherSerial> result)
        {
            grdRecieptList.DataSource = null;
            grdRecieptList.Rows.Clear();

            for (int iRow = 0; iRow < result.Count; iRow++)
            {
                grdRecieptList.Rows.Add();
                grdRecieptList[0, iRow].Value = result[iRow].StudentProfile.Section.Class.ClassName;
                grdRecieptList[1, iRow].Value = result[iRow].StudentProfile.Section.SectionName;
                grdRecieptList[2, iRow].Value = result[iRow].Serial;
                grdRecieptList[3, iRow].Value = result[iRow].IssueDate;
                grdRecieptList[4, iRow].Value = result[iRow].StudentProfile.FirstName;
                grdRecieptList[5, iRow].Value = result[iRow].StudentProfile.FatherName;
                grdRecieptList[6, iRow].Value = result[iRow].StudentProfile.RollNo;

                var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                grdRecieptList[7, iRow].Value = total[0].TotalAmount;
                grdRecieptList[8, iRow].Value = result[iRow].Paid;
            }

            if (!status)
            {
                statusList = result;
            }
        }

        private void cmbStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {


            switch (cmbStatus.Text)
            {
                case "Both":
                    {
                        status = true;
                        FillGrid(statusList);
                        break;
                    }
                case "Paid":
                    {
                        status = true;
                        FillGrid(statusList.Where(s => s.Paid == "Paid").ToList());
                        break;
                    }
                case "Not Paid":
                    {
                        status = true;
                        var result = statusList.Where(s => s.Paid == "Not Paid").ToList();
                        FillGrid(result);
                        break;
                    }


            }


        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).OrderByDescending(t => t.IssueDate).Distinct().ToList();
            var result2 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
            var result3 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
            cmbFrom.DataSource = result2;
            cmbTo.DataSource = result3;
            cmbStatus.SelectedIndex = 0;
            chkClassSec.CheckState = CheckState.Unchecked;
            chkDate.CheckState = CheckState.Unchecked;
            FillGrid(result1);
        }

        private void grdRecieptList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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

        private void cmbInstituteH_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstituteH.SelectedValue));
                cmbBranchH.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                cmbClass.DataSource = Context.Sections.Where(s => s.Class.Branch.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { C = q.Class.ClassName + q.SectionName, q.SectionId }).ToList();
                cmbClass_SelectionChangeCommitted(sender, e);
                   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbBranchH_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                cmbClass.DataSource = Context.Sections.Where(s => s.Class.Branch.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { C = q.Class.ClassName + q.SectionName, q.SectionId }).ToList();
                cmbClass_SelectionChangeCommitted(sender, e);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }





        }
    }
