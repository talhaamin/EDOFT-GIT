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
    public partial class frmManageSessionDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId =-1;
        int BranchId = -1;
     
        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageSessionDetail()
        {
            InitializeComponent();
        }

        private void frmManageSessionDetail_Load(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Session";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }

            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);
           
                try
                {

                    objContext.AddField(EntityMapper.Session.SESSIONID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_ID);
                    txtDescription.Text = objContext.BusinessObject.DataList[0].ConvertSession().Description;
                    dtpkEndDate.Value = objContext.BusinessObject.DataList[0].ConvertSession().EndDate.ConvertDateTime();
                    dtpkStartDate.Value = objContext.BusinessObject.DataList[0].ConvertSession().StartDate.ConvertDateTime();
                    BranchId = objContext.BusinessObject.DataList[0].ConvertSession().BranchId.ConvertInteger();

                    objContext.AddField(EntityMapper.Branch.BRANCHID,Convert.ToInt32(BranchId));
                    objContext.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_ID);
                    SchoolId = objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId.ConvertInteger();
                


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
            

               btnSaveNew.Enabled = false;  //In "New" case
                btnDelete.Enabled = false;   //In New case 
            }
            Saved = 1;

           BindCombo();
           
        }


        public void BindCombo()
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

        private void btnSave_Click_1(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                if (cmbInstitute.SelectedItem == null)
                {
                    MessageBox.Show("Institute name is required.");
                    cmbInstitute.Focus(); return;
                }
                if (cmbBranch.SelectedItem == null)
                {
                    MessageBox.Show("Branch name is required.");
                    cmbBranch.Focus(); return;
                }
                if (txtDescription.Text == "" || txtDescription.Text.Length <= 0)
                {
                    MessageBox.Show("Session name is required.");
                    txtDescription.Focus();

                    return;
                }


                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                                  
                   
                        objContext.AddField(EntityMapper.Session.DESCRIPTION, txtDescription.Text);
                   
                       
                   
                      
                        objContext.AddField(EntityMapper.Session.BRANCHID, cmbBranch.SelectedValue);
                        objContext.AddField(EntityMapper.Session.SCHOOLID, cmbInstitute.SelectedValue);
                        objContext.AddField(EntityMapper.Session.STARTDATE, dtpkStartDate.Value);
                        objContext.AddField(EntityMapper.Session.ENDDATE, dtpkEndDate.Value);
                        objContext.AddField(EntityMapper.Session.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Session.CREATEDBY,"Anonymous");
                        objContext.AddField(EntityMapper.Session.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Session.MODIFIEDBY,"Anonymous");
                        objContext.AddField(EntityMapper.Session.ACTIVE,true);

                        objContext.AddRecord(EntityMapper.Entities.SESSION);
                        objContext.Submit();
                        objContext.Insert(UseTransaction.NO);
                        Saved = 1; //To bypass the SaveDialogBox
                        txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                        MessageBox.Show("New record has been created successfully....", "Edoft");
               

                    }
                
                else //update
                {

                  

                      
                            objContext.AddField(EntityMapper.Session.DESCRIPTION, txtDescription.Text);
                       

                           
                          
                            objContext.AddField(EntityMapper.Session.SESSIONID, txtId.Text);
                        objContext.AddField(EntityMapper.Session.BRANCHID, cmbBranch.SelectedValue);
                        
                        objContext.AddField(EntityMapper.Session.SCHOOLID, cmbInstitute.SelectedValue);
                        objContext.AddField(EntityMapper.Session.STARTDATE, dtpkStartDate.Value);
                        objContext.AddField(EntityMapper.Session.ENDDATE, dtpkEndDate.Value);
                        objContext.AddField(EntityMapper.Session.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Session.CREATEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.Session.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Session.MODIFIEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.Session.ACTIVE, true);
                      
                        objContext.AddRecord(EntityMapper.Entities.SESSION);
                        objContext.Submit();
                        objContext.Update(UseTransaction.NO);
                        Saved = 1;
                        txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                        MessageBox.Show("Record has been updated successfully....", "Edoft");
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

           
            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
                txtId.Text = "-1";
               // BindCombo();
                txtDescription.Text = "";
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
                if (txtDescription.Text != "")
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
                    objContextD.AddField(EntityMapper.Session.SESSIONID,Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.SESSION,DomainMapper.GET_SESSION_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertSession());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully.");
                    SaveAndClose = 1;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

     
        private void dtpkStartDate_ValueChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void frmManageSessionDetail_FormClosing(object sender, FormClosingEventArgs e)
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

        private void frmManageSessionDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }

       
    }
}
