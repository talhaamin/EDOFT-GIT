using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;
using System.Configuration;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Reporting.WinForms;


namespace EdoftExpress
{
    public partial class frmManageStudentDetail : EdoftExpress.frmTemplateDetail
    {
        DALDataContext context = new DALDataContext();
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId;
        int BranchId;
        int ClassId;
        int SectionId;
        int AdmissionTypeId;
        int ParentStatusId;
        int PreviousSchoolId;
        int MedicalInformationId = 0;
        int Medical;
        int Education;
        bool AllowLoad = false;
        bool RelativeValidate = false;
        int iFeesAccountId;
        int ReligionId;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        DomainContext objContextD = new DomainContext(new ManageStudent());
        protected Form _Parent;
        public frmManageStudentDetail()
        {
            InitializeComponent();
        }

        private void frmManageStudentDetail_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageStudent());

            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            cmbAttendanceStatus.SelectedIndex = 0;
            btnMainBar.Text = "Student";
            DataTable dtFeesSchedule;
            cmbGrade.SelectedIndex = 0;
            _Parent = this.MdiParent;
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {

                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);

                try
                {
                    cmbFeesStatus.SelectedIndex = 0;
                    StudentProfile objStudent;
                    objContext.AddField(EntityMapper.StudentProfile.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objStudent= objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ID)[0].ConvertStudentProfile();
                    //   objContextD = objContext;
                    txtArrData.Text = objStudent.Balance.ToString(); 
                    txtFName.Text = objStudent.FirstName;
                    txtLName.Text = objStudent.LastName;
                    txtMName.Text = objStudent.MiddleName;
                    txtNationality.Text = objStudent.Nationality;
                    txtPOB.Text = objStudent.PlaceOfBirth;
                    txtEthnic.Text = objStudent.EthnicOrigin;
                    txtDomicile.Text = objStudent.Domicile;
                    txtCaste.Text = objStudent.Caste;
                    txtCNIC.Text = objStudent.CNIC;
                    txtPassportNo.Text = objStudent.PassportNo;
                    txtPAddress.Text = objStudent.PermanentAddress;
                    txtTAddress.Text = objStudent.TemporaryAddress;
                    txtPhNo.Text = objStudent.PhoneNo;
                    txtCellNo.Text = objStudent.CellNo;
                    txtEmail.Text = objStudent.Email;
                    txtGRNo.Text = objStudent.GeneralRegistrationNo.ConvertString();
                    txtRollNo.Text = objStudent.RollNo.ConvertString();
                 
                    txtMTongue.Text = objStudent.MotherTongue;
                    //  cmbReligion.SelectedItem = objStudent.Religion;
                    ReligionId = (objStudent.ReligionId==null)? 0 : objStudent.ReligionId.ConvertInteger();
                    cmbGender.SelectedItem = objStudent.Gender;
                    if (objStudent.DateOfBirth != null)
                    {
                        dtpkDOB.Value = objStudent.DateOfBirth.ConvertDateTime();
                    }
                    else
                    {
                        dtpkDOB.Value = DateTime.Now;
                    }

                    if (objStudent.AdmissionDate != null)
                    {
                        dtpkAdmissionDate.Value = objStudent.AdmissionDate.ConvertDateTime();
                    }
                    else
                    {
                        dtpkAdmissionDate.Value = DateTime.Now;
                    }
                    if (objStudent.RegistrationDate != null)
                    {
                        dtpkRegistrationDate.Value = objStudent.RegistrationDate.ConvertDateTime();
                    }
                    else
                    {
                        dtpkRegistrationDate.Value = DateTime.Now;
                    }
                    
                    txtEntranceTestResult.Text = objStudent.EntranceTestResult;
                    txtEntranceTestScore.Text = objStudent.EntranceTestScore.ToString();
                    txtRemarks.Text = objStudent.Remarks;
                    txtEnrollmentNo.Text = objStudent.TestRegistrationNo;
                    txtClassAppliedFor.Text = objStudent.ClassAppliedFor;
                    txtTotalBalance.Text = objStudent.Balance.ToString();


                    SectionId = (objStudent.SectionId == null) ? 0 : objStudent.SectionId.ConvertInteger();



                    AdmissionTypeId = (objStudent.AdmissionTypeId == null) ? 0 : objStudent.AdmissionTypeId.ConvertInteger();
                    ParentStatusId = (objStudent.ParentStatusId == null) ? 0 : objStudent.ParentStatusId.ConvertInteger();



                    if (objStudent.Active == true)
                    {
                        chkTC.Checked = true;
                    }
                    else
                    {
                        chkTC.Checked = false;
                    }

                    if (objStudent.CanSpeakEnglish == true)
                    {
                        chkCanSpeakEnglish.Checked = true;
                    }
                    else
                    {
                        chkCanSpeakEnglish.Checked = false;
                    }
                    if (objStudent.CanReadEnglish == true)
                    {
                        chkCanReadEnglish.Checked = true;
                    }
                    else
                    {
                        chkCanReadEnglish.Checked = false;
                    }
                    if (objStudent.CanWriteEnglish == true)
                    {
                        chkCanWriteEnglish.Checked = true;
                    }
                    else
                    {
                        chkCanWriteEnglish.Checked = false;
                    }
                    txtFatherCell.Text = objStudent.FatherCellNo;
                    txtFatherCNIC.Text = objStudent.FatherCNIC;
                    txtFatherDesignation.Text = objStudent.FatherDesignation;
                    txtFatherEmail.Text = objStudent.FatherEmail;
                    txtFatherMonthlyIncome.Text = objStudent.FatherMonthlyIncome;
                    txtFatherName.Text = objStudent.FatherName;
                    txtFatherOccupation.Text = objStudent.FatherOccupation;
                    txtFatherOfficeAddress.Text = objStudent.FatherOfficeAddress;
                    txtFatherOfficeFax.Text = objStudent.FatherOfficeFaxNo;
                    txtFatherOfficePh.Text = objStudent.FatherOfficePhoneNo;
                    txtFatherResAddress.Text = objStudent.FatherResidentialAddress;
                    txtFatherResPh.Text = objStudent.FatherResidentPhoneNo;
                    txtMotherCell.Text = objStudent.MotherCellNo;
                    txtMotherCNIC.Text = objStudent.MotherCNIC;
                    txtMotherDesignation.Text = objStudent.MotherDesignation;
                    txtMotherEmail.Text = objStudent.MotherEmail;
                    txtMotherMonthlyIncome.Text = objStudent.MotherMonthlyIncome;
                    txtMotherName.Text = objStudent.MotherName;
                    txtMotherOccupation.Text = objStudent.MotherOccupation;
                    txtMotherOfficeAddress.Text = objStudent.MotherOfficeAddress;
                    txtMotherOfficeFax.Text = objStudent.MotherOfficeFaxNo;
                    txtMotherOfficePh.Text = objStudent.MotherOfficePhoneNo;
                    txtMotherResAddressResAddress.Text = objStudent.MotherResidentialAddress;
                    txtMotherResPh.Text = objStudent.MotherResidentPhoneNo;


                    txtGurdianCellNo.Text = objStudent.GuardianCellNO;
                    txtGuardianCNIC.Text = objStudent.GuardianCNIC;
                    txtGuardianEmail.Text = objStudent.GuardianEmail;
                    txtGuardianName.Text = objStudent.GuardianName;
                    txtGurdianOfficeAddress.Text = objStudent.GuardianOfficeAddress;
                    txtGurdianDesignation.Text = objStudent.GuardianDesignation;
                    txtGurdianIncome.Text = objStudent.GuardianrMonthlyIncome;
                    txtGurdianOccupation.Text = objStudent.GuardianOccupation;
                    txtGurdianOfficeFax.Text = objStudent.GuardianOfficeFaxNo;
                    txtGurdianOfficePhone.Text = objStudent.GuardianOfficePhoneNo;
                    txtGurdianRAddress.Text = objStudent.GuardianResidentialAddress;
                    txtGurdianRPhone.Text = objStudent.GuardianResidentPhoneNo;
                    txtGurdianRelation.Text = objStudent.GuardianRelationship;


                    //  txtRelativeCellNo.Text=objStudent
                    cmbBloodGroup.SelectedIndex = 0;
                    objContext.AddField(EntityMapper.MedicalInformation.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    MedicalInformation objMedical=null;
                    IList objList = objContext.Load(EntityMapper.Entities.MEDICALINFORMATION, DomainMapper.GET_MEDICALINFORMATION_BY_STUDENTID);
                    if (objList.Count > 0)
                    {
                        objMedical = objList[0].ConvertMedicalInformation();
                    }
                    if (objMedical !=null)
                    {
                        // objContext.Load(EntityMapper.Entities.MEDICALINFORMATION, DomainMapper.GET_MEDICALINFORMATION_BY_STUDENTID);
                        try
                        {
                            txtHeight.Text = objMedical.Height.ToString();
                            txtWeight.Text = objMedical.Weight.ToString();
                            txtDoctorName.Text = objMedical.DoctorName;
                            txtDoctorPh.Text = objMedical.DoctorPhoneNo;
                            txtDoctorCell.Text = objMedical.DoctorCellNo;
                            txtQ1.Text = objMedical.DiabeticProblemDetail;
                            txtQ2.Text = objMedical.AllergiesProblemDetail;
                            txtQ3.Text = objMedical.EpilespyProblemDetail;
                            txtQ4.Text = objMedical.EyesightProblemDetail;
                            txtQ5.Text = objMedical.ParticipationInSportProblemDetail;
                            txtQ6.Text = objMedical.HearingProblemDetail;
                            txtQ7.Text = objMedical.SeriousIllnessDeatail;
                            txtQ8.Text = objMedical.TakeRegularMedicationDetail;
                            txtQ9.Text = objMedical.OtherDetails;
                            cmbBloodGroup.SelectedItem = objMedical.BloodGroup;
                            chkQ1.Checked = objMedical.DiabeticProblem.ConvertBoolean();
                            chkQ2.Checked = objMedical.AllergiesProblem.ConvertBoolean();
                            chkQ3.Checked = objMedical.EpilespyProblem.ConvertBoolean();
                            chkQ4.Checked = objMedical.EyesightProblem.ConvertBoolean();
                            chkQ5.Checked = objMedical.ParticipationInSportProblem.ConvertBoolean();
                            chkQ6.Checked = objMedical.HearingProblem.ConvertBoolean();
                            chkQ7.Checked = objMedical.SeriousIllness.ConvertBoolean();
                            chkQ8.Checked = objMedical.TakeRegularMedication.ConvertBoolean();
                            MedicalInformationId = objMedical.MedicalInformationId.ConvertInteger();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }

                    }

                    objContext.AddField(EntityMapper.PreviousSchoolDetail.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);

                    grdStdEduHistory.DataSource = objContext.Load(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL, DomainMapper.GET_PREVIOUSSCHOOLDETAIL_BY_ID);
                    for (int i = 0; i < grdStdEduHistory.Columns.Count; i++)
                    {
                        if (i != 0 && i != 4 && i != 5 && i != 6 && i != 7 && i != 8 && i != 9 && i != 10)
                        { grdStdEduHistory.Columns[i].Visible = false; }
                        else
                        {
                            grdStdEduHistory.Columns[i].Width = 835 / 9;
                        }
                    }

                    objContext.AddField(EntityMapper.Activity.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    grdStdExtraActivities.DataSource = objContext.Load(EntityMapper.Entities.ACTIVITY, DomainMapper.GET_ACTIVITY_BY_ID);
                    for (int i = 0; i < grdStdExtraActivities.Columns.Count; i++)
                    {
                        if (i != 0 && i != 3 && i != 4 && i != 5)
                        { grdStdExtraActivities.Columns[i].Visible = false; }
                        else
                        {
                            grdStdExtraActivities.Columns[i].Width = 920 / 4;
                        }
                        grdStdExtraActivities.Columns[0].Width = 50;
                    }





                    objContext.AddField(EntityMapper.Achievement.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    grdStdAchievement.DataSource = objContext.Load(EntityMapper.Entities.ACHIEVEMENT, DomainMapper.GET_ACHIEVEMENT_BY_ID);
                    if (grdStdAchievement.RowCount > 0)
                    {
                        for (int i = 0; i < grdStdAchievement.Columns.Count; i++)
                        {
                            if (i != 0 && i != 3)
                            { grdStdAchievement.Columns[i].Visible = false; }

                            grdStdAchievement.Columns[0].Width = 50;
                            grdStdAchievement.Columns[3].Width = 685;
                        }

                    }

                    objContext.AddField(EntityMapper.Relative.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    grdStdRelatives.DataSource = objContext.Load(EntityMapper.Entities.RELATIVE, DomainMapper.GET_RELATIVE_BY_ID);
                    if (grdStdRelatives.RowCount > 0)
                    {
                        for (int i = 0; i < grdStdRelatives.Columns.Count; i++)
                        {
                            if (i != 0 && i != 3 && i != 4 && i != 5 && i != 6 && i != 7)
                            { grdStdRelatives.Columns[i].Visible = false; }
                            else
                            {
                                grdStdRelatives.Columns[i].Width = 825 / 6;
                            }
                            grdStdRelatives.Columns[0].Width = 50;
                        }
                    }


                    //var result = context.FeesVoucherSerials.Where(s => s.StudentId == Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId)).ToList();
                    //for (int iRow = 0; iRow < result.Count; iRow++)
                    //{
                    //    grdFees.Rows.Add();
                    //    grdFees[0, iRow].Value = result[iRow].Serial;
                    //    grdFees[1, iRow].Value = result[iRow].IssueDate;

                    //    var total = context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                    //    if (total.Count > 0)
                    //    {
                    //        grdFees[2, iRow].Value = total[0].TotalAmount;
                    //        grdFees[3, iRow].Value = total[0].Paid;
                    //    }
                    //}


                    //grdFees.DataSource = context.FeesVouchers.Where(s => s.StudentId == Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId)).Select(s => new { s.IssueDate,s.Serial,s.TotalAmount,s.Paid}).GroupBy(r=>r.Serial).ToList();
                    //if (grdFees.RowCount > 0)
                    //{
                    //    for (int i = 0; i < grdFees.Columns.Count; i++)
                    //    {

                    //        grdFees.Columns[i].Width = 770 / 5;

                    //    }
                    //}




                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    Hashtable objHash = new Hashtable();
                    objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID1);

                    for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
                    {
                        objHash = objContext.BusinessObject.DataList[i].ConvertHashTable();
                        grdFeesAccount.Rows.Add(Convert.ToString(objHash["Fees Type"]), Convert.ToString(objHash["Amount"]), Convert.ToString(objHash["Discount"]), Convert.ToString(objHash["FeesAccountId"]), Convert.ToString(objHash["FeesTypeId"]));

                    }
                 
                    objContext.AddField(EntityMapper.StudentProfile.PARAM_STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
         

                    Hashtable objHashT = new Hashtable();
                  
                    objContext.AddField(EntityMapper.Section.SECTIONID, Convert.ToInt32(SectionId));
                    objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_SEC_ID);
                    objHashT = objContext.BusinessObject.DataList[0].ConvertHashTable();
                    SchoolId = Convert.ToInt32(objHashT["SchoolId"]);
                    BranchId = Convert.ToInt32(objHashT["BranchId"]);
                    ClassId = Convert.ToInt32(objHashT["ClassId"]);


                    //BindAttendanceGrid();
                  

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally
                {
                    objContext = null;
                }

            }
            else
            {

                cmbGender.SelectedIndex = 0;
                cmbReligion.SelectedIndex = 0;
                cmbBloodGroup.SelectedIndex = 0;
                btnSaveNew.Enabled = false;  //In "New" case
                btnDelete.Enabled = false;   //In New case 


            }
            Saved = 1;
            tbcStudent.SelectedIndex = EdoftExpress.Utility.GUIUtility.tab;
            BindCombo();
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
              
                    

                    DALDataContext Context = new DALDataContext();

                    ReportDataSource rptSource = new ReportDataSource();
                    ReportParameter[] rptParam = new ReportParameter[4];
                    rptParam[0] = new ReportParameter("School", Convert.ToString(cmbInstitute.Text));
                    rptParam[1] = new ReportParameter("Branch", Convert.ToString(cmbBranch.Text));
                    rptParam[2] = new ReportParameter("Address", "");
                    rptParam[3] = new ReportParameter("Date", DateTime.Today.Date.ToShortDateString());
                    rpt.LocalReport.DataSources.Clear();
                    rptSource.Name = "DataSetVoucher_Voucher";

                    rptSource.Value = Context.Vouchers.Where(t => t.StudentId == Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId)).Select(s => s).ToList();



                    rpt.LocalReport.DataSources.Add(rptSource);
                    rpt.LocalReport.SetParameters(rptParam);
                    rpt.RefreshReport();

            }

            AllowLoad = true;


            this.rpt.RefreshReport();
        }




