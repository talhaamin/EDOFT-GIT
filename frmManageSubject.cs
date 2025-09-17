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

namespace EdoftExpress
{
    public partial class frmManageSubject : EdoftExpress.frmTemplateDetail
    {
        DomainContext objContext = new DomainContext(new ManageInstitute());
        int SchoolId = -1;
        int BranchId = -1;
        int ClassId = -1;
        int Saved = 0;
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        public frmManageSubject()
        {
            InitializeComponent();
        }

        private void frmManageSubject_Load(object sender, EventArgs e)
        {
            objContext = new DomainContext(new ManageInstitute());
          
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Subject";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);


                try
                {

                    objContext.AddField(EntityMapper.Subject.SUBJECTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_ID);
                    txtSubject.Text = objContext.BusinessObject.DataList[0].ConvertSubject().SubjectName;
                    txtSubjectCode.Text = objContext.BusinessObject.DataList[0].ConvertSubject().SubjectCode;
                    txtDescription.Text = objContext.BusinessObject.DataList[0].ConvertSubject().Description;
                    ClassId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertSubject().ClassId);

                    objContext.AddField(EntityMapper.Classes.CLASSESID,Convert.ToInt32(ClassId));
                    objContext.Load(EntityMapper.Entities.CLASS,DomainMapper.GET_CLASS_BY_ID);
                    BranchId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertClass().BranchId);

                    objContext.AddField(EntityMapper.Branch.BRANCHID,Convert.ToInt32(BranchId));
                    objContext.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_ID);

                    SchoolId = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId);
                  
                    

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

            }

            BindCombo();
           Saved=1;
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
        
       

      

        private void btnSave_Click_1(object sender, EventArgs e)
        {            
           objContext = new DomainContext(new ManageInstitute());

            if (cmbClass.SelectedValue == null)
            {
                MessageBox.Show("Please Select Class.");
                return;
            }
            if (txtSubject.Text == string.Empty || txtSubject.Text.Length <= 0 || txtSubject.Text == "")
            {
                MessageBox.Show("Subject is requried field.");
                return;
            }
          

            try
            {
                objContext.AddField(EntityMapper.Subject.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                objContext.AddField(EntityMapper.Subject.CLASSID, Convert.ToInt32(cmbClass.SelectedValue));
                objContext.AddField(EntityMapper.Subject.CREATEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Subject.CREATEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Subject.DESCRIPTION, Convert.ToString(txtDescription.Text));
                objContext.AddField(EntityMapper.Subject.MODIFIEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Subject.MODIFIEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Subject.SCHOOLID, Convert.ToInt16(cmbInstitute.SelectedValue));
                objContext.AddField(EntityMapper.Subject.SUBJECTCODE, Convert.ToString(txtSubjectCode.Text));
                objContext.AddField(EntityMapper.Subject.SUBJECTNAME, Convert.ToString(txtSubject.Text));
                //objContext.AddField(EntityMapper.Subject.SUBSUBJECTTYPEID, 1);
                if (txtId.Text == "-1")
                {
                    objContext.AddRecord(EntityMapper.Entities.SUBJECT);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                    MessageBox.Show("Record create successfully.");
                }
                else
                {
                    objContext.AddField(EntityMapper.Subject.SUBJECTID, Convert.ToInt32(txtId.Text));
                    objContext.AddRecord(EntityMapper.Entities.SUBJECT);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                    MessageBox.Show("Record upadte successfully.");


                }
                Saved=1;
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
                if (txtSubject.Text != "")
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

        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();
        
           // if (!IsSaved)
           // {  
            
           //    if (MessageBox.Show("Do you want to save?", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
           //   {
           //       btnSave_Click_1(sender, e);
           //        if (!IsSaved)
           //    { return; }
           //        IsSaved =true;
           //       this.Close();
           //   }
           //   else
           //   {
           //       IsSaved = true;
           //       this.Close();

           //    }
           //}
        }

        private void txtSubject_TextChanged(object sender, EventArgs e)
        {
           
                Saved = 0;
           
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
        void BindCombo()
        {
            objContext = new DomainContext(new ManageInstitute());           

            try
            {
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                if (!cmbClass.Enabled || txtId.Text != "-1")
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

     
        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void frmManageSubject_FormClosing(object sender, FormClosingEventArgs e)
        {
            //if (!IsSaved)
            //{                         
            //    if (MessageBox.Show("Do you want to save?", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            //    {
            //        btnSave_Click_1(sender, e);
            //        if (!IsSaved)
            //        { return; }
                   
            //    }
               
            //}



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

        private void frmManageSubject_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                objContext = new DomainContext( new ManageInstitute());
                try
                {
                    objContext.AddField(EntityMapper.Subject.SUBJECTID, Convert.ToInt32(txtId.Text));
                    objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_ID1);
                    objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertSubject());
                    objContext.Submit();
                    objContext.Delete(UseTransaction.YES);
                    MessageBox.Show("Deleted successfully");
                    EdoftExpress.Utility.GUIUtility.intSectionSelectedValue = 0;
                    SaveAndClose = 1;
                    this.Close();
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

      


    }
}
