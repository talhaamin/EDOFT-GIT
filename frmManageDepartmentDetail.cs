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
    public partial class frmManageDepartmentDetail : EdoftExpress.frmTemplateDetail
    {

        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId = -1;
        int BranchId = -1;
        public frmManageDepartmentDetail()
        {
            InitializeComponent();
        }

        private void frmManageDepartmentDetail_Load(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
                objForm1.spltPanelUpper.Panel1Collapsed = true;
                if (this.ParentForm != null)
                {
                    this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
                }



                if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
                {
                    txtId.Text = Convert.ToString(GlobalVariabel.SelectedRowId);



                    objContext.AddField(EntityMapper.Department.DEPARTMENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_ID);
                    txtDepartment.Text = objContext.BusinessObject.DataList[0].ConvertDepartment().Name;
                    txtDepartHeadName.Text = objContext.BusinessObject.DataList[0].ConvertDepartment().DepartmentalHeadName;
                    BranchId = objContext.BusinessObject.DataList[0].ConvertDepartment().BranchId.ConvertInteger();
                    if (cmbBranch.Enabled)
                    {
                        objContext.AddField(EntityMapper.Branch.BRANCHID, BranchId);
                        objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                        SchoolId = objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId.ConvertInteger();
                    }


                }
                else
                {

                    btnSaveNew.Enabled = false;  //In "New" case
                    btnDelete.Enabled = false;   //In New case 
                }
                Saved = 1;
                if (!cmbBranch.Enabled)
                {

                    SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                    BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                }
                BindCombo();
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

        void BindCombo()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                if (!cmbBranch.Enabled || txtId.Text != "-1")
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    cmbInstitute.SelectedValue = SchoolId;

                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    cmbBranch.SelectedValue = BranchId;
                }

                else
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);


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

        private void frmManageDepartmentDetail_FormClosing(object sender, FormClosingEventArgs e)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DomainContext objContextD = new DomainContext(new ManageInstitute());
            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                try
                {
                    objContextD.AddField(EntityMapper.Department.DEPARTMENTID, Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertDepartment());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                    EdoftExpress.Utility.GUIUtility.intClassSelectedValue = 0;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (cmbInstitute.SelectedValue == null)
            {
                MessageBox.Show("Institute name is required.");
                cmbInstitute.Focus();
                return;
            }
            if (cmbBranch.SelectedValue == null)
            {
                MessageBox.Show("Branch name is required.");
                cmbBranch.Focus();
                return;
            }

            if (txtDepartment.Text == "" || txtDepartment.Text.Length <= 0)
            {
                MessageBox.Show("Department name is required.");
                txtDepartment.Focus();
                return;
            }
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {


                    objContext.AddField(EntityMapper.Department.DEPARTMENTID, txtId.Text);
                    objContext.AddField(EntityMapper.Department.SCHOOLID,Convert.ToInt32( cmbInstitute.SelectedValue));
                    objContext.AddField(EntityMapper.Department.BRANCHID,Convert.ToInt32( cmbBranch.SelectedValue));
                    objContext.AddField(EntityMapper.Department.NAME,txtDepartment.Text);
                    objContext.AddField(EntityMapper.Department.DEPARTMENTALHEADNAME,txtDepartHeadName.Text);
                    objContext.AddField(EntityMapper.Department.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Department.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Department.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Department.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Department.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.DEPARTMENT);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                    EdoftExpress.Utility.GUIUtility.intDepartmentSelectedValue = objContext.BusinessObject.ConvertManageInstitute().ID.ConvertInteger();
                    MessageBox.Show("New record has been created successfully....", "Edoft");
                    btnDelete.Enabled = true;


                }
                else //update
                {
                    objContext.AddField(EntityMapper.Department.DEPARTMENTID, txtId.Text);
                    objContext.AddField(EntityMapper.Department.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    objContext.AddField(EntityMapper.Department.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                    objContext.AddField(EntityMapper.Department.NAME, txtDepartment.Text);
                    objContext.AddField(EntityMapper.Department.DEPARTMENTALHEADNAME, txtDepartHeadName.Text);
                    objContext.AddField(EntityMapper.Department.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Department.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Department.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Department.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Department.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.DEPARTMENT);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                    EdoftExpress.Utility.GUIUtility.intDepartmentSelectedValue = objContext.BusinessObject.ConvertManageInstitute().ID.ConvertInteger();
                    MessageBox.Show("Record has been updated successfully....", "Edoft");
                    btnDelete.Enabled = true;
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox
                EdoftExpress.Utility.GUIUtility.intSelectedValue3 = txtId.Text.ConvertInteger();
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

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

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
            Saved = 0;
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {

            SaveAndClose = 1;
            if (Saved == 0)
            {
                btnSave_Click_1(sender, e);
                if (txtDepartment.Text != "")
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

        private void btnSaveNew_Click(object sender, EventArgs e)
        {

            txtId.Text = "-1";
            Saved = 0;
            btnSave_Click_1(sender, e);
        }

        private void btnSaveandNew_Click(object sender, EventArgs e)
        {



            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
                txtId.Text = "-1";
                btnDelete.Enabled = false;
                // BindCombo();

                txtDepartHeadName.Text = "";
                txtDepartment.Text = "";
                           

                      


                   
              
            }
            else
            {
                Saved = 1;

            }
        }

        private void frmManageDepartmentDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }
    }


}


   

