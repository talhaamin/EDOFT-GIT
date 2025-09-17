using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;

namespace EdoftExpress
{
    
    public partial class frmManageEmployeeDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId =-1;
        int BranchId =-1;
        int DepartmentId = -1;
        int JobTitleId = -1;
        DomainContext objContextD = new DomainContext(new ManageInstitute());
       
        
        public frmManageEmployeeDetail()
        {
            InitializeComponent();
        }

        private void frmManageEmployeeDetail_Load(object sender, EventArgs e)
        {
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            this.WindowState = FormWindowState.Maximized;
            this.tbcEmloyee.SelectedIndex = EdoftExpress.Utility.GUIUtility.tab;
            DomainContext objContext = new DomainContext(new  ManageEmployee());
            try
            {

                if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
                {

                    txtId.Text = Convert.ToString(GlobalVariabel.SelectedRowId);

                    objContext.AddField(EntityMapper.Employee.EMPLOYEEID, Convert.ToInt32(EdoftExpress.GlobalVariabel.SelectedRowId));
                    objContext.Load(EntityMapper.Entities.EMPLOYEE,DomainMapper.GET_EMPLOYEE_BY_ID);
                             
                   
                  BranchId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertEmployee().BranchId);
                  DepartmentId =Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertEmployee().DepartmentId);
                  JobTitleId =Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertEmployee().JobTitleId);
                  txtFName.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertEmployee().FirstName);
                  objContext.AddField(EntityMapper.Branch.BRANCHID, BranchId);
                  objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                  SchoolId = objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId.ConvertInteger();
                  


                

                    //grdEmployeeEducation.DataSource = objContext.Load(EntityMapper.Entities.EMPLOYEEEDUCATION, DomainMapper.GET_EMPLOYEEEDUCATIONS);
                    //grdEmploymentHistory.DataSource = objContext.Load(EntityMapper.Entities.EMPLOYMENTHISTORY, DomainMapper.GET_EMPLOYMENTHISTORIES);
                    //grdEmployeeAttendance.DataSource = objContext.Load(EntityMapper.Entities.EMPLOYEEATTENDANCE, DomainMapper.GET_EMPLOYEEATTENDANCES);
                    //grdBonus.DataSource = objContext.Load(EntityMapper.Entities.BONUS, DomainMapper.GET_BONUS);
                    //grdTax.DataSource = objContext.Load(EntityMapper.Entities.TAX, DomainMapper.GET_TAXES);
                    //grdAllowance.DataSource = objContext.Load(EntityMapper.Entities.ALLOWANCE, DomainMapper.GET_ALLOWANCES);
                    //grdDeduction.DataSource = objContext.Load(EntityMapper.Entities.DEDUCTION, DomainMapper.GET_DEDUCTIONS);



                }

                else
                {
                    foreach (Control ctrl2 in tbcEmloyee.Controls)
                    {
                        foreach (Control ctrtab in ctrl2.Controls)
                        {
                            ComboBox cmb = ctrtab as ComboBox;
                            if (cmb != null)
                            {
                                if (cmb.Items.Count > 0)
                                {
                                    cmb.SelectedIndex = 0;
                                }
                            }

                        }
                    }
                }

                btnMainBar.Text = "Employee";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
         finally
            {
                objContext = null;
            }
              

                BindCombo();


            
        }

        void BindCombo()
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBuilding.DisplayMember = EntityMapper.Building.BUILDINGNAME;
                cmbBuilding.ValueMember = EntityMapper.Building.BUILDINGID;
                cmbDepartment.ValueMember = EntityMapper.Department.DEPARTMENTID;
                cmbDepartment.DisplayMember = EntityMapper.Department.NAME;
                cmbJobTitle.DisplayMember = EntityMapper.JobTitle.DESCRIPTION;
                cmbJobTitle.ValueMember = EntityMapper.JobTitle.JOBTITLEID;

                if (txtId.Text != "-1")
                {

                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    cmbInstitute.SelectedValue = SchoolId;
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    cmbBranch.SelectedValue = BranchId;
                    objContext.AddField(EntityMapper.Department.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                    cmbDepartment.DataSource = objContext.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_BRANCH_ID1);
                    cmbDepartment.SelectedValue = DepartmentId;
                    cmbJobTitle.DataSource = objContext.Load(EntityMapper.Entities.JOBTITLE, DomainMapper.GET_JOBTITLES);
                    cmbJobTitle.SelectedValue = JobTitleId;

                }
                else
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    objContext.AddField(EntityMapper.Department.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                    cmbDepartment.DataSource = objContext.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_BRANCH_ID);
                    cmbDepartment.SelectedValue = DepartmentId;
                    cmbJobTitle.DataSource = objContext.Load(EntityMapper.Entities.JOBTITLE, DomainMapper.GET_JOBTITLES);
        
                
                }
               

                //cmbJobType.DataSource = objContext1.Load(EntityMapper.Entities.JOBTYPE, DomainMapper.GET_JOBTYPES);
                //cmbJobType.DisplayMember = EntityMapper.JobType.DESCRIPTION;
                //cmbJobType.ValueMember = EntityMapper.JobType.JOBTYPEID;

                //cmbMaritalStatus.DisplayMember = EntityMapper.MaritalStatusType.DESCRIPTION;
                //cmbMaritalStatus.ValueMember = EntityMapper.MaritalStatusType.MARITALSTATUSTYPEID;
                //cmbMaritalStatus.DataSource = objContext1.Load(EntityMapper.Entities.MARITALSTATUSTYPE, DomainMapper.GET_MARITALSTATUSTYPES);
                ////objContext1.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                //cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                //cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                //cmbBranch.DataSource = objContext1.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
             
                //objContext1.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                //cmbDepartment.DataSource = objContext1.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENTS);
                //cmbDepartment.DisplayMember = EntityMapper.Department.NAME;
                //cmbDepartment.ValueMember = EntityMapper.Department.DEPARTMENTID;

             

                //cmbLeaveType.DataSource = objContext1.Load(EntityMapper.Entities.LEAVETYPE, DomainMapper.GET_LEAVETYPES);
                //cmbLeaveType.DisplayMember = EntityMapper.LeaveType.DESCRIPTION;
                //cmbLeaveType.ValueMember = EntityMapper.LeaveType.LEAVETYPEID;

                //cmbBonusType.DataSource = objContext1.Load(EntityMapper.Entities.BONUSTYPE, DomainMapper.GET_BONUSTYPES);
                //cmbBonusType.DisplayMember = EntityMapper.BonusType.DESCRIPTION;
                //cmbBonusType.ValueMember = EntityMapper.BonusType.BONUSTYPEID;

                //cmbTaxType.DataSource = objContext1.Load(EntityMapper.Entities.TAXTYPE, DomainMapper.GET_TAXTYPES);
                //cmbTaxType.DisplayMember = EntityMapper.TaxType.DESCRIPTION;
                //cmbTaxType.ValueMember = EntityMapper.TaxType.TAXTYPEID;

                //cmbAllowanceType.DataSource = objContext1.Load(EntityMapper.Entities.ALLOWANCETYPE, DomainMapper.GET_ALLOWANCETYPES);
                //cmbAllowanceType.DisplayMember = EntityMapper.AllowanceType.DESCRIPTION;
                //cmbAllowanceType.ValueMember = EntityMapper.AllowanceType.ALLOWANCETYPEID;

                //cmbDeductionType.DataSource = objContext1.Load(EntityMapper.Entities.DEDUCTIONTYPE, DomainMapper.GET_DEDUCTIONTYPES);
                //cmbDeductionType.DisplayMember = EntityMapper.DeductionType.DESCRIPTION;
                //cmbDeductionType.ValueMember = EntityMapper.DeductionType.DEDUCTIONTYPEID;


                //cmbDesignation.DataSource = objContext1.Load(EntityMapper.Entities.JOBTITLE, DomainMapper.GET_JOBTITLES);
                //cmbDesignation.DisplayMember = EntityMapper.JobTitle.DESCRIPTION;
                //cmbDesignation.ValueMember = EntityMapper.JobTitle.JOBTITLEID;

                //cmbAppraisalType.DataSource = objContext1.Load(EntityMapper.Entities.APPRAISALTYPE, DomainMapper.GET_APPRAISALTYPES);
                //cmbAppraisalType.DisplayMember = EntityMapper.AppraisalType.DESCRIPTION;
                //cmbAppraisalType.ValueMember = EntityMapper.AppraisalType.APPRAISALTYPEID;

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

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

       
        private void btnAddEmployeePrimitives_Click(object sender, EventArgs e)
        {
            
        }

        private void frmManageEmployeeDetail_FormClosing(object sender, FormClosingEventArgs e)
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

        private void btnAddInstitute_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {


                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbInstitute.SelectedValue);
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                SchoolId = Convert.ToInt32(cmbInstitute.SelectedValue);
                frmManageInstituteDetail objForm = new frmManageInstituteDetail();
                objForm.btnSaveandNew.Visible = false;
                objForm.btnDelete.Visible = false;
                objForm.ShowDialog();
                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;

                if (SchoolId != EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue)
                {
                    cmbBranch.DataSource = null;
                    cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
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
            try
            {
                if (cmbInstitute.SelectedValue != null)
                {
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    frmManageBranchDetail objForm = new frmManageBranchDetail();
                    objForm.cmbInstitute.Enabled = false;
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.btnDelete.Visible = false;
                    objForm.btnSaveandNew.Visible = false;
                    objForm.ShowDialog();

                    cmbInstitute_SelectionChangeCommitted(sender, e);
                    cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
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
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBranch.SelectedValue != null)
                {
                   
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbDepartment.SelectedValue);
                        EdoftExpress.Utility.GUIUtility.intDepartmentSelectedValue = Convert.ToInt32(cmbDepartment.SelectedValue);
                   
                    

                    frmManageDepartmentDetail objForm = new frmManageDepartmentDetail();
                    objForm.cmbInstitute.Enabled = false;
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.cmbBranch.Enabled = false;
                    objForm.btnAddBranch.Enabled = false;
                    objForm.btnDelete.Visible = false;
                    objForm.btnSaveandNew.Visible = false;
                    objForm.ShowDialog();

                    cmbBranch_SelectionChangeCommitted(sender, e);
                    cmbDepartment.SelectedValue = EdoftExpress.Utility.GUIUtility.intDepartmentSelectedValue;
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

        private void btnAddJobTitle_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageEmployee());

            try
            {


                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbJobTitle.SelectedValue);
                EdoftExpress.Utility.GUIUtility.intJobTitleSelectedValue = Convert.ToInt32(cmbJobTitle.SelectedValue);


                frmManageJobTitleDetail objForm = new frmManageJobTitleDetail();
                objForm.ShowDialog();

                cmbJobTitle.DataSource = objContext.Load(EntityMapper.Entities.JOBTITLE, DomainMapper.GET_JOBTITLES);
                cmbJobTitle.SelectedValue = EdoftExpress.Utility.GUIUtility.intJobTitleSelectedValue;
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

        private void btnAddJobType_Click(object sender, EventArgs e)
        {
         
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {
          
        }

        private void btnAddBonusType_Click(object sender, EventArgs e)
        {
          
        }

        private void btnAddTaxType_Click(object sender, EventArgs e)
        {
        }

        private void btnAddAllowanceType_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAddDeductionType_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAddAppraisalType_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAddLeaveType_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAddDesignation_Click(object sender, EventArgs e)
        {

           
        }

        private void btnGender_Click(object sender, EventArgs e)
        {
            
        }

        private void btnAddMaritalStatus_Click(object sender, EventArgs e)
        {
            Form objForm = new frmPopUp();
        
            objForm.Show();
        }

        private void btnAddVisaType_Click(object sender, EventArgs e)
        {
          
        }

        private void btnAddShift_Click(object sender, EventArgs e)
        {
            Form objForm = new frmPopUp();
          
            objForm.Show();
        }

      
       
      

      
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageEmployee());

            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {
                  
                    objContext.AddField(EntityMapper.Employee.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.DEPARTMENTID,cmbDepartment.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.ROOMID,cmbRoom.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.FLOORID,cmbFloor.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.JOBTITLEID,cmbJobTitle.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.JOBTYPEID,cmbJobType.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.MARITALSTATUSID,cmbMaritalStatus.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.DATEOFBIRTH, dtpkDOB.Value);
                    objContext.AddField(EntityMapper.Employee.VISAEXPIRATIONDATE, dtpkVisa.Value);
                    objContext.AddField(EntityMapper.Employee.LASTPROMOTIONDATE, dtpkPromotion.Value);
                    objContext.AddField(EntityMapper.Employee.DATEOFLASTREVIEW, dtpkLastReview.Value);
                    objContext.AddField(EntityMapper.Employee.HIREDATE, dtpkHireDate.Value);
                    objContext.AddField(EntityMapper.Employee.DATEOFRELEASE, dtpkRelease.Value);
                    objContext.AddField(EntityMapper.Employee.ETHNICID,1);
                    objContext.AddField(EntityMapper.Employee.SUFFIXID, 1);
                    objContext.AddField(EntityMapper.Employee.TITLEID, 1);
                    objContext.AddField(EntityMapper.Employee.FIRSTNAME,txtFName.Text);
                    objContext.AddField(EntityMapper.Employee.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Employee.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Employee.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Employee.CREATEDON, DateTime.Today);    
                    objContext.AddField(EntityMapper.Employee.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.EMPLOYEE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageEmployee().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record has been created successfully....", "Edoft");
                    objContextD.AddField(EntityMapper.Employee.EMPLOYEEID, txtId.Text);
                    objContextD.Load(EntityMapper.Entities.EMPLOYEE, DomainMapper.GET_EMPLOYEE_BY_ID);

                }
                else //update
                {

                    objContext.AddField(EntityMapper.Employee.EMPLOYEEID, Convert.ToInt32(txtId.Text));
                    objContext.AddField(EntityMapper.Employee.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.DEPARTMENTID, cmbDepartment.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.ROOMID, cmbRoom.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.FLOORID, cmbFloor.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.JOBTITLEID, cmbJobTitle.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.JOBTYPEID, cmbJobType.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.MARITALSTATUSID, cmbMaritalStatus.SelectedValue);
                    objContext.AddField(EntityMapper.Employee.DATEOFBIRTH,dtpkDOB.Value);
                    objContext.AddField(EntityMapper.Employee.VISAEXPIRATIONDATE,dtpkVisa.Value);
                    objContext.AddField(EntityMapper.Employee.LASTPROMOTIONDATE, dtpkPromotion.Value);
                    objContext.AddField(EntityMapper.Employee.DATEOFLASTREVIEW, dtpkLastReview.Value);
                    objContext.AddField(EntityMapper.Employee.HIREDATE, dtpkHireDate.Value);
                    objContext.AddField(EntityMapper.Employee.DATEOFRELEASE, dtpkRelease.Value);
                    objContext.AddField(EntityMapper.Employee.ETHNICID, 1);
                    objContext.AddField(EntityMapper.Employee.SUFFIXID, 1);
                    objContext.AddField(EntityMapper.Employee.TITLEID, 1);
                    objContext.AddField(EntityMapper.Employee.FIRSTNAME, txtFName.Text);
                    objContext.AddField(EntityMapper.Employee.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Employee.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Employee.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Employee.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Employee.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.EMPLOYEE);
                    objContext.Submit();

                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageEmployee().ID.ToString();
                    MessageBox.Show("Record has been updated successfully....", "Edoft");
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox
                // EdoftExpress.Utility.GUIUtility.intSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                // EdoftExpress.Utility.GUIUtility.intSelectedValue2 = txtId.Text.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = txtId.Text.ConvertInteger();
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

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            SaveAndClose = 1;
            if (Saved == 0)
            {
                btnSave_Click_1(sender, e);
                if (txtFName.Text != "")
                {
                    this.Close();
                }
            }

            else if (Saved != 0)
            {

                if (MessageBox.Show("Do you want to close?", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    this.Close();
                }

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txt_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            txtId.Text = "-1";
            Saved = 0;
            btnSave_Click_1(sender, e); 
        }

        private void tbpEmployeeGeneral_Click(object sender, EventArgs e)
        {

        }

        private void frmManageEmployeeDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {


            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

                objContext.AddField(EntityMapper.Department.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbDepartment.DataSource = objContext.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_BRANCH_ID1);



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                objContext = null;
            }
            Saved = 0;


        }

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                
                objContext.AddField(EntityMapper.Department.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbDepartment.DataSource = objContext.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_BRANCH_ID1);



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                objContext = null;
            }
            Saved = 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageEmployee());
            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                try
                {
                    objContext.AddField(EntityMapper.Employee.EMPLOYEEID, Convert.ToInt32(txtId.Text));
                    objContext.Load(EntityMapper.Entities.EMPLOYEE, DomainMapper.GET_EMPLOYEE_BY_ID);
                    objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertEmployee());
                    objContext.Submit();
                    objContext.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                   // EdoftExpress.Utility.GUIUtility.intem = 0;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

      
    }
}
