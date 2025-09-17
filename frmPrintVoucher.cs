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
using DataLayer;
using EdoftExpress;


namespace EdoftExpress
{
    public partial class frmPrintVoucher : EdoftExpress.frmTemplateDetail
    {
        public string ReportType;

        public frmPrintVoucher()
        {
            InitializeComponent();
        }

        private void frmPrintVoucher_Load(object sender, EventArgs e)
        {
            try
            {
                DALDataContext Context = new DALDataContext();

           
           

            ReportDataSource rptSource = new ReportDataSource();
            ReportParameter[] rptParam = new ReportParameter[2];
            Voucher objVoucher = Utility.GUIUtility.lstVoucher[0];
            rptParam[0] = new ReportParameter("IssueDate", Convert.ToString(objVoucher.IssueDate.Value.Date.ToShortDateString()));
            rptParam[1] = new ReportParameter("DueDate", Convert.ToString(objVoucher.DueDate.Value.Date.ToShortDateString()));
            rptViewer.LocalReport.DataSources.Clear(); 
            rptSource.Name = "DataSetVoucher_Voucher";
            
            rptSource.Value = Utility.GUIUtility.lstVoucher.ToList();
            rptViewer.LocalReport.DataSources.Add(rptSource);
            
                if(ReportType=="Custom")
                {
                    rptViewer.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFoundationFeesChallanCustom.rdlc";
                }
                else if (ReportType == "Fine")
                {
                    rptViewer.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFoundationFeesChallanFine.rdlc";
                }
                else
                {
                    rptViewer.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFoundationFeesChallan.rdlc";
                }
            
            rptViewer.LocalReport.SetParameters(rptParam);
         
            rptViewer.RefreshReport();
            }
            catch(Exception ex)
            {
            MessageBox.Show(ex.Message);
            }




        }
    }
}
