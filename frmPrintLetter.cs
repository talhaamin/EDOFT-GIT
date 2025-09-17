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
    public partial class frmPrintLetter : EdoftExpress.frmTemplateDetail
    {
        public frmPrintLetter()
        {
            InitializeComponent();
        }

        private void frmPrintLetter_Load(object sender, EventArgs e)
        {
            try
            {

                DALDataContext objContext = new DALDataContext();
                ReportDataSource rptSource = new ReportDataSource();
                rptSource.Name = "DataSetV_StudentProfile_V_StudentProfile";
                int[] IDs = new int[Utility.GUIUtility.FeesList.Count];


                  for (int i = 0; i < Utility.GUIUtility.FeesList.Count; i++)
                  {
                      IDs[i] = Convert.ToInt32(Utility.GUIUtility.FeesList[i]);
                  }
                var result = objContext.V_StudentProfiles.Where(t=>t.BranchId==Utility.GUIUtility.intBranchSelectedValue).Select(s=>s).ToList();
                rptSource.Value = result.Where(t => IDs.Contains(t.StudentId));
                ReportParameter[] param = new ReportParameter[1];
                param[0] = new ReportParameter("ParamBody", Utility.GUIUtility.strBody);
                rptViewer.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.FeeReminderLetter.rdlc";
                rptViewer.LocalReport.DataSources.Add(rptSource);
                rptViewer.LocalReport.SetParameters(param);
                this.rptViewer.RefreshReport();
           
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        
        }

        private void btnPrintList_Click(object sender, EventArgs e)
        {
            try
            {
                this.rptViewer.RefreshReport();
                DALDataContext objContext = new DALDataContext();
                ReportDataSource rptSource = new ReportDataSource();
                rptViewer.Reset();
                 
                rptSource.Name = "DataSetV_StudentProfile_V_StudentProfile";
                int[] IDs = new int[Utility.GUIUtility.FeesList.Count];


                for (int i = 0; i < Utility.GUIUtility.FeesList.Count; i++)
                {
                    IDs[i] = Convert.ToInt32(Utility.GUIUtility.FeesList[i]);
                }
                var result = objContext.V_StudentProfiles.Where(t => t.BranchId == Utility.GUIUtility.intBranchSelectedValue).Select(s => s).ToList();
                rptSource.Value = result.Where(t => IDs.Contains(t.StudentId));
                rptViewer.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.rptAddressList.rdlc";
                rptViewer.LocalReport.DataSources.Add(rptSource);
                this.rptViewer.RefreshReport();
            
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void frmPrintLetter_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Utility.GUIUtility.FeesList.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



    }
}
