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
using Microsoft.Reporting.WinForms;


namespace EdoftExpress
{
    public partial class frmPrintReport : EdoftExpress.frmTemplateDetail
    {
        public frmPrintReport()
        {
            InitializeComponent();
            
        }

        private void frmPrintReport_Load(object sender, EventArgs e)
        {
           
            this.rptView.RefreshReport();
            DomainContext objContext = new DomainContext(new ManageInstitute());
            
            switch (GlobalVariabel.ReportName)
            {
                case "Notice":
                    {
                        IList objList = new ArrayList();

                        ReportParameter[] paramo = new ReportParameter[3];
                        paramo[0] = new ReportParameter("Param_Date", EdoftExpress.Utility.GUIUtility.rptDate);
                        paramo[1] = new ReportParameter("Param_CC", EdoftExpress.Utility.GUIUtility.rptCC);
                        paramo[2] = new ReportParameter("Param_Closing", EdoftExpress.Utility.GUIUtility.rptClosing);

                        rptView.LocalReport.DataSources.Clear();
                        rptView.Reset();
                        rptView.LocalReport.ReportPath = "E:\\EDOFT-Project\\EDOFTExpress\\Reports\\Notice\\rptNotice.rdlc";
                        objContext.AddField(EntityMapper.Notice.NOTICEID, EdoftExpress.Utility.GUIUtility.intNoticeId);
                        objList = objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_ID);
                        rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet2_Notice", objList));
                        rptView.LocalReport.SetParameters(paramo);
                        rptView.RefreshReport();
                        break;
                    }


                case "Fees Challan":
                    { 
                   
            DALDataContext objDal = new DALDataContext();
           IList objList1 = new ArrayList();
            var Result = from objSchool in objDal.Schools
                         join objBranch in objDal.Branches on objSchool.SchoolId equals objBranch.SchoolId
                         join objClass in objDal.Classes on objBranch.BranchId equals objClass.BranchId
                         join objSection in objDal.Sections on objClass.ClassesId equals objSection.ClassesId
                         join objStudent in objDal.StudentProfiles on objSection.SectionId equals objStudent.SectionId
                         where objStudent.StudentId == GlobalVariabel.iStudentId
                         select new { objSchool.Name, objBranch.BranchName, objClass.ClassName, objSection.SectionName, objStudent.FirstName, objStudent.FatherName, objStudent.GeneralRegistrationNo,
                                      objSchool.Address,         
                                      objStudent.RollNo,
                                    };

            Hashtable objHash = new Hashtable();
            ArrayList objList = new ArrayList();
            foreach (var obj in Result)
            {
                objHash = new Hashtable();
                objHash.Add("Name",obj.Name);
                objHash.Add("Address", obj.Address);
                objHash.Add("BranchName",obj.BranchName);
                objHash.Add("ClassName","Level: "+ obj.ClassName);
                objHash.Add("SectionName", "Section: "+ obj.SectionName);
                objHash.Add("FirstName", "Student: " + obj.FirstName);
                objHash.Add("FatherName", "Father: " + obj.FatherName);
                objHash.Add("GeneralRegistrationNo", "G.R. No.: " + obj.GeneralRegistrationNo);
                objHash.Add("RollNo", "Roll No: " + obj.RollNo);
                objList.Add(objHash);
            }          


           ReportParameter[] param = new ReportParameter[13];
                                             
            param[0] = new ReportParameter("ParamSchool",Convert.ToString(objHash["Name"]));
            param[1] = new ReportParameter("ParamBranch", Convert.ToString(objHash["BranchName"]));
            param[2] = new ReportParameter("ParamClass", Convert.ToString(objHash["ClassName"]));
            param[3] = new ReportParameter("ParamSection", Convert.ToString(objHash["SectionName"]));
            param[4] = new ReportParameter("ParamFirstName", Convert.ToString(objHash["FirstName"]));
            param[5] = new ReportParameter("ParamFather", Convert.ToString(objHash["FatherName"]));
            param[6] = new ReportParameter("ParamGR", Convert.ToString(objHash["GeneralRegistrationNo"]));
            param[7] = new ReportParameter("ParamRollNo", Convert.ToString(objHash["RollNo"]));
            param[8] = new ReportParameter("ParamSerial", "###");
            param[9] = new ReportParameter("ParamTerm", Convert.ToString("Session: "+GlobalVariabel.FeesTerm));
            param[10] = new ReportParameter("ParamAddress", Convert.ToString(objHash["Address"]));
            param[11] = new ReportParameter("ParamIssueDate", Convert.ToString("Issue Date: "+GlobalVariabel.IssueDate));
            param[12] = new ReportParameter("ParamDueDate", Convert.ToString("Due Date: "+GlobalVariabel.DueDate));
            rptView.LocalReport.DataSources.Clear();
            rptView.Reset();
            rptView.LocalReport.ReportPath = "E:\\EDOFT-Project\\EDOFTExpress\\Reports\\Fees\\FeesChallan-1.rdlc";
            rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataLayer_School", objList));
            rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataLayer_V_FeesManagement", objList));
            rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("System_Data_Linq_EntitySet_1", objList));
            rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet_VFeesChallan", objList));
            rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet1_VFeesDetail", objList));
            rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet3_V_PrintFeeChallan", objList));
            objContext.AddField(EntityMapper.FeesManagementDetail.FEESMANAGEMENTID, GlobalVariabel.iStudentId);
            objList1 = objContext.Load(EntityMapper.Entities.FEESMANAGEMENTDETAIL, DomainMapper.GET_FEESMANAGEMENTDETAILV_BY_ID);
            rptView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet_V_PrintFeeChallan", objList1));

            rptView.LocalReport.SetParameters(param);
            rptView.RefreshReport();
            break;
        }
                    
                default:
                    {
                        this.Close();
                        break;
                    }
            }
        }
    }
}
