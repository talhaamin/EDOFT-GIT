using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;
using Microsoft.Reporting.WinForms;

namespace EdoftExpress
{
    public partial class frmManageReports : Form
    {
        public frmManageReports()
        {
            InitializeComponent();
        }

        private void frmManageReports_Load(object sender, EventArgs e)
        {
            cmb1.SelectedIndex = EdoftExpress.Utility.GUIUtility.ComboIndex;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            //objForm1.penRightSide.Width = 184;
           
            this.WindowState = FormWindowState.Maximized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                if ( (cmb1.Text == "Institute" && cmb2.Text == "List") || (cmb1.Text == "User" && cmb2.Text == "List") )
                {
                    string path = "E:\\ShinersoftProject\\EDOFT\\EDOFTExpress\\Reports\\" + cmb1.Text + "\\" + cmb1.Text + cmb2.Text + ".rdlc";
                    string reportname = cmb1.Text + " " + cmb2.Text;
                    ReportParameter[] paramo = new ReportParameter[2];
                    if (cmb1.Text == "Institute")
                    {
                        IList objList = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                        ReportHelper.LoadReport(rvw, "DataLayer_School", objList, path, paramo, reportname, "");
                    }
                    else if (cmb1.Text == "User")
                    {
                        IList objList = objContext.Load(EntityMapper.Entities.USER, DomainMapper.GET_USERS);
                        ReportHelper.LoadReport(rvw, "DataLayer_User", objList, path, paramo, reportname, "");
                    }
                }
                else if ( (cmb1.Text == "Employee" && cmb2.Text == "List") || (cmb1.Text == "Student" && cmb2.Text == "List") )
                {
                    Utility.GUIUtility.TypeReportPopup = cmb1.Text + "," + cmb2.Text;

                    frmPopupReportsInstitute objform = new frmPopupReportsInstitute();
                    objform.lblInstitute.Visible = true;

                    objform.ShowDialog();
                    if (Utility.GUIUtility.ReportPopupReturn == null)
                        return;
                    string[] shortpath = ReportName(Utility.GUIUtility.ReportPopupReturn);
                    string reportname = cmb1.Text + " " + cmb2.Text;
                    string InstituteName = shortpath[1];
                    string path = "E:\\ShinersoftProject\\EDOFT\\EDOFTExpress\\Reports\\" + cmb1.Text + "\\" + cmb1.Text + cmb2.Text + ".rdlc";
                    ReportParameter[] paramo = new ReportParameter[2];

                    if (cmb1.Text == "Employee")
                    {
                        objContext.AddField(EntityMapper.Department.SCHOOLID, shortpath[0]);
                        IList objList = objContext.Load(EntityMapper.Entities.EMPLOYEE, DomainMapper.GET_EMPLOYEE_BY_SCHOOL_ID);
                        ReportHelper.LoadReport(rvw, "DataLayer_V_Employee", objList, path, paramo, reportname, "");
                    }
                    else if (cmb1.Text == "Student")
                    {
                        objContext.AddField(EntityMapper.Department.SCHOOLID, shortpath[0]);
                        IList objList = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_SCHOOL_ID_BY_VIEW);
                        ReportHelper.LoadReport(rvw, "DataLayer_V_StudentProfile", objList, path, paramo, reportname, "");
                    }
                }
                else if (cmb2.Text == "Branch" || cmb2.Text == "Department" || cmb2.Text == "Class")
                {
                    Utility.GUIUtility.TypeReportPopup = "Institute," + cmb2.Text;

                    frmPopupReportsInstitute objform = new frmPopupReportsInstitute();
                    objform.lblInstitute.Visible = true;

                    if (Utility.GUIUtility.TypeReportPopup != "Institute,Branch")
                        objform.lblBranch.Visible = true;
                    else
                    {
                        Point value = objform.lblBranch.Location;
                        objform.btnDisplay.Location = value;
                    }

                    objform.ShowDialog();
                    if (Utility.GUIUtility.ReportPopupReturn == null)
                        return;
                    string[] shortpath = ReportName(Utility.GUIUtility.ReportPopupReturn);
                    string InstituteName = shortpath[1];
                    string path = "E:\\ShinersoftProject\\EDOFT\\EDOFTExpress\\Reports\\" + cmb1.Text + "\\" + cmb2.Text + "\\" + cmb2.Text + "List.rdlc";
                    string reportname = cmb2.Text + " List";
                    ReportParameter[] paramo = new ReportParameter[2];
                    if (Utility.GUIUtility.TypeReportPopup == "Institute,Branch")
                    {
                        objContext.AddField(EntityMapper.Branch.SCHOOLID, shortpath[0]);
                        IList objList = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                        ReportHelper.LoadReport(rvw, "DataLayer_V_Branch", objList, path, paramo, reportname, InstituteName);
                    }
                    else if (Utility.GUIUtility.TypeReportPopup == "Institute,Department")
                    {
                        objContext.AddField(EntityMapper.Department.SCHOOLID, shortpath[0]);
                        objContext.AddField(EntityMapper.Department.BRANCHID, shortpath[2]);
                        IList objList = objContext.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_BRANCH_ID);
                        ReportHelper.LoadReport(rvw, "DataLayer_V_Department", objList, path, paramo, reportname, InstituteName);
                    }
                    else if (Utility.GUIUtility.TypeReportPopup == "Institute,Class")
                    {
                        objContext.AddField(EntityMapper.Classes.SCHOOLID, shortpath[0]);
                        objContext.AddField(EntityMapper.Classes.BRANCHID, shortpath[2]);
                        IList objList = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_VIEW);
                        ReportHelper.LoadReport(rvw, "DataLayer_V_Class", objList, path, paramo, reportname, InstituteName);
                    }
                }
                else if (cmb2.Text == "Fee Collection")
                {
                    Utility.GUIUtility.TypeReportPopup = "Institute," + cmb2.Text;
                    frmPopupReportsInstitute objform = new frmPopupReportsInstitute();
                    objform.ShowDialog();
                    if (Utility.GUIUtility.ReportPopupReturn == null)
                        return;
                    string[] shortpath = ReportName(Utility.GUIUtility.ReportPopupReturn);

                    string path = "E:\\ShinersoftProject\\EDOFT\\EDOFTExpress\\Reports\\Fees\\FeeCollection.rdlc";
                    string reportname = cmb2.Text;
                    ReportParameter[] paramo = new ReportParameter[2];

                    objContext.AddField(EntityMapper.FeesManagement.SCHOOLID, shortpath[0]);
                    objContext.AddField(EntityMapper.FeesManagement.PAYMENTDATE, dtpkFromDate.Text);
                    objContext.AddField(EntityMapper.FeesManagement.MODIFIEDON, dtpkToDate.Text);
                  //  IList objList = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_PAYMENTDATERANGE_BY_VIEW);
                 //   ReportHelper.LoadReport(rvw, "DataLayer_V_FeesManagement", objList, path, paramo, reportname, "");
                }
                else if (cmb2.Text == "Outstanding List")
                {
                    //Utility.GUIUtility.TypeReportPopup = "Institute," + cmb2.Text;
                    //frmPopupReportsInstitute objform = new frmPopupReportsInstitute();
                    //objform.ShowDialog();
                    //if (Utility.GUIUtility.ReportPopupReturn == null)
                    //    return;
                    //string[] shortpath = ReportName(Utility.GUIUtility.ReportPopupReturn);

                    //string path = "E:\\ShinersoftProject\\EDOFT\\EDOFTExpress\\Reports\\Fees\\OutstandingList.rdlc";
                    //string reportname = cmb2.Text;
                    //ReportParameter[] paramo = new ReportParameter[2];

                    //objContext.AddField(EntityMapper.StudentProfile.SCHOOLID, shortpath[0]);
                    //objContext.AddField(EntityMapper.StudentProfile.BRANCHID, shortpath[2]);
                    //string InstituteName = shortpath[1];
                    //IList objList = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BALANCE);
                    //ReportHelper.LoadReport(rvw, "DataLayer_V_OutstandingList", objList, path, paramo, reportname, InstituteName);
                }
                else if (cmb2.Text == "Yearly Collection")
                {

                 objContext = new DomainContext(new ManageInstitute());
                    DALDataContext objDal = new DALDataContext();
                    IList objList1 = new ArrayList();
                    var Result = from objSchool in objDal.Schools
                                 join objBranch in objDal.Branches on objSchool.SchoolId equals objBranch.SchoolId
                                 join objClass in objDal.Classes on objBranch.BranchId equals objClass.BranchId
                                 join objSection in objDal.Sections on objClass.ClassesId equals objSection.ClassesId
                                 join objStudent in objDal.StudentProfiles on objSection.SectionId equals objStudent.SectionId
                                 join objFeesManagement in objDal.FeesManagements on objStudent.StudentId equals objFeesManagement.StudentId
                                 where objFeesManagement.BranchId == 187
                                 select new
                                 {
                                     objSchool.Name,
                                     objBranch.BranchName,
                                     objClass.ClassName,
                                     objSection.SectionName,
                                     objStudent.FirstName,
                                     objStudent.FatherName,
                                     objFeesManagement.GeneralRegistrationNo,
                                     objSchool.Address,
                                     objFeesManagement.RecieptNo,
                                     objStudent.RollNo,
                                     objFeesManagement.FeesForMonth,
                                     objFeesManagement.FeesForYear
                                 };

                    Hashtable objHash = new Hashtable();
                    ArrayList objList = new ArrayList();
                    foreach (var obj in Result)
                    {
                        objHash = new Hashtable();
                        objHash.Add("Name", obj.Name);
                        objHash.Add("Address", obj.Address);
                        objHash.Add("BranchName", obj.BranchName);
                        objHash.Add("ClassName", "Level: " + obj.ClassName);
                        objHash.Add("SectionName", "Section: " + obj.SectionName);
                        objHash.Add("FirstName", "Student: " + obj.FirstName);
                        objHash.Add("FatherName", "Father: " + obj.FatherName);
                        objHash.Add("GeneralRegistrationNo", "G.R. No.: " + obj.GeneralRegistrationNo);
                        objHash.Add("RollNo", "Roll No: " + obj.RollNo);
                        objHash.Add("RecieptNo", "Serial: " + obj.RecieptNo);
                        objHash.Add("FeesForMonth", "Fees Term:  " + obj.FeesForMonth + "-" + " " + obj.FeesForYear);
                        objList.Add(objHash);
                    }


                    ReportParameter[] param = new ReportParameter[3];


                    //IList objList = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    param[0] = new ReportParameter("ParamSchool", Convert.ToString(objHash["Name"]));
                    param[1] = new ReportParameter("ParamBranch", Convert.ToString(objHash["BranchName"]));
                    param[2] = new ReportParameter("ParamAddress", Convert.ToString(objHash["Address"]));
                    //param[2] = new ReportParameter("ParamClass", Convert.ToString(objHash["ClassName"]));
                    //param[3] = new ReportParameter("ParamSection", Convert.ToString(objHash["SectionName"]));
                    //param[4] = new ReportParameter("ParamFirstName", Convert.ToString(objHash["FirstName"]));
                    //param[5] = new ReportParameter("ParamFather", Convert.ToString(objHash["FatherName"]));
                    //param[6] = new ReportParameter("ParamGR", Convert.ToString(objHash["GeneralRegistrationNo"]));
                    //param[7] = new ReportParameter("ParamRollNo", Convert.ToString(objHash["RollNo"]));
                    //param[8] = new ReportParameter("ParamSerial", Convert.ToString(objHash["RecieptNo"]));
                    //param[9] = new ReportParameter("ParamTerm", Convert.ToString(objHash["FeesForMonth"]));
                    
                    rvw.LocalReport.DataSources.Clear();
                    rvw.Reset();
                    rvw.LocalReport.ReportPath = "E:\\EDOFT-Project\\EDOFTExpress\\Reports\\Fees\\YearlyFeesCollectionReport.rdlc";
                    //rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataLayer_School", objList));
                    //rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataLayer_V_FeesManagement", objList));
                    //rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("System_Data_Linq_EntitySet_1", objList));
                    //rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet_VFeesChallan", objList));
                    //objContext.AddField(EntityMapper.FeesManagementDetail.FEESMANAGEMENTID, 8);
                    //objList1 = objContext.Load(EntityMapper.Entities.FEESMANAGEMENTDETAIL, DomainMapper.GET_FEESMANAGEMENTDETAILV_BY_ID);
                    //rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet1_VFeesDetail", objList1));

                    rvw.LocalReport.SetParameters(param);
                    rvw.RefreshReport();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                objContext = null;
            }
        }

        private void cmb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmb1.Text)
            {
                case "Institute":
                    {
                        cmb2.Items.Clear();
                        cmb2.Items.AddRange(new object[] {
                             "List", "Branch", "Department", "Class", "Fee Collection", "Outstanding List" });
                        cmb2.SelectedIndex = 0;
                        break;
                    }
                case "User":
                    {
                        cmb2.Items.Clear();
                        cmb2.Items.AddRange(new object[] {
                            "List" });
                        cmb2.SelectedIndex = 0;
                        break;
                    }
                case "Employee":
                    {
                        cmb2.Items.Clear();
                        cmb2.Items.AddRange(new object[] {
                            "List" });
                        cmb2.SelectedIndex = 0;
                        break;
                    }
                case "Student":
                    {
                        cmb2.Items.Clear();
                        cmb2.Items.AddRange(new object[] {
                            "List", "Fee Reciept" });
                        cmb2.SelectedIndex = 0;
                        break;
                    }
                case "Fees":
                    {
                        cmb2.Items.Clear();
                        cmb2.Items.AddRange(new object[] { "Yearly Collection", "Monthly Collection","Outstanding List" });
                        cmb2.SelectedIndex = 0;
                        break;
                    
                    }
            }
        }

        private String[] ReportName(string Name)
        {
            char delim = ',';
            string[] Values = null;
            Values = Name.Split(delim);
            return Values;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            DALDataContext objDal = new DALDataContext();
           IList objList1 = new ArrayList();
            var Result = from objSchool in objDal.Schools
                         join objBranch in objDal.Branches on objSchool.SchoolId equals objBranch.SchoolId
                         join objClass in objDal.Classes on objBranch.BranchId equals objClass.BranchId
                         join objSection in objDal.Sections on objClass.ClassesId equals objSection.ClassesId
                         join objStudent in objDal.StudentProfiles on objSection.SectionId equals objStudent.SectionId
                         join objFeesManagement in objDal.FeesManagements on objStudent.StudentId equals objFeesManagement.StudentId
                         where objFeesManagement.FeesManagementId == 1
                         select new { objSchool.Name, objBranch.BranchName, objClass.ClassName, objSection.SectionName, objStudent.FirstName, objStudent.FatherName, objFeesManagement.GeneralRegistrationNo,
                                      objSchool.Address,         
                                      objFeesManagement.RecieptNo,
                                      objStudent.RollNo,
                                      objFeesManagement.FeesForMonth,
                                      objFeesManagement.FeesForYear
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
                objHash.Add("RecieptNo", "Serial: " + obj.RecieptNo);
                objHash.Add("FeesForMonth", "Fees Term:  " + obj.FeesForMonth + "-" +" "+obj.FeesForYear);
                objList.Add(objHash);
            }          


           ReportParameter[] param = new ReportParameter[11];

            
           //IList objList = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
            param[0] = new ReportParameter("ParamSchool",Convert.ToString(objHash["Name"]));
            param[1] = new ReportParameter("ParamBranch", Convert.ToString(objHash["BranchName"]));
            param[2] = new ReportParameter("ParamClass", Convert.ToString(objHash["ClassName"]));
            param[3] = new ReportParameter("ParamSection", Convert.ToString(objHash["SectionName"]));
            param[4] = new ReportParameter("ParamFirstName", Convert.ToString(objHash["FirstName"]));
            param[5] = new ReportParameter("ParamFather", Convert.ToString(objHash["FatherName"]));
            param[6] = new ReportParameter("ParamGR", Convert.ToString(objHash["GeneralRegistrationNo"]));
            param[7] = new ReportParameter("ParamRollNo", Convert.ToString(objHash["RollNo"]));
            param[8] = new ReportParameter("ParamSerial", Convert.ToString(objHash["RecieptNo"]));
            param[9] = new ReportParameter("ParamTerm", Convert.ToString(objHash["FeesForMonth"]));
            param[10] = new ReportParameter("ParamAddress", Convert.ToString(objHash["Address"]));
            rvw.LocalReport.DataSources.Clear();
            rvw.Reset();
            rvw.LocalReport.ReportPath="E:\\EDOFT-Project\\EDOFTExpress\\Reports\\Fees\\FeesChallan.rdlc";
            rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataLayer_School",objList));
            rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataLayer_V_FeesManagement", objList));
            rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("System_Data_Linq_EntitySet_1", objList));
            rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet_VFeesChallan",objList));
            objContext.AddField(EntityMapper.FeesManagementDetail.FEESMANAGEMENTID, 8);
            objList1 = objContext.Load(EntityMapper.Entities.FEESMANAGEMENTDETAIL, DomainMapper.GET_FEESMANAGEMENTDETAILV_BY_ID);
            rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet1_VFeesDetail", objList1));
         
            rvw.LocalReport.SetParameters(param);
            rvw.RefreshReport();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            IList objList = new ArrayList();
            rvw.LocalReport.DataSources.Clear();
            rvw.Reset();
            rvw.LocalReport.ReportPath = "E:\\EDOFT-Project\\EDOFTExpress\\Reports\\Fees\\Practice32.rdlc";
            objContext.AddField(EntityMapper.FeesManagementDetail.FEESMANAGEMENTID, 8); 
            objList = objContext.Load(EntityMapper.Entities.FEESMANAGEMENTDETAIL, DomainMapper.GET_FEESMANAGEMENTDETAILV_BY_ID);
            rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet1_VFeesDetail", objList));
            rvw.RefreshReport();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            
            DomainContext objContext = new DomainContext(new ManageInstitute());
            IList objList = new ArrayList();
            rvw.LocalReport.DataSources.Clear();
            rvw.Reset();
            rvw.LocalReport.ReportPath = "E:\\EDOFT-Project\\EDOFTExpress\\Reports\\Notice\\rptNotice.rdlc";
            objContext.AddField(EntityMapper.Notice.NOTICEID, 15);
            objList = objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_ID);
            rvw.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("EDOFTDataSet2_Notice", objList));
            rvw.RefreshReport();
        }
    }
}