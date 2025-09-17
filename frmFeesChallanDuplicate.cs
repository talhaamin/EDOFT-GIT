using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using DataLayer;
using Microsoft.Reporting.WinForms;

namespace EdoftExpress
{
    public partial class frmFeesChallanDuplicate : EdoftExpress.frmTemplateDetail
    {
        public frmFeesChallanDuplicate()
        {
            InitializeComponent();
        }

        private void frmFeesChallanDuplicate_Load(object sender, EventArgs e)
        {
           int[] Serials = new int[GlobalVariabel.SerialList.Count]; 

             for (int i = 0; i <GlobalVariabel.SerialList.Count; i++)
            {
                Serials[i] = Convert.ToInt32(GlobalVariabel.SerialList[i]);
            }
            DALDataContext objContext = new DALDataContext();
            var challan = objContext.FeesVouchers.Where(s => Serials.Contains(Convert.ToInt32(s.Serial))).ToList();

            ReportDataSource rptSource = new ReportDataSource();
            ReportDataSource rptFeesDetailSource = new ReportDataSource();
            FeesVoucher objVoucher = new FeesVoucher();

            rptSource.Name = "DataSetFeesChallan_FeesVoucher";
            rptSource.Value = challan;
            rptvFeesChallanDuplicate.LocalReport.DataSources.Add(rptSource);
            rptvFeesChallanDuplicate.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.HaqFoundationFeeChallanDuplicate.rdlc";
            this.rptvFeesChallanDuplicate.RefreshReport();






           
        }
    }
}
