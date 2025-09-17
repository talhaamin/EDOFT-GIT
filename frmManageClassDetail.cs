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
    public partial class frmManageClassDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId =-1;
        int BranchId = -1;
        int tempRowId;
     
        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageClassDetail()
        {
            InitializeComponent();
        }

        private void frmManageClassDetail_Load(object sender, EventArgs e)
        {


            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Classes";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }



            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);
             
              

                    objContext.AddField(EntityMapper.Classes.CLASSESID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASS_BY_ID);
                    txtClass.Text = objContext.BusinessObject.DataList[0].ConvertClass().ClassName;
                    txtDescription.Text = objContext.BusinessObject.DataList[0].ConvertClass().Description;
                    txtSections.Text = objContext.BusinessObject.DataList[0].ConvertClass().TotalNoOfSections.ToString();
                    txtStudents.Text = objContext.BusinessObject.DataList[0].ConvertClass().TotalNoOfStudents.ToString();                                      
                    BranchId = objContext.BusinessObject.DataList[0].ConvertClass().BranchId.ConvertInteger();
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
                BranchId= EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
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
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                if ( !cmbBranch.Enabled || txtId.Text != "-1")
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


        private void frmManageClassDetail_FormClosing(object sender, FormClosingEventArgs e)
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
            
            if (txtClass.Text == "" || txtClass.Text.Length <= 0)
             {
             MessageBox.Show("Class name is required.");
             txtClass.Focus();
             return;
             }
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                  
                    objContext.AddField(EntityMapper.Classes.CLASSNAME, txtClass.Text);
                    objContext.AddField(EntityMapper.Classes.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.Classes.BRANCHID, cmbBranch.SelectedValue);
                    if (txtStudentPerSection.Text== "") { txtStudentPerSection.Text = "0"; }
                    objContext.AddField(EntityMapper.Classes.NOOFSTUDENTSPERSECTION, txtStudentPerSection.Text);
                    if (txtSections.Text == "") { txtSections.Text = "0"; }
                    objContext.AddField(EntityMapper.Classes.TOTALNOOFSECTIONS, txtSections.Text);
                    if (txtStudents.Text == "") { txtStudents.Text = "0"; }
                    objContext.AddField(EntityMapper.Classes.TOTALNOOFSTUDENTS, txtStudents.Text);
                    objContext.AddField(EntityMapper.Classes.DESCRIPTION, txtDescription.Text);
                    objContext.AddField(EntityMapper.Classes.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Classes.CREATEDBY,"Anonymous");
                    objContext.AddField(EntityMapper.Classes.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Classes.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Classes.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.CLASS);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record has been created successfully....", "Edoft");
                    objContext.AddField(EntityMapper.Section.CLASSESID,Convert.ToInt32(txtId.Text));
                    objContext.AddField(EntityMapper.Section.SECTIONNAME, "A");
                    objContext.AddField(EntityMapper.Section.ACTIVE, true);
                    objContext.AddField(EntityMapper.Section.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Section.CREATEDON, DateTime.Today.Date);
                    objContext.AddField(EntityMapper.Section.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Section.MODIFIEDON, DateTime.Today.Date);
                    objContext.AddRecord(EntityMapper.Entities.SECTION);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);

                    DomainContext objContextF = new DomainContext(new ManageFees());
                    objContextF.AddField(EntityMapper.FeesType.CLASSId, Convert.ToInt32(txtId.Text));
                    objContextF.AddField(EntityMapper.FeesType.DESCRIPTION, "Tution Fees");
                    objContextF.AddField(EntityMapper.FeesType.ACTIVE, true);
                    objContextF.AddField(EntityMapper.FeesType.MODIFIEDBY, "Anonymous");
                    objContextF.AddField(EntityMapper.FeesType.MODIFIEDON, DateTime.Today.Date);
                    objContextF.AddField(EntityMapper.FeesType.CREATEDBY, "Anonymous");
                    objContextF.AddField(EntityMapper.FeesType.CREATEDON, DateTime.Today.Date);
                    objContextF.AddField(EntityMapper.FeesType.AMOUNT, 1200);
                    objContextF.AddField(EntityMapper.FeesType.PENALTY, 50);
                    objContextF.AddRecord(EntityMapper.Entities.FEESTYPE);
                    objContextF.Submit();
                    objContextF.Insert(UseTransaction.NO);


                    btnDelete.Enabled = true;


                }
                else //update
                {
                   
                    objContext.AddField(EntityMapper.Classes.CLASSNAME, txtClass.Text);
                    objContext.AddField(EntityMapper.Classes.CLASSESID, txtId.Text);
                    objContext.AddField(EntityMapper.Classes.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.Classes.BRANCHID, cmbBranch.SelectedValue);
                    if (txtStudentPerSection.Text == ""){ txtStudentPerSection.Text = "0"; }
                    objContext.AddField(EntityMapper.Classes.NOOFSTUDENTSPERSECTION, txtStudentPerSection.Text);
                    if (txtSections.Text == "")  { txtSections.Text = "0"; }
                    objContext.AddField(EntityMapper.Classes.TOTALNOOFSECTIONS, txtSections.Text);
                    if (txtStudents.Text == "") { txtStudents.Text = "0"; }
                    objContext.AddField(EntityMapper.Classes.TOTALNOOFSTUDENTS, txtStudents.Text);
                    objContext.AddField(EntityMapper.Classes.DESCRIPTION, txtDescription.Text);
                    objContext.AddField(EntityMapper.Classes.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Classes.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Classes.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Classes.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Classes.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.CLASS);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                    MessageBox.Show("Record has been updated successfully....", "Edoft");
                    btnDelete.Enabled = true;
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox
                EdoftExpress.Utility.GUIUtility.intSelectedValue3 = txtId.Text.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = cmbBranch.SelectedValue.ConvertInteger(); 
                EdoftExpress.Utility.GUIUtility.intClassSelectedValue = txtId.Text.ConvertInteger();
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
                btnDelete.Enabled = false;
               // BindCombo();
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
                if (txtClass.Text != "")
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
                    objContextD.AddField(EntityMapper.Classes.CLASSESID,Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.CLASS,DomainMapper.GET_CLASS_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertClass());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                    EdoftExpress.Utility.GUIUtility.intClassSelectedValue =0;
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

        private void txtClass_Validating(object sender, CancelEventArgs e)
        {

            if (txtClass.Text == "")
            {
                errProvider.SetError(txtClass, "Class name is requried. ");
               //txtClass.Focus();
                txtClass.BackColor = System.Drawing.Color.AliceBlue;
            }
            else
            {
                errProvider.SetError(txtClass, "");
                txtClass.BackColor = System.Drawing.Color.White;

            }
        }

        private void Integer_Validating(object sender, CancelEventArgs e)
        {
            TextBox currentTextBox = (TextBox)sender;

            Regex regex = new Regex("^[0-9]*$");
            if (regex.IsMatch(currentTextBox.Text))
            {
                errProvider.SetError(currentTextBox, String.Empty);
                currentTextBox.BackColor = System.Drawing.Color.White;
            }
            else
            {
                e.Cancel = true;
                errProvider.SetError(currentTextBox,
                      "Only numbers may be entered here. ");
                currentTextBox.BackColor = System.Drawing.Color.AliceBlue;

            }
            if (currentTextBox.Text == "")
            {
                currentTextBox.Text = "0";
            }


        }

        private void txtChange_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
            TextBox currentTextBox = (TextBox)sender;
            if (currentTextBox.Name != "txtClass")
            {
                Regex regex = new Regex("^[0-9]+$");
                if (regex.IsMatch(txtSections.Text) && regex.IsMatch(txtStudents.Text) && txtSections.Text != "0")
                {

                    txtStudentPerSection.Text = "" + (txtStudents.Text.ConvertInteger() / txtSections.Text.ConvertInteger());
                }
            }
        }

      
        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstitute.SelectedValue));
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

        private void frmManageClassDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }

    }
    }

