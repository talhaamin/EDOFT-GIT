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
    public partial class frmPrintFeeVoucher : EdoftExpress.frmTemplateDetail
    {
        public frmPrintFeeVoucher()
        {
            InitializeComponent();
        }
        private void frmPrintFeeVoucher_Load(object sender, EventArgs e)
        {
            DALDataContext objContext = new DALDataContext();
            int[] IDs = new int[Utility.GUIUtility.FeesList.Count];
            int[] FeesTypeIds = new int[Utility.GUIUtility.FeesTypeList.Count];
            V_HaqFoundationFeesVoucher objVoucher;
            FeesVoucherSerial objFeesVoucherSerial;
            int iSerial = GlobalVariabel.iSerial;
            for (int i = 0; i < Utility.GUIUtility.FeesList.Count; i++)
            {
                IDs[i] = Convert.ToInt32(Utility.GUIUtility.FeesList[i]);
                objFeesVoucherSerial = new FeesVoucherSerial();
                objFeesVoucherSerial.StudentId = IDs[i];
                objFeesVoucherSerial.BranchId = GlobalVariabel.iBranchId;
                objFeesVoucherSerial.DueDate = Convert.ToDateTime(GlobalVariabel.DueDate);
                objFeesVoucherSerial.IssueDate = Convert.ToDateTime(GlobalVariabel.IssueDate);
                objFeesVoucherSerial.Session = GlobalVariabel.FeesTerm;
                objFeesVoucherSerial.MasterSerial = GlobalVariabel.iSerial;
                objFeesVoucherSerial.Serial = iSerial++;
                objFeesVoucherSerial.Paid = "Not Paid";
                objContext.FeesVoucherSerials.InsertOnSubmit(objFeesVoucherSerial);

            }

            objContext.SubmitChanges();

            var update = (objContext.Branches.Where(s => s.BranchId == GlobalVariabel.iBranchId)).Single();
            update.Serial = iSerial++;
            objContext.SubmitChanges();


            for (int i = 0; i < Utility.GUIUtility.FeesTypeList.Count; i++)
            {
                FeesTypeIds[i] = Convert.ToInt32(Utility.GUIUtility.FeesTypeList[i]);
            }

            ReportDataSource rptSource = new ReportDataSource();
            ReportDataSource rptFeesDetailSource = new ReportDataSource();
            ReportParameter[] rptParameter = new ReportParameter[4];
            rptParameter[0] = new ReportParameter("IssueDate", GlobalVariabel.IssueDate);
            rptParameter[1] = new ReportParameter("DueDate", GlobalVariabel.DueDate);
            rptParameter[2] = new ReportParameter("Term", GlobalVariabel.FeesTerm);
            rptParameter[3] = new ReportParameter("Comments", GlobalVariabel.Comments);





            var result = objContext.V_HaqFoundationFeesVouchers.Where(s => IDs.Contains(s.StudentId) && s.MasterSerial == GlobalVariabel.iSerial);
            var result2 = (result.Where(s => FeesTypeIds.Contains(s.FeesTypeId))).ToList();
            {
                for (int i = 0; i < Utility.GUIUtility.FeesList.Count; i++)
                {

                    if (GlobalVariabel.AddSpecialFees)
                    {
                        objVoucher = new V_HaqFoundationFeesVoucher();
                        objVoucher.StudentId = Convert.ToInt32(Utility.GUIUtility.FeesList[i]);
                        objVoucher.Description = GlobalVariabel.AddFees.Description;
                        objVoucher.MasterSerial = GlobalVariabel.iSerial;
                        objVoucher.Amount = GlobalVariabel.AddFees.Amount;
                        objVoucher.Discount = GlobalVariabel.AddFees.Discount;
                        result2.Add(objVoucher);
                    }
                


                }
            }

            rptSource.Name = "DataSetFeesChallan_V_HaqFoundationFeesVoucher";
            rptSource.Value = result2;
            rptViewerFeesChallan.LocalReport.DataSources.Add(rptSource);
            rptViewerFeesChallan.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFoundationFeeChallan.rdlc";
            rptViewerFeesChallan.LocalReport.SetParameters(rptParameter);
            this.rptViewerFeesChallan.RefreshReport();
            FeesVoucher objFeesVoucher;
            foreach (var obj in result2)
            {

                objFeesVoucher = new FeesVoucher();
                objFeesVoucher.Address = obj.Address;
                var amount = result2.Where(s => s.Serial == obj.Serial).Sum(r => r.Amount).Value;
                var discount = result2.Where(s => s.Serial == obj.Serial).Sum(r => r.Discount).Value;
                objFeesVoucher.Amount = obj.Amount;
                objFeesVoucher.TotalAmount = amount - discount;
                 var StudentBalance = objContext.StudentProfiles.Where(s => s.StudentId == obj.StudentId).Single();
                StudentBalance.Balance += obj.Amount-obj.Discount;
                objFeesVoucher.AmountType = obj.AmountType;
                objFeesVoucher.BranchName = obj.BranchName;
                objFeesVoucher.ClassName = obj.ClassName;
                objFeesVoucher.Description = obj.Description;
                objFeesVoucher.Discount = obj.Discount;
                objFeesVoucher.FatherName = obj.FatherName;
                objFeesVoucher.FeesAccountId = obj.FeesAccountId;
                objFeesVoucher.FeesTypeId = obj.FeesTypeId;
                objFeesVoucher.FirstName = obj.FirstName;
                objFeesVoucher.LastName = obj.LastName;
                objFeesVoucher.MasterSerial = obj.MasterSerial;
                objFeesVoucher.MiddleName = obj.MiddleName;
                objFeesVoucher.Name = obj.Name;
                objFeesVoucher.RollNo = obj.RollNo;
                objFeesVoucher.GeneralRegistrationNo = obj.GeneralRegistrationNo;
                objFeesVoucher.SectionName = obj.SectionName;
                objFeesVoucher.Serial = obj.Serial;
                objFeesVoucher.StudentId = obj.StudentId;
                objFeesVoucher.Session = GlobalVariabel.FeesTerm;
                objFeesVoucher.IssueDate = GlobalVariabel.IssueDate;
                objFeesVoucher.DueDate = GlobalVariabel.DueDate;
                objFeesVoucher.Comments = GlobalVariabel.Comments;
                objFeesVoucher.Paid ="Not Paid";
                objContext.FeesVouchers.InsertOnSubmit(objFeesVoucher);


            }

            objContext.SubmitChanges();
             
            



        }
    }
}