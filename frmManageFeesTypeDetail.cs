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
using System.Data.SqlClient;
using Utility;
using System.Collections;

namespace EdoftExpress
{
    public partial class frmManageFeesTypeDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int FeesClassifiedId=0;
        int SchoolId = -1;
        int BranchId = -1;
        int ClassId = -1;
        bool Allowed = false;
        DomainContext objContextD = new DomainContext(new ManageFees());
        public frmManageFeesTypeDetail()
        {
            InitializeComponent();
        }

        private void frmManageFeesTypeDetail_Load(object sender, EventArgs e)
        {
            //cmbFeesClassified.SelectedIndex = 1;
            DomainContext objContext = new DomainContext(new ManageFees());
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;

            btnMainBar.Text = "Fees Type";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                try
                {

                    objContext.AddField(EntityMapper.FeesType.FEESTYPEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_ID);
                    objContextD = objContext;
                    if (objContext.BusinessObject.DataList[0].ConvertFeesType().AmountType == "Fixed Amount")
                    {
                        rdbtnFixedAmount.Checked = true;
                    }
                    else
                    {
                        rdbtVariableAmount.Checked = true;
                    }
                    txtFeesType.Text = objContext.BusinessObject.DataList[0].ConvertFeesType().Description;
                    FeesClassifiedId = objContext.BusinessObject.DataList[0].ConvertFeesType().FeesTypeClassifiedId.ConvertInteger();
                    txtAmount.Text = objContext.BusinessObject.DataList[0].ConvertFeesType().Amount.ToString();
                    txtId.Text = objContext.BusinessObject.DataList[0].ConvertFeesType().FeesTypeId.ToString();
           
                    ClassId = objContext.BusinessObject.DataList[0].ConvertFeesType().ClassId.ConvertInteger();

                    objContext.AddField(EntityMapper.Classes.CLASSESID,ClassId);
                    objContext.Load(EntityMapper.Entities.CLASS,DomainMapper.GET_CLASS_BY_ID);
                    BranchId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertClass().BranchId);
                    objContext.AddField(EntityMapper.Branch.BRANCHID,BranchId);
                    objContext.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_ID);
                    SchoolId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId);

                    BindFeesType();
        

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally
                {
                    //   objContext = null;
                }

            }
            else
            {

                cmbFeesClassified.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPECLASSIFICATION, DomainMapper.GET_FEESTYPECLASSIFICATIONS);
                cmbFeesClassified.DisplayMember = EntityMapper.FeesTypeClassification.DESCRIPTION;
                cmbFeesClassified.ValueMember = EntityMapper.FeesTypeClassification.FEESTYPECLASSIFICATIONID;
                btnSaveNew.Enabled = false;
                btnDelete.Enabled = false;
                BindFeesType();


            }
            Saved = 1;
            Allowed = true;
        }






        private void btnSave_Click_1(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());
            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                    if (txtFeesType.Text == "" || txtFeesType.Text.Length <= 0)
                    {
                        MessageBox.Show("Fess Type is required.");
                        txtFeesType.Focus();

                        return;
                    }
                    else
                    {
                        objContext.AddField(EntityMapper.FeesType.DESCRIPTION, txtFeesType.Text);
                    }
                    if (cmbClass.SelectedValue == null)
                    {
                        MessageBox.Show("Class is requried.");
                        return;
                    }
                    if (cmbFeesClassified.SelectedValue == null)
                    {
                        MessageBox.Show("Fees Classification is requried.");
                        return;
                    }
                    objContext.AddField(EntityMapper.FeesType.AMOUNT, txtAmount.Text);
                    objContext.AddField(EntityMapper.FeesType.FEESTYPECLASSIFIEDID, cmbFeesClassified.SelectedValue);
                    objContext.AddField(EntityMapper.FeesType.SCHOOLId, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.FeesType.BRANCHId, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
                    if (rdbtVariableAmount.Checked == true)
                    { objContext.AddField(EntityMapper.FeesType.AMOUNTTYPE, "Fixed Amount"); }
                    else
                    {
                        objContext.AddField(EntityMapper.FeesType.AMOUNTTYPE, "Variable Amount");
                    }
                    objContext.AddField(EntityMapper.FeesType.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesType.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesType.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesType.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesType.ACTIVE, true);

                    objContext.AddRecord(EntityMapper.Entities.FEESTYPE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageFees().ID.ToString();
                    MessageBox.Show("New record  created successfully....", "Edoft");
                    objContextD.AddField(EntityMapper.FeesType.FEESTYPEID, txtId.Text);
                    objContextD.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_ID);


                    objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(cmbClass.SelectedValue));
                    objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_CLASS);
                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count;iLoop++)
                    {
                        objContextD.AddField(EntityMapper.FeesAccount.FEESTYPEID, Convert.ToInt32(txtId.Text));
                        objContextD.AddField(EntityMapper.FeesAccount.DISCOUNT, 0);
                        objContextD.AddField(EntityMapper.FeesAccount.ACTIVE, true);
                        objContextD.AddField(EntityMapper.FeesAccount.CREATEDBY, "Anonymous");
                        objContextD.AddField(EntityMapper.FeesAccount.CREATEDON, DateTime.Today);
                        objContextD.AddField(EntityMapper.FeesAccount.MODIFIEDBY, "Anonymous");
                        objContextD.AddField(EntityMapper.FeesAccount.MODIFIEDON, DateTime.Today);
                        objContextD.AddField(EntityMapper.FeesAccount.STUDENTID, objContext.BusinessObject.DataList[iLoop].ConvertStudentProfile().StudentId);
                        objContextD.AddRecord(EntityMapper.Entities.FEESACCOUNT);
                        objContextD.Submit();
                        objContextD.Insert(UseTransaction.NO);
                    }


                }
                else //update
                {
                    objContext.AddField(EntityMapper.FeesType.FEESTYPEID, txtId.Text);
                    if (txtFeesType.Text == "" || txtFeesType.Text.Length <= 0)
                    {
                        MessageBox.Show("Fess Type is required.");
                        txtFeesType.Focus();

                        return;
                    }
                    else
                    {
                        objContext.AddField(EntityMapper.FeesType.DESCRIPTION, txtFeesType.Text);
                    }
                    objContext.AddField(EntityMapper.FeesType.AMOUNT, txtAmount.Text);
                    objContext.AddField(EntityMapper.FeesType.FEESTYPECLASSIFIEDID, cmbFeesClassified.SelectedValue);
                    objContext.AddField(EntityMapper.FeesType.SCHOOLId, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.FeesType.BRANCHId, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
                    if (rdbtVariableAmount.Checked == true)
                    { objContext.AddField(EntityMapper.FeesType.AMOUNTTYPE, "Fixed Amount"); }
                    else
                    {
                        objContext.AddField(EntityMapper.FeesType.AMOUNTTYPE, "Variable Amount");
                    }

                    objContext.AddField(EntityMapper.FeesType.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesType.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesType.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesType.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesType.ACTIVE, true);

                    objContext.AddRecord(EntityMapper.Entities.FEESTYPE);
                    objContext.Submit();

                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageFees().ID.ToString();
                    MessageBox.Show("Record updated successfully....", "Edoft");
                }
                SaveCloseFlag = 1;
                EdoftExpress.Utility.GUIUtility.intFeesTypeSelectedValue = txtId.Text.ConvertInteger();
                btnDelete.Enabled = true;
                btnSaveNew.Enabled = true;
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
            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
                foreach (Control CtrlMain in Controls)
                {
                    foreach (Control CtrlTab in CtrlMain.Controls)
                    {
                        foreach (Control CtrTextBox in CtrlTab.Controls)
                        {
                            TextBox txtTemp = CtrTextBox as TextBox;
                            if (txtTemp != null)
                            {
                                txtTemp.Text = null;
                            }

                        }


                    }
                }
            }
            else
            {
                Saved = 1;

            }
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
            if (Saved == 0)
            {
                btnSave_Click_1(sender, e);
                if (txtFeesType.Text != "")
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                try
                {
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertFeesType());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                    this.Close();
                }
                catch (SqlException ex)
                {

                    {
                        switch (ex.Number)
                        {
                            case 547:
                                MessageBox.Show("It could not be Delete because ...", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                            default:
                                MessageBox.Show(ex.Message);
                                break;
                        }
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFeesType_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void btnAddFeesClassified_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());
            frmPopUp objForm = new frmPopUp();
            objForm.ShowDialog();
            try
            {
                if (EdoftExpress.GlobalVariabel.Item != String.Empty)
                {

                    objContext.AddField(EntityMapper.FeesTypeClassification.DESCRIPTION, EdoftExpress.GlobalVariabel.Item);
                    objContext.AddField(EntityMapper.FeesTypeClassification.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesTypeClassification.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesTypeClassification.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesTypeClassification.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesTypeClassification.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.FEESTYPECLASSIFICATION);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    BindFeesType();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {

            }
            EdoftExpress.GlobalVariabel.Item = String.Empty;
        }

        private void frmManageFeesTypeDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];
            if (SaveAndClose == 0)
            {
                DialogResult result = new DialogResult();
                if (Saved == 0)
                {
                    result = MessageBox.Show("Do you want to save the changes?", "Edoft", MessageBoxButtons.YesNoCancel);
                    if (result == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.Cancel;

                    }
                    else if (result == DialogResult.Yes)
                    {
                        btnSave_Click_1(sender, e);
                        if (SaveCloseFlag == 1)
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
                else if (Saved == 1)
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

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
               
  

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



       
           
        void BindFeesType()
        {
             DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                cmbFeesClassified.DisplayMember = EntityMapper.FeesTypeClassification.DESCRIPTION;
                cmbFeesClassified.ValueMember = EntityMapper.FeesTypeClassification.FEESTYPECLASSIFICATIONID;

                if (  !cmbClass.Enabled || txtId.Text != "-1")
                {

                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    cmbInstitute.SelectedValue = SchoolId;
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    cmbBranch.SelectedValue = BranchId;
                    objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                    cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                    cmbClass.SelectedValue = ClassId;
                    objContext.AddField(EntityMapper.FeesTypeClassification.FEESTYPECLASSIFICATIONID, FeesClassifiedId);
                    cmbFeesClassified.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPECLASSIFICATION, DomainMapper.GET_FEESTYPECLASSIFICATION_BY_ID);
                }

                else
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                    cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                    
                
                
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
                objForm.btnDelete.Visible = false;
                objForm.btnSaveandNew.Visible = false;
                objForm.ShowDialog();


                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                if (SchoolId != EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue)
                {
                    cmbBranch.DataSource = null;
                    cmbClass.DataSource = null;

                    cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                    cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;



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
                        cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                        cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;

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

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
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

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Saved = 0;
        }
    }
}