using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Reporting.WinForms;
using DataLayer;
using DomainLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmFeesReports : EdoftExpress.frmTemplateDetail
    {
        public static DALDataContext Context = new DALDataContext();
        public frmFeesReports()
        {
            InitializeComponent();
        }

        private void frmFeesReports_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            BindCombo();
         
            var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).ToList();
            ReportBind(result,0);
      

           // this.rptVFeeReport.RefreshReport();
        }


        void BindCombo()
        {
            try
            {
                var Result = Context.Sections.ToList();

                cmbSchool.DisplayMember = "Name";
                cmbSchool.ValueMember = "SchoolId";
                cmbBranch.DisplayMember = "BranchName";
                cmbBranch.ValueMember = "BranchId";
                cmbClass.DisplayMember="ClassSection";
                cmbClass.ValueMember="SectionId";
                var rSchool = Result.Select(t=> new {t.Class.Branch.School.Name,t.Class.Branch.School.SchoolId}).Distinct();
                cmbSchool.DataSource = rSchool.ToList();
                var rBranch = Result.Where(s=>s.Class.Branch.School.SchoolId==Convert.ToInt32(cmbSchool.SelectedValue)).Select(t=> new {t.Class.Branch.BranchId,t.Class.Branch.BranchName}).Distinct();
                cmbBranch.DataSource = rBranch.ToList();
                var rClassSection = Result.Where(s => s.Class.Branch.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).Select(t => new { ClassSection = t.Class.ClassName + t.SectionName, t.SectionId }).Distinct().ToList();
                cmbClass.DataSource = rClassSection.ToList();


            }
            catch (Exception ex)
            { 
            
            }
        
        }

      
        private void chkFilter_CheckStateChanged(object sender, EventArgs e)
        {

            if (chkFilter.CheckState == CheckState.Checked)
            {
                panDailyReport.Enabled = true;
                dtpkFromDate_ValueChanged(sender,e);

            }
            else if (chkFilter.CheckState == CheckState.Unchecked)
            {
                panDailyReport.Enabled = false;

                if (chkcmbClass.CheckState == CheckState.Checked)
                {
                    cmbClass_SelectionChangeCommitted(sender,e);
                }
                else
                {
                    var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).ToList();
                    ReportBind(result,0);
                
                }
            }


        }

        private void chkcmbClass_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkcmbClass.CheckState == CheckState.Checked)
            {
                 cmbClass.Enabled = true;
                 cmbClass_SelectionChangeCommitted(sender, e);
            }



            else if (chkcmbClass.CheckState == CheckState.Unchecked)
            {
                cmbClass.Enabled = false;
                if (chkFilter.CheckState == CheckState.Checked)
                {
                    dtpkFromDate_ValueChanged(sender, e);
                }
                else
                {
                    var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).ToList();
                    ReportBind(result,0);
                }
            }
        }

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue) && s.SectionId== Convert.ToInt32(cmbClass.SelectedValue)).ToList();
            ReportBind(result,0);

        }

      

        private void dtpkFromDate_ValueChanged(object sender, EventArgs e)
        {
            if (chkcmbClass.CheckState == CheckState.Checked)
            {
                var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue) && s.SectionId == Convert.ToInt32(cmbClass.SelectedValue) &&( Convert.ToDateTime(s.ReceiveTime) >=dtpkFromDate.Value && Convert.ToDateTime(s.ReceiveTime)<=dtpkTodate.Value) ).ToList();
                ReportBind(result,0);
            }
            else if (chkcmbClass.CheckState == CheckState.Unchecked)
            {
                var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue) && (Convert.ToDateTime(s.ReceiveTime) >= dtpkFromDate.Value && Convert.ToDateTime(s.ReceiveTime) <= dtpkTodate.Value)).ToList();
                ReportBind(result,0);
            }

        }

        void ReportBind(IList<V_FeeCollectionHistory> result,int i)
        {
            try
            {
                rptVFeeReport.Reset();
                ReportDataSource rptSource = new ReportDataSource();
                ReportParameter[] rptParameter = new ReportParameter[4];
                rptVFeeReport.LocalReport.DataSources.Clear();
                rptVFeeReport.RefreshReport();
                rptParameter[0] = new ReportParameter("School", cmbSchool.Text);
                rptParameter[1] = new ReportParameter("Branch", cmbBranch.Text);
                rptParameter[2] = new ReportParameter("Address", "");
                rptParameter[3] = new ReportParameter("Date", DateTime.Today.ToShortDateString());
                rptSource.Name = "DataSetFeesChallan_V_FeeCollectionHistory";
                rptSource.Value = result;
                rptVFeeReport.LocalReport.DataSources.Add(rptSource);
               
                switch (i)
                {

                    case 0:
                        {
                            rptVFeeReport.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.YearlyFeesCollectionReport.rdlc";
                           
                            break;
                        }
                    case 1:
                        {
                            rptVFeeReport.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.MonthlyFeesCollectionReport.rdlc";
                                                                         
                            break;
                          
                        }
                    case 2:
                        {
                            rptVFeeReport.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.YearlyReport.rdlc";
                           
                            
                            break;
                        }
                    case 3:
                        {
                           
                            
                            break;
                        }
                }

                rptVFeeReport.LocalReport.SetParameters(rptParameter);
                this.rptVFeeReport.RefreshReport();
            }
            catch (Exception ex)
            {


            }

        }

        void OutstandingReportBind(IList<V_Outstanding> result)
        {
            try
            {
               
                ReportDataSource rptSource = new ReportDataSource();
                ReportParameter[] rptParameter = new ReportParameter[4];
                rptVFeeReport.Reset();
                rptVFeeReport.LocalReport.DataSources.Clear();


                rptParameter[0] = new ReportParameter("School", cmbSchool.Text);
                rptParameter[1] = new ReportParameter("Branch", cmbBranch.Text);
                rptParameter[2] = new ReportParameter("Address", "");
                rptParameter[3] = new ReportParameter("Date", DateTime.Today.ToShortDateString());
                rptSource.Name = "DataSetFeesChallan_V_Outstanding";
                rptSource.Value = result;
                rptVFeeReport.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.FeeOutstandingList.rdlc";
              
                rptVFeeReport.LocalReport.SetParameters(rptParameter);                            
                rptVFeeReport.LocalReport.DataSources.Add(rptSource);

                
                rptVFeeReport.RefreshReport();
            }
            catch (Exception ex)
            {


            }

        }







        private void tbcFeeCollection_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tbcFeeCollection.SelectedIndex)
            {
                case 0:
                    {
                        var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).ToList();
                        ReportBind(result,0);
                        break;
                    }
                case 1:
                    {
                        ReportBind(null, 1);
                        break;
                    }
                case 2:
                    {
                        ReportBind(null, 2);
                        break;
                       
                    }
            
            }
        }

        private void tbcFeeReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                switch (tbcFeeReports.SelectedIndex)
                {
                    case 0:
                        {
                            var result = Context.V_FeeCollectionHistories.Where(s => s.Paid == "Paid" && s.BranchId == Convert.ToInt32(cmbBranch.SelectedValue)).ToList();
                            ReportBind(result, 0);

                            break;
                        }
                    case 1:
                        {

                            break;
                        }
                    case 2:
                        {
                            var result = Context.V_Outstandings.ToList();
                            OutstandingReportBind(result);
                            break;
                        }

                }
            }
            catch (Exception ex)
            { 
            
            
            }


        }
    }
}