        void BindAttendanceGrid()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                grdDailyAttendance.Rows.Clear();
                objContext.AddField(EntityMapper.StudentDailyAttendance.STUDENTID, Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId));
                objContext.AddField(EntityMapper.StudentDailyAttendance.ATTENDANCEDATE, dtpkFromDateAttendance.Value.Date);//todate
                objContext.AddField(EntityMapper.StudentDailyAttendance.CREATEDON, dtpkAttendanceToDate.Value.Date);//fromdate
                objContext.AddField(EntityMapper.StudentDailyAttendance.STATUS, cmbAttendanceStatus.Text);
                objContext.Load(EntityMapper.Entities.STUDENTDAILYATTENDANCE, DomainMapper.GET_STUDENTDAILYATTENDANCE_BY_STUDENTID);
                for (int iRow = 0; iRow < objContext.BusinessObject.DataList.Count; iRow++)
                {
                    if (objContext.BusinessObject.DataList[iRow].ConvertStudentDailyAttendance().Status == "Checked")
                    {
                        grdDailyAttendance.Rows.Add(Convert.ToDateTime(objContext.BusinessObject.DataList[iRow].ConvertStudentDailyAttendance().AttendanceDate).ToShortDateString(), "Present", objContext.BusinessObject.DataList[iRow].ConvertStudentDailyAttendance().Remarks);
                    }
                    else if (objContext.BusinessObject.DataList[iRow].ConvertStudentDailyAttendance().Status == "Absent")
                    {
                        grdDailyAttendance.Rows.Add(Convert.ToDateTime(objContext.BusinessObject.DataList[iRow].ConvertStudentDailyAttendance().AttendanceDate).ToShortDateString(), "Absent", objContext.BusinessObject.DataList[iRow].ConvertStudentDailyAttendance().Remarks);
                    }
                  
                }
                   // grdDailyAttendance.DataSource = objContext.Load(EntityMapper.Entities.STUDENTDAILYATTENDANCE, DomainMapper.GET_STUDENTDAILYATTENDANCE_BY_STUDENTID);



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }



          




        
        }



        private void btnAddGender_Click(object sender, EventArgs e)
        {
            frmPopUp objForm = new frmPopUp();
            objForm.lblHeading.Text = "Add Gender";
            objForm.ShowDialog();

        }

        private void btnAddInstitute_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbInstitute.SelectedValue);
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                SchoolId = Convert.ToInt32(cmbInstitute.SelectedValue);

                frmManageInstituteDetail objForm = new frmManageInstituteDetail();
                objForm.btnDelete.Visible = false;
                objForm.btnSaveandNew.Visible = false;
                objForm.ShowDialog();


                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                if (SchoolId != EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue)
                {
                    cmbBranch.DataSource = null;
                    cmbClass.DataSource = null;
                    cmbSection.DataSource = null;
                    cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                    cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                    cmbSection.DisplayMember = EntityMapper.Section.SECTIONNAME;
                    cmbSection.ValueMember = EntityMapper.Section.SECTIONID;


                }
                Saved = 0;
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

        private void btnAddBranch_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                if (cmbInstitute.SelectedValue != null)
                {
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    BranchId = Convert.ToInt32(cmbBranch.SelectedValue);
                    frmManageBranchDetail objForm = new frmManageBranchDetail();
                    objForm.cmbInstitute.Enabled = false;
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.btnDelete.Visible = false;
                    objForm.btnSaveandNew.Visible = false;
                    objForm.ShowDialog();
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

                    if (BranchId != EdoftExpress.Utility.GUIUtility.intBranchSelectedValue)
                    {
                        cmbClass.DataSource = null;
                        cmbSection.DataSource = null;
                        cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                        cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                        cmbSection.DisplayMember = EntityMapper.Section.SECTIONNAME;
                        cmbSection.ValueMember = EntityMapper.Section.SECTIONID;
                    }
                    Saved = 0;

                }
                else
                {
                    MessageBox.Show("Add Institute first.");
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

        private void btnAddClass_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBranch.SelectedValue != null)
                {

                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbClass.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intClassSelectedValue = Convert.ToInt32(cmbClass.SelectedValue);
                    ClassId =Convert.ToInt32(cmbClass.SelectedValue);
                    frmManageClassDetail objForm = new frmManageClassDetail();
                    objForm.cmbBranch.Enabled = false;
                    objForm.cmbInstitute.Enabled = false;
                    objForm.btnAddBranch.Enabled = false;
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.btnDelete.Visible = false;
                    objForm.btnSaveandNew.Visible = false;
                    objForm.ShowDialog();
                    cmbBranch_SelectionChangeCommitted(sender, e);
                    cmbClass.SelectedValue = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;
                    if (ClassId != EdoftExpress.Utility.GUIUtility.intClassSelectedValue)
                    {
                        cmbSection.DataSource = null;
                        cmbSection.DisplayMember = EntityMapper.Section.SECTIONNAME;
                        cmbSection.ValueMember = EntityMapper.Section.SECTIONID;
                    
                    }

                    Saved = 0;

                }
                else
                {
                    MessageBox.Show("Add Branch first.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void btnAddSection_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                if (cmbClass.SelectedValue != null)
                {
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intClassSelectedValue = Convert.ToInt32(cmbClass.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intSectionSelectedValue = Convert.ToInt32(cmbSection.SelectedValue);
                    frmManageSectionDetail objForm = new frmManageSectionDetail();
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.btnBranch.Enabled = false;
                    objForm.btnClass.Enabled = false;
                    objForm.cmbInstitute.Enabled = false;
                    objForm.cmbBranch.Enabled = false;
                    objForm.cmbClass.Enabled = false;
                    objForm.btnDelete.Visible = false;
                    objForm.btnSaveandNew.Visible = false;
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbSection.SelectedValue); 
                
                
                   
                    objForm.ShowDialog();
                    objContext.AddField(EntityMapper.Section.CLASSESID, Convert.ToInt32(cmbClass.SelectedValue));
                    cmbSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
                    cmbSection.SelectedValue = EdoftExpress.Utility.GUIUtility.intSectionSelectedValue;

                    
                    Saved = 0;
                }
                else
                {

                    MessageBox.Show("Add Class first.");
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

        private void btnAddAdmissionType_Click(object sender, EventArgs e)
        {

            frmManageAdmissionTypeDetail objForm = new frmManageAdmissionTypeDetail();
            objForm.btnDelete.Visible = false;
          
                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbAdmissionType.SelectedValue);
            
            objForm.ShowDialog();
            if (EdoftExpress.Utility.GUIUtility.intAdmissionTypeSelectedValue != 0)
            {
                BindCombo();
                cmbAdmissionType.SelectedValue = EdoftExpress.Utility.GUIUtility.intAdmissionTypeSelectedValue;
                cmbAdmissionType.BackColor = Color.White;
            }

        }

        private void btnAddReligion_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                FrmManageReligion objForm = new FrmManageReligion();
                GlobalVariabel.iReligionId = Convert.ToInt32(cmbReligion.SelectedValue);
                objForm.ShowDialog();
                cmbReligion.DataSource = objContext.Load(EntityMapper.Entities.RELIGION,DomainMapper.GET_RELIGIONS);
               
                cmbReligion.SelectedValue = Convert.ToInt32(GlobalVariabel.iReligionId);
                GlobalVariabel.iReligionId = 0;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
               
            }
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {


        }




        private void btnSave_Click_1(object sender, EventArgs e)
        {
            int ShowMessage = 0;
            DomainContext objContext = new DomainContext(new ManageStudent());
            DomainContext objContext1 = new DomainContext(new ManageStudent());
            foreach (Control ctrlTab in tbpGeneral.Controls)
            {

                TextBox txtGen = ctrlTab as TextBox;
                
              
                if (txtGen != null && txtGen.GetType().Name == "TextBox")
                {
                    if (ctrlTab.Tag != null && ctrlTab.Tag.ToString() == "GeneralReqField")
                    {
                        if (txtGen.TextLength <= 0)
                        {
                            ShowMessage = 1;

                            //errProvider.SetError(txtGen,
                            //"It is requried field. Please insert the appropriate data. ");
                            txtGen.BackColor = System.Drawing.Color.Yellow;
                           // txtGen.Focus();
                            //  MessageBox.Show("Please insert the requried data");
                            //return;

                        }
                        else if (txtGen.Text != "")
                        {
                            //errProvider.SetError(txtGen, "");
                            txtGen.BackColor = System.Drawing.Color.White;

                        }
                    }
                }
            }

            if (ShowMessage == 1)
            {
                ShowMessage = 0;
                MessageBox.Show("Please insert appropriate data in all required fields.");
                return;
            }

            foreach (Control CtrlTab in tbpGeneral.Controls)
            {

                ComboBox cmbCtrl = CtrlTab as ComboBox;
                if (cmbCtrl != null && cmbCtrl.GetType().Name == "ComboBox")
                {
                    if (CtrlTab.Tag != null && (CtrlTab.Tag.ToString() == "Institute" || CtrlTab.Tag.ToString() == "Branch" || CtrlTab.Tag.ToString() == "Class" || CtrlTab.Tag.ToString() == "Section" || CtrlTab.Tag.ToString() == "Admission Type"))
                    {
                        if (cmbCtrl.SelectedValue == null || cmbCtrl.SelectedValue.ToString() == "")
                        {

                            cmbCtrl.BackColor = Color.AliceBlue;
                            MessageBox.Show("Please select the " + CtrlTab.Tag);
                           // cmbCtrl.Focus();
                            return;
                        }

                    }
                }
            }
            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                    
                    
                    objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtFName.Text);
                    


                    objContext.AddField(EntityMapper.StudentProfile.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.CLASSESID, cmbClass.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.SECTIONID, cmbSection.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.ADMISSIONTYPEID, cmbAdmissionType.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.PARENTSTATUSID, 1); //
                    objContext.AddField(EntityMapper.StudentProfile.RELIGIONID, cmbReligion.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.MIDDLENAME, txtMName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.LASTNAME, txtLName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.NATIONALITY, txtNationality.Text);
                    objContext.AddField(EntityMapper.StudentProfile.CASTE, txtCaste.Text);
                    objContext.AddField(EntityMapper.StudentProfile.CELLNO, txtCellNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.CNIC, txtCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.DOMICILE, txtDomicile.Text);
                    objContext.AddField(EntityMapper.StudentProfile.EMAIL, txtEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ENTRANCETESTRESULT, txtEntranceTestResult.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ENTRANCETESTSCORE, txtEntranceTestScore.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ETHNICORIGIN, txtEthnic.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERCELLNO, txtFatherCell.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERCNIC, txtFatherCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERDESIGNATION, txtFatherDesignation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEREMAIL, txtFatherEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERMONTHLYINCOME, txtFatherMonthlyIncome.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERNAME, txtFatherName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROCCUPATION, txtFatherOccupation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROFFICEADDRESS, txtFatherOfficeAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROFFICEFAXNO, txtFatherOfficeFax.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROFFICEPHONENO, txtFatherOfficePh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERRESIDENTIALADDRESS, txtFatherResAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERRESIDENTPHONENO, txtFatherResPh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GENDER, cmbGender.SelectedItem);
                    objContext.AddField(EntityMapper.StudentProfile.GENERALREGISTRATIONNO, txtGRNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANCELLNO, txtGurdianCellNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANCNIC, txtGuardianCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANDESIGNATION, txtGurdianDesignation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANEMAIL, txtGuardianEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANNAME, txtGuardianName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOCCUPATION, txtGurdianOccupation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOFFICEADDRESS, txtGurdianOfficeAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOFFICEFAXNO, txtGurdianOfficeFax.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOFFICEPHONENO, txtGurdianOfficePhone.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRELATIONSHIP, txtGurdianRelation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRESIDENTIALADDRESS, txtGurdianRAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRESIDENTPHONENO, txtGurdianRPhone.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRMONTHLYINCOME, txtGurdianIncome.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERCELLNO, txtMotherCell.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERCNIC, txtMotherCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERDESIGNATION, txtMotherDesignation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEREMAIL, txtMotherEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERMONTHLYINCOME, txtMotherMonthlyIncome.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERNAME, txtMotherName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROCCUPATION, txtMotherOccupation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROFFICEADDRESS, txtMotherOfficeAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROFFICEFAXNO, txtMotherOfficeFax.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROFFICEPHONENO, txtMotherOfficePh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERRESIDENTIALADDRESS, txtMotherResAddressResAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERRESIDENTPHONENO, txtMotherResPh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERTONGUE, txtMTongue.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PASSPORTNO, txtPassportNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PERMANENTADDRESS, txtPAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PHONENO, txtPhNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PLACEOFBIRTH, txtPOB.Text);
                    objContext.AddField(EntityMapper.StudentProfile.REMARKS, txtRemarks.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ROLLNO, txtRollNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.TEMPORARYADDRESS, txtTAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.DATEOFBIRTH, dtpkDOB.Value); //
                    objContext.AddField(EntityMapper.StudentProfile.ADMISSIONDATE, dtpkAdmissionDate.Value);
                    objContext.AddField(EntityMapper.StudentProfile.REGISTRATIONDATE, dtpkRegistrationDate.Value);
                    objContext.AddField(EntityMapper.StudentProfile.CANREADENGLISH, chkCanReadEnglish.Checked);
                    objContext.AddField(EntityMapper.StudentProfile.CANSPEAKENGLISH, chkCanSpeakEnglish.Checked);
                    objContext.AddField(EntityMapper.StudentProfile.CANWRITEENGLISH, chkCanWriteEnglish.Checked);
                    objContext.AddField(EntityMapper.StudentProfile.TESTREGISTRATIONNO, txtEnrollmentNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.CLASSAPPLIEDFOR, txtClassAppliedFor.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.StudentProfile.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.StudentProfile.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.StudentProfile.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.StudentProfile.ACTIVE, chkTC.Checked);
                    objContext.AddRecord(EntityMapper.Entities.STUDENTPROFILE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageStudent().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record has been created successfully....", "Edoft");
                    objContext.AddField(EntityMapper.FeesType.CLASSId, Convert.ToInt32(cmbClass.SelectedValue));
                    objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);
                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                    {
                        objContext1.AddField(EntityMapper.FeesAccount.FEESTYPEID, objContext.BusinessObject.DataList[iLoop].ConvertFeesType().FeesTypeId);
                        objContext1.AddField(EntityMapper.FeesAccount.DISCOUNT, 0);
                        objContext1.AddField(EntityMapper.FeesAccount.ACTIVE, true);
                        objContext1.AddField(EntityMapper.FeesAccount.CREATEDBY, "Anonymous");
                        objContext1.AddField(EntityMapper.FeesAccount.CREATEDON, DateTime.Today);
                        objContext1.AddField(EntityMapper.FeesAccount.MODIFIEDBY, "Anonymous");
                        objContext1.AddField(EntityMapper.FeesAccount.MODIFIEDON, DateTime.Today);
                        objContext1.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContext1.AddRecord(EntityMapper.Entities.FEESACCOUNT);
                        objContext1.Submit();
                        objContext1.Insert(UseTransaction.NO);
                    }

                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(txtId.Text));
                    Hashtable objHash = new Hashtable();
                    objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID1);
                    grdFeesAccount.Rows.Clear();
                    for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
                    {
                        objHash = objContext.BusinessObject.DataList[i].ConvertHashTable();
                        grdFeesAccount.Rows.Add(Convert.ToString(objHash["Fees Type"]), Convert.ToString(objHash["Amount"]), Convert.ToString(objHash["Discount"]), Convert.ToString(objHash["FeesAccountId"]), Convert.ToString(objHash["FeesTypeId"]));

                    }

                }
                else //update
                {
                    objContext.AddField(EntityMapper.StudentProfile.BALANCE , txtArrData.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtFName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.STUDENTID, txtId.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ADMISSIONTYPEID, cmbAdmissionType.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.CLASSESID, cmbClass.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.SECTIONID, cmbSection.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.MIDDLENAME, txtMName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.LASTNAME, txtLName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.NATIONALITY, txtNationality.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ADMISSIONDATE, dtpkAdmissionDate.Value);
                    objContext.AddField(EntityMapper.StudentProfile.CASTE, txtCaste.Text);
                    objContext.AddField(EntityMapper.StudentProfile.CELLNO, txtCellNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.CNIC, txtCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.DOMICILE, txtDomicile.Text);
                    objContext.AddField(EntityMapper.StudentProfile.EMAIL, txtEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ENTRANCETESTRESULT, txtEntranceTestResult.Text);
                    if (txtEntranceTestScore.Text == "" || txtEntranceTestScore.Text.Length <= 0)
                    {
                        txtEntranceTestScore.Text = "0.0";
                    }
                    objContext.AddField(EntityMapper.StudentProfile.ENTRANCETESTSCORE, txtEntranceTestScore.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ETHNICORIGIN, txtEthnic.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERCELLNO, txtFatherCell.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERCNIC, txtFatherCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERDESIGNATION, txtFatherDesignation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEREMAIL, txtFatherEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERMONTHLYINCOME, txtFatherMonthlyIncome.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERNAME, txtFatherName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROCCUPATION, txtFatherOccupation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROFFICEADDRESS, txtFatherOfficeAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROFFICEFAXNO, txtFatherOfficeFax.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHEROFFICEPHONENO, txtFatherOfficePh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERRESIDENTIALADDRESS, txtFatherResAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.FATHERRESIDENTPHONENO, txtFatherResPh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GENDER, cmbGender.SelectedItem);
                    objContext.AddField(EntityMapper.StudentProfile.GENERALREGISTRATIONNO, txtGRNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANCELLNO, txtGurdianCellNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANCNIC, txtGuardianCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANDESIGNATION, txtGurdianDesignation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANEMAIL, txtGuardianEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANNAME, txtGuardianName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOCCUPATION, txtGurdianOccupation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOFFICEADDRESS, txtGurdianOfficeAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOFFICEFAXNO, txtGurdianOfficeFax.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANOFFICEPHONENO, txtGurdianOfficePhone.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRELATIONSHIP, txtGurdianRelation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRESIDENTIALADDRESS, txtGurdianRAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRESIDENTPHONENO, txtGurdianRPhone.Text);
                    objContext.AddField(EntityMapper.StudentProfile.GUARDIANRMONTHLYINCOME, txtGurdianIncome.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERCELLNO, txtMotherCell.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERCNIC, txtMotherCNIC.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERDESIGNATION, txtMotherDesignation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEREMAIL, txtMotherEmail.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERMONTHLYINCOME, txtMotherMonthlyIncome.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERNAME, txtMotherName.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROCCUPATION, txtMotherOccupation.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROFFICEADDRESS, txtMotherOfficeAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROFFICEFAXNO, txtMotherOfficeFax.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHEROFFICEPHONENO, txtMotherOfficePh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERRESIDENTIALADDRESS, txtMotherResAddressResAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERRESIDENTPHONENO, txtMotherResPh.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MOTHERTONGUE, txtMTongue.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PASSPORTNO, txtPassportNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PERMANENTADDRESS, txtPAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PHONENO, txtPhNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.PLACEOFBIRTH, txtPOB.Text);
                    objContext.AddField(EntityMapper.StudentProfile.REMARKS, txtRemarks.Text);
                    objContext.AddField(EntityMapper.StudentProfile.ROLLNO, txtRollNo.Text);
                    objContext.AddField(EntityMapper.StudentProfile.TEMPORARYADDRESS, txtTAddress.Text);
                    objContext.AddField(EntityMapper.StudentProfile.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.StudentProfile.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.StudentProfile.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.StudentProfile.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.StudentProfile.ACTIVE, chkTC.Checked);
                    objContext.AddField(EntityMapper.StudentProfile.DATEOFBIRTH, dtpkDOB.Value); //
                    objContext.AddField(EntityMapper.StudentProfile.PARENTSTATUSID, 1);
                    objContext.AddField(EntityMapper.StudentProfile.REGISTRATIONDATE, dtpkRegistrationDate.Value);
                    objContext.AddField(EntityMapper.StudentProfile.CANREADENGLISH, chkCanReadEnglish.Checked);
                    objContext.AddField(EntityMapper.StudentProfile.CANSPEAKENGLISH, chkCanSpeakEnglish.Checked);
                    objContext.AddField(EntityMapper.StudentProfile.CANWRITEENGLISH, chkCanWriteEnglish.Checked);
                    objContext.AddField(EntityMapper.StudentProfile.RELIGIONID, cmbReligion.SelectedValue);
                    objContext.AddField(EntityMapper.StudentProfile.CLASSAPPLIEDFOR, txtClassAppliedFor.Text);
                    objContext.AddField(EntityMapper.StudentProfile.TESTREGISTRATIONNO, txtEnrollmentNo.Text);
                    objContext.AddRecord(EntityMapper.Entities.STUDENTPROFILE);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    txtId.Text = objContext.BusinessObject.ConvertManageStudent().ID.ToString();
                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(txtId.Text));
                    objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENT_ID);
                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                    { 
                        
                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertFeesAccount());
                        objContext.Submit();
                        objContext.Delete(UseTransaction.NO);
                    }

                    objContext.AddField(EntityMapper.FeesType.CLASSId, Convert.ToInt32(cmbClass.SelectedValue));
                    objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);
                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                    {
                        objContext1.AddField(EntityMapper.FeesAccount.FEESTYPEID, objContext.BusinessObject.DataList[iLoop].ConvertFeesType().FeesTypeId);
                        objContext1.AddField(EntityMapper.FeesAccount.DISCOUNT, 0);
                        objContext1.AddField(EntityMapper.FeesAccount.ACTIVE, true);
                        objContext1.AddField(EntityMapper.FeesAccount.CREATEDBY, "Anonymous");
                        objContext1.AddField(EntityMapper.FeesAccount.CREATEDON, DateTime.Today);
                        objContext1.AddField(EntityMapper.FeesAccount.MODIFIEDBY, "Anonymous");
                        objContext1.AddField(EntityMapper.FeesAccount.MODIFIEDON, DateTime.Today);
                        objContext1.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContext1.AddRecord(EntityMapper.Entities.FEESACCOUNT);
                        objContext1.Submit();
                        objContext1.Insert(UseTransaction.NO);
                    }

                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(txtId.Text));
                    Hashtable objHash = new Hashtable();
                    objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID1);
                    grdFeesAccount.Rows.Clear();
                    for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
                    {
                        objHash = objContext.BusinessObject.DataList[i].ConvertHashTable();
                        grdFeesAccount.Rows.Add(Convert.ToString(objHash["Fees Type"]), Convert.ToString(objHash["Amount"]), Convert.ToString(objHash["Discount"]), Convert.ToString(objHash["FeesAccountId"]), Convert.ToString(objHash["FeesTypeId"]));

                    }
                    MessageBox.Show("Record has been updated successfully....", "Edoft");
                    Saved = 1;
                    Medical = 0;
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox

                btnDelete.Enabled = true; //Enable the Delete button
                btnSaveNew.Enabled = true; //Enable the Save As New button 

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


        private void btnSaveandNew_Click(object sender, EventArgs e)
        {
            cmbGender.SelectedIndex = 0;
           // int GRNO = txtGRNo.Text.ConvertInteger() + 1;

            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
                txtId.Text = "-1";
                EdoftExpress.GlobalVariabel.SelectedRowId = 0;

                // BindCombo();
                foreach (Control CtrlMain in Controls)
                {
                    foreach (Control CtrlTab in CtrlMain.Controls)
                    {
                        foreach (Control Ctrl in CtrlTab.Controls)
                        {
                            TextBox txtTemp = Ctrl as TextBox;
                            if (txtTemp != null)
                            {
                                txtTemp.Text = "";
                            }
                            CheckBox chkTemp = Ctrl as CheckBox;
                            if (chkTemp != null)
                            {
                                chkTemp.Checked = false;
                            }
                            DataGridView grdTemp = Ctrl as DataGridView;
                            if (grdTemp != null)
                            {
                                grdTemp.DataSource = null;
                            }
                        }


                    }
                }
               // txtGRNo.Text = GRNO.ToString();

            }
            else
            {
                Saved = 1;

            }
            txtEntranceTestScore.Text = "0.00";
            txtNationality.Text="Pakistani";
            txtPOB.Text = "Karachi";
            txtMTongue.Text = "Urdu";
            txtMotherName.Text = "--";

        }

        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            txtId.Text = "-1";
            Saved = 0;
            btnSave_Click_1(sender, e);
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            SaveAndClose = 1;
            //if (Saved == 0)
            //{
                btnSave_Click_1(sender, e);
                //if (txtFName.TextLength > 0)
                //{
                    this.Close();
                //}
            //}

            //else if (Saved != 0)
            //{

                //if (MessageBox.Show("Do you want to close?", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                //{

              //      this.Close();
                //}

            //}
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            switch (tbcStudent.SelectedIndex)
            {
                case 0:
                    {
                        objContextD.AddField(EntityMapper.StudentProfile.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContextD.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ID);


                        if (MessageBox.Show("Do you want to delete Student's record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {

                            try
                            {
                                objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertStudentProfile());
                                objContextD.Submit();
                                objContextD.Delete(UseTransaction.NO);
                                MessageBox.Show("Deleted successfully");
                                SaveAndClose = 1;
                                this.Close();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                        break;
                    }
                case 1:
                    {
                        objContextD.AddField(EntityMapper.MedicalInformation.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContextD.Load(EntityMapper.Entities.MEDICALINFORMATION, DomainMapper.GET_MEDICALINFORMATION_BY_STUDENTID);


                        if (MessageBox.Show("Do you want to delete Student's Medical record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {

                            try
                            {
                                objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertMedicalInformation());
                                objContextD.Submit();
                                objContextD.Delete(UseTransaction.NO);
                                MessageBox.Show("Deleted successfully");
                                SaveAndClose = 1;
                                tbcStudent.SelectedIndex = 0;
                                //  this.Close();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                        break;
                    }
                case 2:
                    {
                        objContextD.AddField(EntityMapper.PreviousSchoolDetail.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContextD.Load(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL, DomainMapper.GET_PREVIOUSSCHOOLDETAIL_BY_ID);


                        if (MessageBox.Show("Do you want to delete all Student's Previous School records? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {

                            try
                            {


                                for (int iCount = 0; iCount <= objContextD.BusinessObject.DataList.Count; iCount++)
                                {
                                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertPreviousSchoolDetail());
                                    objContextD.Submit();
                                    objContextD.Delete(UseTransaction.NO);
                                    objContextD.AddField(EntityMapper.PreviousSchoolDetail.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                                    objContextD.Load(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL, DomainMapper.GET_PREVIOUSSCHOOLDETAIL_BY_ID);
                                    iCount = 0;
                                    SaveAndClose = 1;
                                }
                                MessageBox.Show("Deleted successfully");
                                txtInstituteName.Text = "";
                                txtMarksObtained.Text = "";
                                txtLastClass.Text = "";
                                txtLeavingReason.Text = "";
                                grdStdEduHistory.DataSource = objContextD.Load(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL, DomainMapper.GET_PREVIOUSSCHOOLDETAIL_BY_ID);





                                //  this.Close();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                        break;
                    }
                case 3:
                    {
                        objContextD.AddField(EntityMapper.Activity.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContextD.Load(EntityMapper.Entities.ACTIVITY, DomainMapper.GET_ACTIVITY_BY_ID);

                        if (grdStdExtraActivities.ColumnCount > 1)
                        {

                            if (MessageBox.Show("Do you want to delete Student's All Activity records? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                try
                                {

                                    for (int iCount = 0; iCount <= objContextD.BusinessObject.DataList.Count; iCount++)
                                    {
                                        objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertActivity());
                                        objContextD.Submit();
                                        objContextD.Delete(UseTransaction.NO);
                                        objContextD.AddField(EntityMapper.Activity.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                                        objContextD.Load(EntityMapper.Entities.ACTIVITY, DomainMapper.GET_ACTIVITY_BY_ID);
                                        iCount = 0;
                                        SaveAndClose = 1;
                                    }
                                    MessageBox.Show("Deleted successfully");
                                    txtActivity.Text = "";
                                    txtActivitiesDescription.Text = "";
                                    txtOrganization.Text = "";
                                    //   grdStdExtraActivities.DataSource = objContextD.Load(EntityMapper.Entities.ACTIVITY, DomainMapper.GET_ACTIVITY_BY_ID);
                                    grdStdExtraActivities.DataSource = null;

                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                        }
                        break;
                    }
                case 4:
                    {
                        objContextD.AddField(EntityMapper.Achievement.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContextD.Load(EntityMapper.Entities.ACHIEVEMENT, DomainMapper.GET_ACHIEVEMENT_BY_ID);

                        if (grdStdAchievement.ColumnCount > 1)
                        {
                            if (MessageBox.Show("Do you want to delete Student's Achievement record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {

                                    for (int iCount = 0; iCount <= objContextD.BusinessObject.DataList.Count; iCount++)
                                    {
                                        objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertAchievement());
                                        objContextD.Submit();
                                        objContextD.Delete(UseTransaction.NO);
                                        objContextD.AddField(EntityMapper.Achievement.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                                        objContextD.Load(EntityMapper.Entities.ACHIEVEMENT, DomainMapper.GET_ACHIEVEMENT_BY_ID);
                                        iCount = 0;
                                        SaveAndClose = 1;
                                    }
                                    MessageBox.Show("Deleted successfully");
                                    txtAchievement.Text = "";
                                    // grdStdAchievement.DataSource = objContextD.Load(EntityMapper.Entities.ACHIEVEMENT, DomainMapper.GET_ACHIEVEMENT_BY_ID);
                                    grdStdAchievement.DataSource = null;

                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                        }
                        break;
                    }
                case 5:
                    {
                        objContextD.AddField(EntityMapper.Relative.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContextD.Load(EntityMapper.Entities.RELATIVE, DomainMapper.GET_RELATIVE_BY_ID);

                        if (grdStdRelatives.RowCount > 1)
                        {
                            if (MessageBox.Show("Do you want to delete Student's Relative record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {

                                    for (int iCount = 0; iCount <= objContextD.BusinessObject.DataList.Count; iCount++)
                                    {
                                        objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertRelative());
                                        objContextD.Submit();
                                        objContextD.Delete(UseTransaction.NO);
                                        objContextD.AddField(EntityMapper.Relative.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                                        objContextD.Load(EntityMapper.Entities.RELATIVE, DomainMapper.GET_RELATIVE_BY_ID);
                                        iCount = 0;
                                        SaveAndClose = 1;
                                    }
                                    MessageBox.Show("Deleted successfully");
                                    txtRelativeCellNo.Text = "";
                                    txtRelativeCNIC.Text = "";
                                    txtRelativeFirstName.Text = "";
                                    txtRelativeLastName.Text = "";
                                    txtRelativePhoneNo.Text = "";
                                    txtRelativeRelation.Text = "";
                                    //  grdStdRelatives.DataSource = objContextD.Load(EntityMapper.Entities.RELATIVE, DomainMapper.GET_RELATIVE_BY_ID);
                                    grdStdRelatives.DataSource = null;

                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }
                            }
                        }
                        break;
                    }
                case 6:
                    {
                        //    objContextD.AddField(EntityMapper.StudentPeriodAttendance.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                        //    objContextD.Load(EntityMapper.Entities.STUDENTPERIODATTENDANCE, DomainMapper.get_stu);


                        //    if (MessageBox.Show("Do you want to delete Student's Relative record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        //    {

                        //        try
                        //        {
                        //            objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertRelative());
                        //            objContextD.Submit();
                        //            objContextD.Delete(UseTransaction.NO);
                        //            MessageBox.Show("Deleted successfully");
                        //            SaveAndClose = 1;
                        //            tbcStudent.SelectedIndex = 0;
                        //            //  this.Close();
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            MessageBox.Show(ex.Message);
                        //        }
                        //    }
                        break;
                    }
                case 7:
                    {
                        objContextD.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(txtId.Text));
                        objContextD.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID);


                        if (MessageBox.Show("Do you want to delete Student's Fees Discount record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {

                            try
                            {
                                objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertFeesAccount());
                                objContextD.Submit();
                                objContextD.Delete(UseTransaction.NO);
                                MessageBox.Show("Deleted successfully");
                                SaveAndClose = 1;
                                tbcStudent.SelectedIndex = 0;
                                //  this.Close();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                        }
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }





        public void BindCombo()
        {

            {
                DomainContext objContext = new DomainContext(new ManageInstitute());


                try
                {
                   
                    cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                    cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                    cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                    cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                    cmbSection.DisplayMember = EntityMapper.Section.SECTIONNAME;
                    cmbSection.ValueMember = EntityMapper.Section.SECTIONID;
                    cmbAdmissionType.DisplayMember = EntityMapper.AdmissionType.DESCRIPTION;
                    cmbAdmissionType.ValueMember = EntityMapper.AdmissionType.ADMISSIONTYPEID;
                    cmbReligion.DisplayMember = EntityMapper.Religion.DESCRIPTION;
                    cmbReligion.ValueMember = EntityMapper.Religion.RELIGIONID;

                    if (txtId.Text != "-1")
                    {
                        cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                        cmbInstitute.SelectedValue = SchoolId;
                        objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                        cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                        cmbBranch.SelectedValue = BranchId;
                        objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                        cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                        cmbClass.SelectedValue = ClassId;
                        objContext.AddField(EntityMapper.Section.CLASSESID, Convert.ToInt32(cmbClass.SelectedValue));
                        cmbSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
                        cmbSection.SelectedValue = SectionId;
                        cmbAdmissionType.DataSource = objContext.Load(EntityMapper.Entities.ADMISSIONTYPE, DomainMapper.GET_ADMISSIONTYPE_SORT);
                        objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
                        cmbReligion.DataSource = objContext.Load(EntityMapper.Entities.RELIGION, DomainMapper.GET_RELIGIONS);
                        cmbAdmissionType.SelectedValue = AdmissionTypeId;
                        cmbReligion.SelectedValue = ReligionId;
                    
                    
                    }
                    else
                    {
                        cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                        objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                        cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                        objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                        cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                        objContext.AddField(EntityMapper.Section.CLASSESID, Convert.ToInt32(cmbClass.SelectedValue));
                        cmbSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
                        cmbAdmissionType.DataSource = objContext.Load(EntityMapper.Entities.ADMISSIONTYPE, DomainMapper.GET_ADMISSIONTYPE_SORT);
                    //    cmbReligion.DataSource = objContext.Load(EntityMapper.Entities.RELIGION, DomainMapper.GET_RELIGIONS);
                        
                       //objContext.AddField(EntityMapper.FeesType.CLASSId,Convert.ToInt32(cmbClass.SelectedValue));
                         
                    }





                    //if (cmbBranch.SelectedValue != null)
                    //{
                    //    DALDataContext objDataContext = new DALDataContext();
                    //    var GRNo = (from oD in objDataContext.StudentProfiles
                    //                where oD.Section.Class.BranchId == cmbBranch.SelectedValue.ConvertInteger()
                    //                select oD.GeneralRegistrationNo).Max();
                    //    if (txtGRNo.Text.ConvertInteger() != GRNo.ConvertInteger())
                    //    {
                    //        txtGRNo.Text = (GRNo.ConvertInteger() + 1).ToString();
                    //    }
                    //}
                  
                    

                
                    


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
        }






       
        private void frmManageStudentDetail_FormClosing(object sender, FormClosingEventArgs e)
        {

            MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];
            if (SaveAndClose == 0)
            {
                DialogResult result = new DialogResult();
                if (Saved == 0) //If changes is occur but not save 
                {
                    result = MessageBox.Show("Do you want to save the changes?", "Edoft", MessageBoxButtons.YesNoCancel);
                    if (result == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.Cancel;

                    }
                    else if (result == DialogResult.Yes) //Save the changes
                    {
                        btnSave_Click_1(sender, e);
                        if (SaveCloseFlag == 1) //If Insert or update process done successfully
                        {

                            EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
                            objForm.spltPanelUpper.Panel1.Enabled = true;
                            EdoftExpress.Utility.GUIUtility.result = DialogResult.Yes;


                        }
                        else
                        {
                            e.Cancel = true;
                        }

                    }
                    else if (result == DialogResult.No)
                    {
                        objForm.Enabled = true;
                        EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.No;


                    }
                }
                else if (Saved == 1) //If record is allready save then bypass the save dialogbox and show close dialogbox
                {
                    result = MessageBox.Show("Do you want to close?", "Edoft", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.Yes;
                        Saved = 0;


                    }
                    else
                    {
                        e.Cancel = true;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.No;

                    }
                }


            }
        }

        private void cmbQ_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtText_TextChanged(object sender, EventArgs e)
        {
            if (AllowLoad)
            {
                Saved = 0;
            }
        }

        private void cmbQ8_TextChanged(object sender, EventArgs e)
        {
            if (AllowLoad)
            {
                Saved = 0;
                Medical = 1;
            }
        }

        private void txtInstituteName_TextChanged(object sender, EventArgs e)
        {
            if (AllowLoad)
            {
                Saved = 0;
                Education = 1;
            }
        }

        private void btnAddPreviousInstitute_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageStudent());
            if (txtInstituteName.TextLength > 0)
            {
                objContext.AddField(EntityMapper.PreviousSchoolDetail.STUDENTID, txtId.Text);
                if (txtMarksObtained.Text == "")
                { txtMarksObtained.Text = "0.00"; }
                objContext.AddField(EntityMapper.PreviousSchoolDetail.MARKSOBTAINED, txtMarksObtained.Text);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.GRADE, cmbGrade.SelectedItem);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.LASTCLASS, txtLastClass.Text);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.LEAVINGREASON, txtLeavingReason.Text);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.SCHOOLNAME, txtInstituteName.Text);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.TOYEAR, dtpkToYear.Value);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.FROMYEAR, dtpkFromYear.Value);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.MODIFIEDON, DateTime.Today);
                objContext.AddField(EntityMapper.PreviousSchoolDetail.CREATEDON, DateTime.Today);
                objContext.AddRecord(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL);
                objContext.Submit();
                objContext.Insert(UseTransaction.NO);
                txtInstituteName.BackColor = Color.White;
            }
            else
            {
                MessageBox.Show("Please insert the Institute name.");
            }

            objContext.AddField(EntityMapper.PreviousSchoolDetail.STUDENTID, txtId.Text);
            grdStdEduHistory.DataSource = objContext.Load(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL, DomainMapper.GET_PREVIOUSSCHOOLDETAIL_BY_ID);

            for (int i = 0; i < grdStdEduHistory.Columns.Count; i++)
            {
                if (i != 0 && i != 4 && i != 5 && i != 6 && i != 7 && i != 8 && i != 9 && i != 10)
                { grdStdEduHistory.Columns[i].Visible = false; }
                else
                {
                    grdStdEduHistory.Columns[i].Width = 835 / 9;
                }
            }

        }

        private void btnAddActivities_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageStudent());
            if (txtActivity.TextLength > 0)
            {

                objContext.AddField(EntityMapper.Activity.STUDENTID, txtId.Text);
                objContext.AddField(EntityMapper.Activity.ACTIVITIES, txtActivity.Text);
                objContext.AddField(EntityMapper.Activity.DESCRIPTION, txtActivitiesDescription.Text);
                objContext.AddField(EntityMapper.Activity.ORGANIZATION, txtOrganization.Text);
                objContext.AddRecord(EntityMapper.Entities.ACTIVITY);

                objContext.Submit();
                objContext.Insert(UseTransaction.NO);
                txtActivity.BackColor = Color.White;
            }
            else
            {
                MessageBox.Show("Please insert the Activity.");
            }
            objContext.AddField(EntityMapper.Activity.STUDENTID, txtId.Text);
            grdStdExtraActivities.DataSource = objContext.Load(EntityMapper.Entities.ACTIVITY, DomainMapper.GET_ACTIVITY_BY_ID);

            for (int i = 0; i < grdStdExtraActivities.Columns.Count; i++)
            {
                if (i != 0 && i != 3 && i != 4 && i != 5)
                { grdStdExtraActivities.Columns[i].Visible = false; }
                else
                {
                    grdStdExtraActivities.Columns[i].Width = 920 / 4;
                }
                grdStdExtraActivities.Columns[0].Width = 50;
            }
        }

        private void btnAddAchievments_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageStudent());
            if (txtAchievement.TextLength > 0)
            {
                objContext.AddField(EntityMapper.Achievement.STUDENTID, txtId.Text);
                objContext.AddField(EntityMapper.Achievement.DESCRIPTION, txtAchievement.Text);
                objContext.AddField(EntityMapper.Achievement.MODIFIEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Achievement.CREATEDON, DateTime.Today);
                objContext.AddRecord(EntityMapper.Entities.ACHIEVEMENT);
                objContext.Submit();
                objContext.Insert(UseTransaction.NO);
                txtAchievement.BackColor = Color.White;
            }
            else
            {
                MessageBox.Show("Please insert the Achievement.");
            }


            objContext.AddField(EntityMapper.Achievement.STUDENTID, txtId.Text);
            grdStdAchievement.DataSource = objContext.Load(EntityMapper.Entities.ACHIEVEMENT, DomainMapper.GET_ACHIEVEMENT_BY_ID);
            for (int i = 0; i < grdStdAchievement.Columns.Count; i++)
            {
                if (i != 0 && i != 3)
                { grdStdAchievement.Columns[i].Visible = false; }

                grdStdAchievement.Columns[0].Width = 50;
                grdStdAchievement.Columns[3].Width = 685;
            }

        }

        private void btnAddRelative_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageStudent());

            objContext.AddField(EntityMapper.Relative.STUDENTID, txtId.Text);
            objContext.AddField(EntityMapper.Relative.CELLNO, txtRelativeCellNo.Text);

            foreach (Control ctrlTab in tbpStudentRelatives.Controls)
            {
                TextBox txtRelative = ctrlTab as TextBox;
                if (txtRelative != null && txtRelative.Tag == "RelativeReqField" && (txtRelative.TextLength < 0 || txtRelative.Text == ""))
                {
                   // errProvider.SetError(txtRelative,
                    //"It is requried field. Please insert the appropriate data. ");
                    txtRelative.BackColor = System.Drawing.Color.Yellow;

                    MessageBox.Show("Please insert the requried data");
                    return;
                }
            }

            objContext.AddField(EntityMapper.Relative.CNIC, txtRelativeCNIC.Text);
            objContext.AddField(EntityMapper.Relative.FIRSTNAME, txtRelativeFirstName.Text);
            objContext.AddField(EntityMapper.Relative.LASTNAME, txtRelativeLastName.Text);

            objContext.AddField(EntityMapper.Relative.RELATION, txtRelativeRelation.Text);
            objContext.AddField(EntityMapper.Relative.MODIFIEDON, DateTime.Today);
            objContext.AddField(EntityMapper.Relative.CREATEDON, DateTime.Today);
            objContext.AddRecord(EntityMapper.Entities.RELATIVE);
            objContext.Submit();
            objContext.Insert(UseTransaction.NO);


            objContext.AddField(EntityMapper.Achievement.STUDENTID, txtId.Text);
            grdStdRelatives.DataSource = objContext.Load(EntityMapper.Entities.RELATIVE, DomainMapper.GET_RELATIVE_BY_ID);
            for (int i = 0; i < grdStdRelatives.Columns.Count; i++)
            {
                if (i != 0 && i != 3 && i != 4 && i != 5 && i != 6 && i != 7)
                { grdStdRelatives.Columns[i].Visible = false; }
                else
                {
                    grdStdRelatives.Columns[i].Width = 825 / 6;
                }
                grdStdRelatives.Columns[0].Width = 50;
            }



        }

        private void cmbQ1_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void chkQ1_CheckedChanged(object sender, EventArgs e)
        {

            CheckBox currentChk = (CheckBox)sender;
            foreach (Control ctrlTab in tbpStudentMedical.Controls)
            {
                TextBox txtQ = ctrlTab as TextBox;
                if (txtQ != null && txtQ.Tag == currentChk.Tag && currentChk.Checked)
                {
                    txtQ.Enabled = true;
                    txtQ.Focus();
                }
                else if (txtQ != null && txtQ.Tag == currentChk.Tag && !currentChk.Checked)
                {
                    txtQ.Enabled = false;
                }


            }
        }

        private void txtText_Validating(object sender, CancelEventArgs e) //validate all requried field
        {
            TextBox currentTextBox = (TextBox)sender;


            if (currentTextBox.TextLength > 0)
            {
                //errProvider.SetError(currentTextBox, String.Empty);
                currentTextBox.BackColor = System.Drawing.Color.White;
            }
            else
            {

                //errProvider.SetError(currentTextBox,
                //    "It is requried field. Please insert the appropriate data. ");
                currentTextBox.BackColor = System.Drawing.Color.Yellow;
                MessageBox.Show("It is requried field. Please insert the appropriate data.");
            }

        }
        private void txtTextRelative_Validating(object sender, CancelEventArgs e) //validate all requried field
        {
            TextBox currentTextBox = (TextBox)sender;


            if (currentTextBox.TextLength > 0 || currentTextBox.Text != "")
            {
               // errProvider.SetError(currentTextBox, String.Empty);
                currentTextBox.BackColor = System.Drawing.Color.White;
                RelativeValidate = true;
            }
            else
            {

                //errProvider.SetError(currentTextBox,
                 //     "It is requried field. Please insert the appropriate data. ");
                currentTextBox.BackColor = System.Drawing.Color.Yellow;
                RelativeValidate = false;
                MessageBox.Show("It is requried field. Please insert the appropriate data.");

            }

        }

        private void tbpGeneral_Click(object sender, EventArgs e)
        {

        }

        private void tbpStudentMedical_Click(object sender, EventArgs e)
        {

        }

        private void btnAddMedical_Click(object sender, EventArgs e)
        {
            DomainContext objContext1 = new DomainContext(new ManageStudent());
            try
            {
                if (MedicalInformationId == 0)
                {
                    //objContext1.AddField(EntityMapper.MedicalInformation.MEDICALINFORMATIONID, MedicalInformationId);
                    objContext1.AddField(EntityMapper.MedicalInformation.STUDENTID, txtId.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.HEIGHT, txtHeight.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.WEIGHT, txtWeight.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DOCTORNAME, txtDoctorName.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DOCTORCELLNO, txtDoctorCell.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DOCTORPHONENO, txtDoctorPh.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.BLOODGROUP, cmbBloodGroup.SelectedItem);
                    objContext1.AddField(EntityMapper.MedicalInformation.ALLERGIESPROBLEM, chkQ2.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.ALLERGIESPROBLEMDETAIL, txtQ2.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DIABETICPROBLEM, chkQ1.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.DIABETICPROBLEMDETAIL, txtQ1.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.EPILESPYPROBLEM, chkQ3.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.EPILESPYPROBLEMDETAIL, txtQ3.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.EYESIGHTPROBLEM, chkQ4.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.EYESIGHTPROBLEMDETAIL, txtQ4.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.HEARINGPROBLEM, chkQ6.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.HEARINGPROBLEMDETAIL, txtQ6.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.PARTICIPATIONINSPORTPROBLEM, chkQ5.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.PARTICIPATIONINSPORTPROBLEMDETAIL, txtQ5.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.SERIOUSILLNESS, chkQ7.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.SERIOUSILLNESSDEATAIL, txtQ7.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.TAKEREGULARMEDICATION, chkQ8.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.TAKEREGULARMEDICATIONDETAIL, txtQ8.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.OTHERDETAILS, txtQ9.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.CREATEDON, DateTime.Today);
                    objContext1.AddField(EntityMapper.MedicalInformation.MODIFIEDON, DateTime.Today);
                    objContext1.AddRecord(EntityMapper.Entities.MEDICALINFORMATION);
                    objContext1.Submit();
                    objContext1.Insert(UseTransaction.NO);
                    MessageBox.Show("Medical information created successfully... ");
                    MedicalInformationId = objContext1.BusinessObject.ConvertManageStudent().ID.ConvertInteger();
                }
                else
                {
                    objContext1.AddField(EntityMapper.MedicalInformation.MEDICALINFORMATIONID, MedicalInformationId);
                    objContext1.AddField(EntityMapper.MedicalInformation.STUDENTID, txtId.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.HEIGHT, txtHeight.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.WEIGHT, txtWeight.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DOCTORNAME, txtDoctorName.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DOCTORCELLNO, txtDoctorCell.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DOCTORPHONENO, txtDoctorPh.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.BLOODGROUP, cmbBloodGroup.SelectedItem);
                    objContext1.AddField(EntityMapper.MedicalInformation.ALLERGIESPROBLEM, chkQ2.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.ALLERGIESPROBLEMDETAIL, txtQ2.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.DIABETICPROBLEM, chkQ1.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.DIABETICPROBLEMDETAIL, txtQ1.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.EPILESPYPROBLEM, chkQ3.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.EPILESPYPROBLEMDETAIL, txtQ3.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.EYESIGHTPROBLEM, chkQ4.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.EYESIGHTPROBLEMDETAIL, txtQ4.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.HEARINGPROBLEM, chkQ6.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.HEARINGPROBLEMDETAIL, txtQ6.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.PARTICIPATIONINSPORTPROBLEM, chkQ5.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.PARTICIPATIONINSPORTPROBLEMDETAIL, txtQ5.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.SERIOUSILLNESS, chkQ7.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.SERIOUSILLNESSDEATAIL, txtQ7.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.TAKEREGULARMEDICATION, chkQ8.Checked);
                    objContext1.AddField(EntityMapper.MedicalInformation.TAKEREGULARMEDICATIONDETAIL, txtQ8.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.OTHERDETAILS, txtQ9.Text);
                    objContext1.AddField(EntityMapper.MedicalInformation.CREATEDON, DateTime.Today);
                    objContext1.AddField(EntityMapper.MedicalInformation.MODIFIEDON, DateTime.Today);
                    objContext1.AddRecord(EntityMapper.Entities.MEDICALINFORMATION);
                    objContext1.Submit();
                    objContext1.Update(UseTransaction.NO);
                    MessageBox.Show("Medical information updated successfully... ");
                    MedicalInformationId = objContext1.BusinessObject.ConvertManageStudent().ID.ConvertInteger();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void tbcStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
            {
                if (tbcStudent.SelectedIndex != 0)
                {
                    MessageBox.Show("Please first add student record.");
                    tbcStudent.SelectedIndex = 0;
                }
            }
            switch (tbcStudent.SelectedIndex)
            {
                case 0:
                    txtFName.Focus();
                    break;
                case 1:
                    txtHeight.Focus();
                    break;
                case 2:
                    txtInstituteName.Focus();
                    break;
                case 3:
                    txtActivity.Focus();
                    break;
                case 4:
                    txtAchievement.Focus();
                    break;
                case 5:
                    txtRelativeFirstName.Focus();
                    break;
                case 6:
                    dtpkFromDateAttendance.Focus();
                    break;
                case 7:
                    //   cmbFeesType.Focus();
                    break;





            }
        }

        private void frmManageStudentDetail_Activated(object sender, EventArgs e)
        {

        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnAddDiscount_Click(sender, e);
            }
        }

        private void txtDiscount_Validating(object sender, CancelEventArgs e)
        {
            //Regex regex = new Regex("^[0-9]+$");

            //if (!regex.IsMatch(txtDiscount.Text))
            //{
            //    errProvider.SetError(txtDiscount, "Please Enter Discount in Number");
            //    txtDiscount.BackColor = Color.AliceBlue;
            //}
            //else
            //{
            //    errProvider.SetError(txtDiscount, "");
            //    txtDiscount.BackColor = Color.White;

            //}
        }

        private void btnAddDiscount_Click(object sender, EventArgs e)
        {
            //DomainContext objContext = new DomainContext(new ManageStudent());
            //Regex regex = new Regex("^[0-9]+$");

            //if (!regex.IsMatch(txtDiscount.Text))
            //{
            //    errProvider.SetError(txtDiscount, "Please Enter Discount in Number");
            //    txtDiscount.BackColor = Color.AliceBlue;
            //    return;
            //}
            //else
            //{
            //    errProvider.SetError(txtDiscount, "");
            //    txtDiscount.BackColor = Color.White;
            //    Saved = 0;

            //}
            //try
            //{


            //    if (txtDiscount.Text.Length <= 0)
            //    {
            //        MessageBox.Show("Please Enter Discount.");
            //        txtDiscount.BackColor = Color.AliceBlue;
            //        errProvider.SetError(txtDiscount, "Please Enter Discount.");
            //        return;
            //    }
            //    else
            //    {
            //        objContext.AddField(EntityMapper.FeesAccount.DISCOUNT, txtDiscount.Text);
            //        errProvider.SetError(txtDiscount, "");
            //        txtDiscount.BackColor = Color.White;

            //    }
            //    if (btnAddDiscount.Text == "Edit")
            //    {
            //        objContext.AddField(EntityMapper.FeesAccount.FEESACCOUNTID, iFeesAccountId);
            //        objContext.AddField(EntityMapper.FeesAccount.STUDENTID, txtId.Text);
            //        objContext.AddField(EntityMapper.FeesAccount.FEESTYPEID, cmbFeesType.SelectedValue);
            //        objContext.AddField(EntityMapper.FeesAccount.MODIFIEDON, DateTime.Today);
            //        objContext.AddField(EntityMapper.FeesAccount.CREATEDON, DateTime.Today);
            //        objContext.AddRecord(EntityMapper.Entities.FEESACCOUNT);
            //        objContext.Submit();
            //        objContext.Update(UseTransaction.NO);
            //        btnAddDiscount.Text = "Add";
            //        cmbFeesType.Enabled = true;
            //        Saved = 0;
            //    }
            //    else
            //    {
            //        objContext.AddField(EntityMapper.FeesAccount.STUDENTID, txtId.Text);
            //        objContext.AddField(EntityMapper.FeesAccount.FEESTYPEID, cmbFeesType.SelectedValue);
            //        objContext.AddField(EntityMapper.FeesAccount.MODIFIEDON, DateTime.Today);
            //        objContext.AddField(EntityMapper.FeesAccount.CREATEDON, DateTime.Today);
            //        objContext.AddRecord(EntityMapper.Entities.FEESACCOUNT);
            //        objContext.Submit();
            //        objContext.Insert(UseTransaction.NO);
            //        Saved = 0;
            //    }

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}

            //objContext.AddField(EntityMapper.FeesAccount.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
            //grdFeesAccount.DataSource = objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID1);
            //for (int i = 0; i < grdFeesAccount.Columns.Count; i++)
            //{
            //    grdFeesAccount.Columns[3].Visible = false;
            //    {
            //        grdFeesAccount.Columns[i].Width = 750 / 3;
            //    }
            //}
            //// grdFeesAccount.= objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID1);

        }

        private void cmbFeesType_SelectedValueChanged(object sender, EventArgs e)
        {
            //    if (AllowLoad)
            //    {
            //        DomainContext objContext = new DomainContext(new ManageFees());
            //        objContext.AddField(EntityMapper.FeesType.FEESTYPEID, cmbFeesType.SelectedValue);
            //        objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);
            //        if (objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1).Count > 0)
            //        {
            //            if (cmbFeesType.SelectedText != "Balance Clearance")
            //            {


            //                txtActualFees.Text = objContext.BusinessObject.DataList[0].ConvertFeesType().Amount.ToString();

            //                for (int iCount = 0; iCount < grdFeesAccount.RowCount; iCount++)
            //                {
            //                    if (cmbFeesType.Text == grdFeesAccount[0, iCount].Value.ToString())
            //                    {
            //                        grdFeesAccount.Rows[iCount].Selected = true;
            //                        iFeesAccountId = grdFeesAccount[3, iCount].Value.ConvertInteger();
            //                        txtDiscount.Text = grdFeesAccount[2, iCount].Value.ToString();
            //                        txtActualFees.Text = grdFeesAccount[1, iCount].Value.ToString();
            //                        txtPayableFees.Text = (txtActualFees.Text.ConvertDecimal() - txtDiscount.Text.ConvertDecimal()).ToString();

            //                        btnAddDiscount.Text = "Edit";
            //                        break;
            //                        /// grdFeesAccount_CellMouseDoubleClick(sender, iCount);
            //                    }
            //                    else
            //                    {
            //                        btnAddDiscount.Text = "Add";
            //                        txtDiscount.Text = "0";
            //                        txtPayableFees.Text = txtActualFees.Text;
            //                    }

            //                }

            //            }
            //            else
            //            {
            //                objContext.AddField(EntityMapper.StudentProfile.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
            //                objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ID);
            //                txtActualFees.Text = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Balance.ToString();
            //            }
            //        }
            //    }
            //}

            //private void grdFeesAccount_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
            //{

            //}

            //private void txtDiscount_TextChanged(object sender, EventArgs e)
            //{

            //    Regex regex = new Regex("^[0-9]+$");
            //    if (regex.IsMatch(txtDiscount.Text))
            //    {
            //        txtPayableFees.Text = (txtActualFees.Text.ConvertDecimal() - txtDiscount.Text.ConvertDecimal()).ToString();
            //    }
            //    else
            //    {
            //        txtPayableFees.Text = "!!!";
            //    }


        }

        private void grdFeesAccount_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //if (AllowLoad)
            //{
            //    iFeesAccountId = grdFeesAccount[3, e.RowIndex].Value.ConvertInteger();
            //    txtDiscount.Text = grdFeesAccount[2, e.RowIndex].Value.ToString();
            //    txtActualFees.Text = grdFeesAccount[1, e.RowIndex].Value.ToString();
            //    txtPayableFees.Text = (txtActualFees.Text.ConvertDecimal() - txtDiscount.Text.ConvertDecimal()).ToString();
            //    btnAddDiscount.Text = "Edit";
            //    //  cmbFeesType.Enabled = false;
            //    cmbFeesType.Text = grdFeesAccount[0, e.RowIndex].Value.ToString();
            //}
        }

      





        private void grdStdEduHistory_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                objContextD.AddField(EntityMapper.PreviousSchoolDetail.PREVIOUSSCHOOLDETAILID, grdStdEduHistory[1, e.RowIndex].Value);
                objContextD.Load(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL, DomainMapper.GET_PREVIOUSSCHOOLDETAIL_BY_ID1);


                if (MessageBox.Show("Do you want to delete  record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    try
                    {



                        objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertPreviousSchoolDetail());
                        objContextD.Submit();
                        objContextD.Delete(UseTransaction.NO);

                        SaveAndClose = 1;
                        MessageBox.Show("Deleted successfully");
                        objContextD.AddField(EntityMapper.PreviousSchoolDetail.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                        grdStdEduHistory.DataSource = objContextD.Load(EntityMapper.Entities.PREVIOUSSCHOOLDETAIL, DomainMapper.GET_PREVIOUSSCHOOLDETAIL_BY_ID);
                    }





                        //  this.Close();

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void grdStdExtraActivities_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == 0 && grdStdExtraActivities.ColumnCount > 1)
            {
                objContextD.AddField(EntityMapper.Activity.ACTIVITYID, grdStdExtraActivities[1, e.RowIndex].Value);
                objContextD.Load(EntityMapper.Entities.ACTIVITY, DomainMapper.GET_ACTIVITY_BY_ID1);


                if (MessageBox.Show("Do you want to delete  record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    try
                    {



                        objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertActivity());
                        objContextD.Submit();
                        objContextD.Delete(UseTransaction.NO);

                        SaveAndClose = 1;
                        MessageBox.Show("Deleted successfully");
                        objContextD.AddField(EntityMapper.Activity.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                        grdStdExtraActivities.DataSource = objContextD.Load(EntityMapper.Entities.ACTIVITY, DomainMapper.GET_ACTIVITY_BY_ID);
                    }





                        //  this.Close();

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void grdStdAchievement_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == 0 && grdStdAchievement.ColumnCount > 1)
            {
                objContextD.AddField(EntityMapper.Achievement.ACHIEVEMENTID, grdStdAchievement[1, e.RowIndex].Value);
                objContextD.Load(EntityMapper.Entities.ACHIEVEMENT, DomainMapper.GET_ACHIEVEMENT_BY_ID1);


                if (MessageBox.Show("Do you want to delete  record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    try
                    {



                        objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertAchievement());
                        objContextD.Submit();
                        objContextD.Delete(UseTransaction.NO);

                        SaveAndClose = 1;
                        MessageBox.Show("Deleted successfully");
                        objContextD.AddField(EntityMapper.Achievement.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                        grdStdAchievement.DataSource = objContextD.Load(EntityMapper.Entities.ACHIEVEMENT, DomainMapper.GET_ACHIEVEMENT_BY_ID);
                    }





                        //  this.Close();

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void grdStdRelatives_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == 0 && grdStdRelatives.ColumnCount > 1)
            {
                objContextD.AddField(EntityMapper.Relative.RELATIVEID, grdStdRelatives[1, e.RowIndex].Value);
                objContextD.Load(EntityMapper.Entities.RELATIVE, DomainMapper.GET_RELATIVE_BY_ID1);


                if (MessageBox.Show("Do you want to delete  record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    try
                    {



                        objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertRelative());
                        objContextD.Submit();
                        objContextD.Delete(UseTransaction.NO);

                        SaveAndClose = 1;
                        MessageBox.Show("Deleted successfully");
                        objContextD.AddField(EntityMapper.Relative.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                        grdStdRelatives.DataSource = objContextD.Load(EntityMapper.Entities.RELATIVE, DomainMapper.GET_RELATIVE_BY_ID);
                    }





                        //  this.Close();

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void btnClearBalance_Click(object sender, EventArgs e)
        {


            frmPrintFeesClearance objForm = new frmPrintFeesClearance();
            GlobalVariabel.iStudentId = Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId);

            objForm.ShowDialog();
        }

        private void btnSaveFeesDiscount_Click(object sender, EventArgs e)
        {
            try
            {
                DomainContext objContext = new DomainContext(new ManageStudent());

                for (int iLoop = 0; iLoop < grdFeesAccount.RowCount; iLoop++)
                {

                    objContext.AddField(EntityMapper.FeesAccount.FEESACCOUNTID, Convert.ToInt32(grdFeesAccount[3, iLoop].Value));
                    objContext.AddField(EntityMapper.FeesAccount.FEESTYPEID, Convert.ToInt32(grdFeesAccount[4, iLoop].Value));
                    objContext.AddField(EntityMapper.FeesAccount.DISCOUNT, Convert.ToDecimal(grdFeesAccount[2, iLoop].Value));
                    objContext.AddField(EntityMapper.FeesAccount.ACTIVE, true);
                    objContext.AddField(EntityMapper.FeesAccount.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesAccount.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesAccount.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesAccount.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(txtId.Text));
                    objContext.AddRecord(EntityMapper.Entities.FEESACCOUNT);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grdFees_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {

            if (e.RowIndex == -1)
            {
                // fill gradient background
                Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                e.CellBounds, Color.FromArgb(220, 235, 254), Color.FromArgb(177, 211, 255),
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                gradientBrush.Dispose();

                //// paint rest of cell
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                DataGridViewPaintParts.ContentForeground);
                e.Handled = true;

            }
        }

        private void cmbFeesStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
           

            //ReportDataSource rptSource = new ReportDataSource();


            //switch (cmbFeesStatus.Text)
            //{


            //    case "Both":
            //        {
            //            var challan = context.FeesVouchers.Where(s => s.StudentId == Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId)).ToList();
            //            rptSource.Value = challan;
            //            rpt.LocalReport.DataSources.Clear();
            //            rptSource.Name = "DataSetFeesChallan_FeesVoucher";
            //            rpt.LocalReport.DataSources.Add(rptSource);
            //            rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.StudentFeesHistory.rdlc";
            //            this.rpt.RefreshReport();
            //            break;
            //        }

            //    case "Paid":
            //        {
            //            var challan = context.FeesVouchers.Where(s => s.StudentId == Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId) && s.Paid == "Paid").ToList();
            //            rptSource.Value = challan;
            //            rpt.LocalReport.DataSources.Clear();
            //            rptSource.Name = "DataSetFeesChallan_FeesVoucher";
            //            rpt.LocalReport.DataSources.Add(rptSource);
            //            rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.StudentFeesHistory.rdlc";
            //            this.rpt.RefreshReport();
            //            break;
            //        }

            //    case "Not Paid":
            //        {
            //            var challan = context.FeesVouchers.Where(s => s.StudentId == Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId) && s.Paid == "Not Paid").ToList();
            //            rptSource.Value = challan;
            //            rpt.LocalReport.DataSources.Clear();
            //            rptSource.Name = "DataSetFeesChallan_FeesVoucher";
            //            rpt.LocalReport.DataSources.Add(rptSource);
            //            rpt.LocalReport.ReportEmbeddedResource = "EdoftExpress.Reports.Fees.StudentFeesHistory.rdlc";
            //            this.rpt.RefreshReport();
            //            break;
            //        }


            //}
        }

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                cmbBranch_SelectionChangeCommitted(sender, e);
                Saved = 0;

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

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //DomainContext objContext = new DomainContext(new ManageInstitute());

            //try
            //{
            //    objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
            //    cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
            //    if (txtId.Text == "-1")
            //    {
            //        DALDataContext objDataContext = new DALDataContext();
            //        var GRNo = (from oD in objDataContext.StudentProfiles
            //                    where oD.Section.Class.BranchId == cmbBranch.SelectedValue.ConvertInteger()
            //                    select oD.GeneralRegistrationNo).Max();
            //        if (txtGRNo.Text.ConvertInteger() != GRNo.ConvertInteger())
            //        {
            //            txtGRNo.Text = (GRNo.ConvertInteger() + 1).ToString();
            //        }
            //    }

            //    cmbClass_SelectionChangeCommitted(sender, e);


            //}



            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    objContext = null;
            //}



        }

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                objContext.AddField(EntityMapper.Section.CLASSESID, Convert.ToInt32(cmbClass.SelectedValue));
                cmbSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
                Saved = 0;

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

        private void frmManageStudentDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;

        }

        private void cmbAttendanceStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            BindAttendanceGrid();
        }
    }

}













