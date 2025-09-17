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
    public partial class frmManageSectionDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId = -1;
        int BranchId = -1;
        int ClassId = -1;
        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageSectionDetail()
        {
            InitializeComponent();
        }

        private void frmManageSectionDetail_Load(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());
             try
                {
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Section";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);


               

                    objContext.AddField(EntityMapper.Section.SECTIONID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_ID);
                    txtDescription.Text =Convert.ToString(objContext.BusinessObject.DataList[0].ConvertSection().Description);
                    txtSection.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertSection().SectionName);
                    txtStdents.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertSection().TotalNoOfStudents.ToString());


                    if (cmbClass.Enabled)
                    {
                        ClassId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertSection().ClassesId);
                        objContext.AddField(EntityMapper.Classes.CLASSESID, Convert.ToInt32(ClassId));
                        objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASS_BY_ID);
                        BranchId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertClass().BranchId);

                        objContext.AddField(EntityMapper.Branch.BRANCHID, Convert.ToInt32(BranchId));
                        objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                        SchoolId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId);

                    }


               
            }
            else
            {

                btnSaveNew.Enabled = false;  //In "New" case
                btnDelete.Enabled = false;   //In New case 
            }
            Saved = 1;



            if (!cmbClass.Enabled)
            {
                SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                ClassId = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;
                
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
        public void BindCombo()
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

       
       
        private void btnSection_Click(object sender, EventArgs e)
        {
            if (EdoftExpress.Utility.GUIUtility.popup == 1)
            {
                MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];
                this.Close();
                objForm.Enabled = true;
                EdoftExpress.Utility.GUIUtility.popup = 0;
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

                      
                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL,DomainMapper.GET_SCHOOLS_SORT);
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

        private void btnBranch_Click(object sender, EventArgs e)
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
                    objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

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




        private void btnClass_Click(object sender, EventArgs e)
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
                    cmbBranch_SelectionChangeCommitted(sender,e);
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

        private void frmManageSectionDetail_FormClosing(object sender, FormClosingEventArgs e)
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
                if (cmbClass.SelectedItem == null)
                {
                    MessageBox.Show("Class name is required");
                    cmbClass.Focus();
                    return;
                }
                if (txtSection.Text == "" || txtSection.Text.Length <= 0)
                {
                    MessageBox.Show("Section is required.");
                    txtSection.Focus();

                    return;
                }
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                   
                   
                 
                        objContext.AddField(EntityMapper.Section.SECTIONNAME, txtSection.Text);
                    
                    

                  
                    objContext.AddField(EntityMapper.Section.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.Section.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.Section.CLASSESID, cmbClass.SelectedValue);
                    objContext.AddField(EntityMapper.Section.DESCRIPTION, txtDescription.Text);
                    if (txtStdents.Text == "") { txtStdents.Text = "0"; }
                    objContext.AddField(EntityMapper.Section.TOTALNOOFSTUDENTS, txtStdents.Text);
                    objContext.AddField(EntityMapper.Section.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Section.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Section.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Section.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Section.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.SECTION);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record created successfully....", "Edoft");
                    btnDelete.Enabled = true;
                }
                else //update
                {
                   
                        objContext.AddField(EntityMapper.Section.SECTIONNAME, txtSection.Text);
                    


                    objContext.AddField(EntityMapper.Section.SECTIONID, txtId.Text);
                    objContext.AddField(EntityMapper.Section.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.Section.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.Section.CLASSESID, cmbClass.SelectedValue);
                    objContext.AddField(EntityMapper.Section.DESCRIPTION, txtDescription.Text);
                    if (txtStdents.Text == "") { txtStdents.Text = "0"; }
                    objContext.AddField(EntityMapper.Section.TOTALNOOFSTUDENTS, txtStdents.Text);
                    objContext.AddField(EntityMapper.Section.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Section.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Section.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Section.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Section.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.SECTION);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                    MessageBox.Show("Record  updated successfully....", "Edoft");
                    btnDelete.Enabled = true;
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox

                btnDelete.Enabled = true; //Enable the Delete button
                btnSaveNew.Enabled = true; //Enable the Save As New button 
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = cmbBranch.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intClassSelectedValue = cmbClass.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intSectionSelectedValue = txtId.Text.ConvertInteger();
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
                btnDelete.Enabled = false;
                //    BindCombo();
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
                if (txtSection.Text != "")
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
                    objContextD.AddField(EntityMapper.Section.SECTIONID,Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.SECTION,DomainMapper.GET_SECTION_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertSection());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    EdoftExpress.Utility.GUIUtility.intSectionSelectedValue = 0;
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

        private void txtChange_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void txtSection_Validating(object sender, CancelEventArgs e)
        {
            if (txtSection.Text == "")
            {
                errProvider.SetError(txtSection, "Section is requried. ");
               // txtSection.Focus();
                txtSection.BackColor = System.Drawing.Color.AliceBlue;
            }
            else
            {
                errProvider.SetError(txtSection, "");
                txtSection.BackColor = System.Drawing.Color.White;

            }
        }

        private void txtStdents_Validating(object sender, CancelEventArgs e)
        {


            Regex regex = new Regex("^[0-9]*$");
            if (regex.IsMatch(txtStdents.Text))
            {
                errProvider.SetError(txtStdents, String.Empty);
                txtStdents.BackColor = System.Drawing.Color.White;
            }
            else
            {
                e.Cancel = true;
                errProvider.SetError(txtStdents,
                      "Only numbers may be entered here ");
                txtStdents.BackColor = System.Drawing.Color.AliceBlue;

            }
            if (txtStdents.Text == "")
            {
                txtStdents.Text = "0";
            }
        }


        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID); 
                cmbBranch_SelectionChangeCommitted(sender,e);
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

        private void frmManageSectionDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }

    


    }
}
