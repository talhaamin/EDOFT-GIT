using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using DomainLayer;
using DataLayer;
using Utility;
using Microsoft.Reporting.WinForms;

namespace EdoftExpress
{
    public partial class frmPrintFeesClearance : EdoftExpress.frmTemplateDetail
    {
        int serial;
        DALDataContext objContext = new DALDataContext();
        public frmPrintFeesClearance()
        {
            InitializeComponent();
        }

        private void frmPrintFeesClearance_Load(object sender, EventArgs e)
        {

            try
            {
                objContext = new DALDataContext();
                var challan = objContext.FeesVouchers.Where(s => s.StudentId == GlobalVariabel.iStudentId && s.Paid == "Not Paid").ToList();
                var challanS = objContext.FeesVoucherSerials.Where(s => s.Serial == challan[0].Serial).ToList();

                serial = Convert.ToInt32(objContext.FeesVoucherSerials.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.Section.Class.BranchId).Single()).Max(s => s.Serial)) + 1;
                ReportDataSource rptSource = new ReportDataSource();
                ReportDataSource rptFeesDetailSource = new ReportDataSource();
                FeesVoucher objV = new FeesVoucher();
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
                var update = (objContext.Branches.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.Section.Class.BranchId).Single())).Single();
                update.Serial = serial;
                challanS[0].Paid = "" + serial;
                foreach (var obj in challan)
                {
                    objV = new FeesVoucher();
                    obj.Paid = "" + serial;
                    objV.Address = obj.Address;
                    var amount = challan.Where(s => s.Serial == obj.Serial).Sum(r => r.Amount).Value;
                    var discount = challan.Where(s => s.Serial == obj.Serial).Sum(r => r.Discount).Value;
                    objV.Amount = obj.Amount;
                    objV.TotalAmount = amount - discount;
                    objV.AmountType = obj.AmountType;
                    objV.Balance = obj.Balance;
                    objV.BranchName = obj.BranchName;
                    objV.ClassName = obj.ClassName;
                    objV.Comments = obj.Comments;
                    objV.Description = obj.Description;
                    objV.Discount = obj.Discount;
                    objV.DueDate = dtpkDueDate.Value.Date.AddDays(10.0).ToShortDateString();
                    objV.FatherName = obj.FatherName;
                    objV.FeesAccountId = obj.FeesAccountId;
                    objV.FeesTypeId = obj.FeesTypeId;
                    objV.FirstName = obj.FirstName;
                    objV.GeneralRegistrationNo = obj.GeneralRegistrationNo;
                    objV.IssueDate = dtpkDueDate.Value.Date.ToShortDateString();
                    objV.LastName = obj.LastName;
                    objV.MasterSerial = serial;
                    objV.MiddleName = obj.MiddleName;
                    objV.Name = obj.Name;
                    objV.Paid = "Not Paid";
                    objV.RollNo = obj.RollNo;
                    objV.SectionName = obj.SectionName;
                    objV.Serial = serial;
                    objV.Session = obj.Session;
                    objV.StudentId = obj.StudentId;
                    objContext.FeesVouchers.InsertOnSubmit(objV);

                }
                FeesVoucherSerial objFVS = new FeesVoucherSerial();
                objFVS.BranchId = challan[0].StudentProfile.Section.Class.BranchId;
                objFVS.DueDate = dtpkDueDate.Value.Date.AddDays(10.0);
                objFVS.IssueDate = dtpkDueDate.Value.Date;
                objFVS.MasterSerial = serial;
                objFVS.Paid = "Not Paid";
                objFVS.Serial = serial;
                objFVS.Session = challan[0].Session;
                objFVS.StudentId = challan[0].StudentId;
                objContext.FeesVoucherSerials.InsertOnSubmit(objFVS);







                objContext.SubmitChanges();

            }

            catch (Exception ex)
            { 
            
            
            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            objContext = new DALDataContext();
            var challan = objContext.FeesVouchers.Where(s => s.StudentId == GlobalVariabel.iStudentId && s.Paid == ""+serial).ToList();
            //int serial = Convert.ToInt32(objContext.FeesVoucherSerials.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.BranchId).Single()).Max(s => s.Serial)) + 1;
            ReportDataSource rptSource = new ReportDataSource();
            ReportDataSource rptFeesDetailSource = new ReportDataSource();
           // FeesVoucher objVoucher = new FeesVoucher();
         //   FeesVoucherSerial objFVS = new FeesVoucherSerial();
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
           // var update = (objContext.Branches.Where(s => s.BranchId == objContext.StudentProfiles.Where(r => r.StudentId == GlobalVariabel.iStudentId).Select(t => t.BranchId).Single())).Single();
          //  update.Serial = serial;
            
           // objContext.SubmitChanges();
            this.rptv.RefreshReport();
        }

        private void frmPrintFeesClearance_FormClosing(object sender, FormClosingEventArgs e)
        {
            objContext = null;
        }
    }
}
