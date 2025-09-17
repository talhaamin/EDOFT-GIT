using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DataLayer;
using System.Linq;
using Microsoft.Reporting.WinForms;

namespace EdoftExpress
{
    public partial class frmStudentLists : EdoftExpress.frmTemplateDetail
    {
        public frmStudentLists()
        {
            InitializeComponent();
        }

        private void frmStudentLists_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.rpt.RefreshReport();
            try
            {
                DALDataContext Context = new DALDataContext();
                cmbClass.DataSource = Context.Sections.Select(s=> new{ClassName=s.Class.ClassName+s.SectionName,s.SectionId}).ToList();
                cmbList.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnDisplay_Click(object sender, EventArgs e)
        {
           
            try
            {
                DALDataContext Context = new DALDataContext();
               

                    rpt.LocalReport.DataSources.Clear();
                    rpt.Reset();
                    ReportParameter[] rptParam = new ReportParameter[4];
                    
                    ReportDataSource rptSource = new ReportDataSource();
                    
                    if (cmbList.SelectedIndex == 1)
                    {
                        rptSource.Name = "DataSetV_StudentProfile_V_StudentProfile";
                         var result = Context.V_StudentProfiles.Where(s => s.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Select(t => t).ToList();
                         rptSource.Value = result;
                         rptParam[0] = new ReportParameter("School", result[0].Name);
                         rptParam[1] = new ReportParameter("Branch", result[0].BranchName);
                         rptParam[2] = new ReportParameter("Address", result[0].Address);
                    }
                    else if (cmbList.SelectedIndex == 0)
                    {
                        rptSource.Name = "DataSetV_StudentProfile_V_StudentProfile";
                        var result3 = Context.V_StudentProfiles.Where(s => s.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && Convert.ToInt32(s.Active) == 0).Select(t => t).ToList();
                        rptSource.Value = result3;
                        rptParam[0] = new ReportParameter("School", result3[0].Name);
                        rptParam[1] = new ReportParameter("Branch", result3[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result3[0].Address);

                    }
                    else if (cmbList.SelectedIndex == 2 || cmbList.SelectedIndex == 3)
                    {
                        rptSource.Name = "DataSetV_StudentProfile_V_StudentProfile";
                        var result1 = Context.V_StudentProfiles.Where(s => s.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && Convert.ToInt32(s.Active) == 0).Select(t => t).ToList();
                        rptSource.Value = result1;
                        rptParam[0] = new ReportParameter("School", result1[0].Name);
                        rptParam[1] = new ReportParameter("Branch", result1[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result1[0].Address);
                    }
                    else if (cmbList.SelectedIndex == 4)
                    {
                        rptSource.Name = "DataSetV_StudentProfile_V_StudentProfile";
                        var result2 = Context.V_StudentProfiles.Select(t => t).OrderBy(s => s.GeneralRegistrationNo).ToList();
                        rptSource.Value = result2;
                        rptParam[0] = new ReportParameter("School", result2[0].Name);
                        rptParam[1] = new ReportParameter("Branch", result2[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result2[0].Address);
                    }

                    else if (cmbList.SelectedIndex == 5)
                    {
                        rptSource.Name = "DataLayer_V_FeesManagement";
                        var result3 = Context.V_FeesManagements.Where(s => s.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Select(t => t).ToList();
                        rptSource.Value = result3;
                        rptParam[0] = new ReportParameter("School", result3[0].Name);
                        rptParam[1] = new ReportParameter("Branch", result3[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result3[0].Address);

                    }
                    else if (cmbList.SelectedIndex == 6)
                    {
                        rptSource.Name = "DataLayer_V_FeesManagement";
                        var result4 = Context.V_FeesManagements.Where(s => s.Discount>0).Select(t => t).ToList();
                        rptSource.Value = result4;
                        rptParam[0] = new ReportParameter("School", result4[0].Name);
                        rptParam[1] = new ReportParameter("Branch", result4[0].BranchName);
                        rptParam[2] = new ReportParameter("Address", result4[0].Address);

                    }

                    if (cmbList.SelectedIndex == 6)
                    {
                        rptParam[3] = new ReportParameter("Class", "All Classes");
                    }
                    else
                    {
                        rptParam[3] = new ReportParameter("Class", cmbClass.Text);
                    }
                    
                    rpt.LocalReport.DataSources.Add(rptSource);
                //0 Student List Existing
                //1 Student List All
                //2 Student Addresses
                //3 Student Contacts
                //4 Student Register

                    if (cmbList.SelectedIndex == 0 || cmbList.SelectedIndex == 1) 
                    {
                        rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Student.rptStudentList.rdlc";
                        rpt.LocalReport.SetParameters(rptParam);
                        rpt.RefreshReport();
                    }
                    else if (cmbList.SelectedIndex == 2)
                    {
                        rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Student.rptStudentAddress.rdlc";
                        rpt.LocalReport.SetParameters(rptParam);
                        rpt.RefreshReport();
                    }
                    else if (cmbList.SelectedIndex == 3)
                    {
                        rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Student.rptStudentContacts.rdlc";
                        rpt.LocalReport.SetParameters(rptParam);
                        rpt.RefreshReport();
                    }
                    else if (cmbList.SelectedIndex == 4)
                    {
                        rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Student.rptStudentRegister.rdlc";
                        rpt.LocalReport.SetParameters(rptParam);
                        rpt.RefreshReport();
                    }
                    else if (cmbList.SelectedIndex == 5 || cmbList.SelectedIndex == 6)
                    {
                        rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Student.rptStudentListDiscount.rdlc";
                        rpt.LocalReport.SetParameters(rptParam);
                        rpt.RefreshReport();
                    }
                    
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
