using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Collections;
using System.Linq;
using DomainLayer;
using DataLayer;
using Utility;
using EdoftExpress;



namespace EdoftExpress
{
    public partial class frmPrinFeesClearnceM : EdoftExpress.frmTemplateDetail
    {
        public frmPrinFeesClearnceM()
        {
            InitializeComponent();
        }

        private void frmPrinFeesClearnceM_Load(object sender, EventArgs e)
        {
            DALDataContext objContext = new DALDataContext();
           
            int[] IDs = new int[Utility.GUIUtility.FeesList.Count];
            for (int i = 0; i < Utility.GUIUtility.FeesList.Count; i++)
            {
                IDs[i] = Convert.ToInt32(Utility.GUIUtility.FeesList[i]);
            }
            var challan = objContext.FeesVouchers.Where(s=>IDs.Contains(Convert.ToInt32(s.StudentId)) && s.Paid == "Not Paid").ToList();
            int serial = Convert.ToInt32(objContext.FeesVoucherSerials.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.Section.Class.BranchId).Single()).Max(s => s.Serial)) + 1;
            ReportDataSource rptSource = new ReportDataSource();
            ReportDataSource rptFeesDetailSource = new ReportDataSource();
            FeesVoucher objVoucher = new FeesVoucher();
            ReportParameter[] param = new ReportParameter[4];
            param[0] = new ReportParameter("IssueDate", dtpkDueDate.Value.Date.ToShortDateString());
            param[1] = new ReportParameter("DueDate", dtpkDueDate.Value.Date.AddDays(10.0).ToShortDateString());
            param[2] = new ReportParameter("Serial", Convert.ToString(serial));
            param[3] = new ReportParameter("Comments", txtComments.Text);
            rptSource.Name = "DataSetFeesChallan_FeesVoucher";
            rptSource.Value = challan;
            rptv.LocalReport.DataSources.Add(rptSource);
            rptv.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFoundationFeeChallanClearance.rdlc";
            rptv.LocalReport.SetParameters(param);
            this.rptv.RefreshReport();
            //var update = (objContext.Branches.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.BranchId).Single())).Single();
            //update.Serial = serial;
            //objContext.SubmitChanges();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            DALDataContext objContext = new DALDataContext();
            int[] IDs = new int[Utility.GUIUtility.FeesList.Count];
            for (int i = 0; i < Utility.GUIUtility.FeesList.Count; i++)
            {
                IDs[i] = Convert.ToInt32(Utility.GUIUtility.FeesList[i]);
            }
            var challan = objContext.FeesVouchers.Where(s => IDs.Contains(Convert.ToInt32(s.StudentId)) && s.Paid == "Not Paid").ToList();
            int serial = Convert.ToInt32(objContext.FeesVoucherSerials.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.Section.Class.BranchId).Single()).Max(s => s.Serial)) + 1;
            ReportDataSource rptSource = new ReportDataSource();
            ReportDataSource rptFeesDetailSource = new ReportDataSource();
            FeesVoucher objVoucher = new FeesVoucher();
            ReportParameter[] param = new ReportParameter[4];
            param[0] = new ReportParameter("IssueDate", dtpkIssueDate.Value.Date.ToShortDateString());
            param[1] = new ReportParameter("DueDate", dtpkDueDate.Value.Date.ToShortDateString());
            param[2] = new ReportParameter("Serial", Convert.ToString(serial));
            param[3] = new ReportParameter("Comments", txtComments.Text);
            rptSource.Name = "DataSetFeesChallan_FeesVoucher";
            rptSource.Value = challan;
            rptv.LocalReport.DataSources.Add(rptSource);
            rptv.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFoundationFeeChallanClearance.rdlc";
            rptv.LocalReport.SetParameters(param);
            //var update = (objContext.Branches.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.BranchId).Single())).Single();
            //update.Serial = serial;
            //objContext.SubmitChanges();
            this.rptv.RefreshReport();
        }

    }
}
