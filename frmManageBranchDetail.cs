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
    public partial class frmManageBranchDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0; 
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId = -1;
        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageBranchDetail()
        {
            InitializeComponent();
        }

        private void frmManageBranchDetail_Load(object sender, EventArgs e)
        {
           
            DomainContext objContext = new DomainContext(new ManageInstitute()); 
              try
                {
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"]; 
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Branch";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }
          
            
          
          
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {              
                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);
              
              
                  objContext.AddField(EntityMapper.Branch.BRANCHID, EdoftExpress.GlobalVariabel.SelectedRowId); 
                  objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                  txtBranchName.Text = objContext.BusinessObject.DataList[0].ConvertBranch().BranchName;
                  txtAddress.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Address;
                  txtEmail.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Email;
                  txtFax.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Fax;
                  txtOtherInfo.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Description;
                  txtPh1.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Phone1;
                  txtPh2.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Phone2;
                  txtPrincipal.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Principal;
                  txtVPrincipal.Text = objContext.BusinessObject.DataList[0].ConvertBranch().VicePrincipal;
                  txtWebsite.Text = objContext.BusinessObject.DataList[0].ConvertBranch().Website;
                  if (objContext.BusinessObject.DataList[0].ConvertBranch().EstablishDate.ToString() == String.Empty)
                  { dtpkEstablishDate.Value = DateTime.Today; }
                  else
                  {
                       dtpkEstablishDate.Value = (DateTime)objContext.BusinessObject.DataList[0].ConvertBranch().EstablishDate; 
                  }
                  SchoolId = objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId.ConvertInteger();

                
              

            }
            else
            {
              
                           
                btnSaveNew.Enabled = false;  //In "New" case
                btnDelete.Enabled = false;   //In New case 
            }
            Saved = 1;
            BindSchool();
            if (!cmbInstitute.Enabled)
            {

                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;

            }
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


        

   public void BindSchool()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                if (txtId.Text != "-1")
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    cmbInstitute.SelectedValue = SchoolId;



                }
                else
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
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
            try
            {
                
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
               
                frmManageInstituteDetail objForm = new frmManageInstituteDetail();
                objForm.btnDelete.Visible = false;
                objForm.btnSaveandNew.Visible = false;
                objForm.ShowDialog();

                SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                BindSchool();
                cmbInstitute.SelectedValue = Convert.ToInt32(SchoolId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
                       

        }

        
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (cmbInstitute.SelectedValue == null || cmbInstitute.Items.Count == 0)
            {
                MessageBox.Show("Institute name is required.");
                cmbInstitute.Focus();
                return;
            }

            if (txtBranchName.Text == "" || txtBranchName.Text.Length <= 0)
            {
                MessageBox.Show("Branch name is required.");
                txtBranchName.Focus();

                return;
            }
            DomainContext objContext = new DomainContext(new ManageInstitute());

              try
                {
                    if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0) 
                      {
                         
                        
                            objContext.AddField(EntityMapper.Branch.BRANCHNAME, txtBranchName.Text);
                        
                        objContext.AddField(EntityMapper.Branch.SCHOOLID,cmbInstitute.SelectedValue);
                        objContext.AddField(EntityMapper.Branch.WEBSITE, txtWebsite.Text);
                        objContext.AddField(EntityMapper.Branch.EMAIL, txtEmail.Text);
                        objContext.AddField(EntityMapper.Branch.FAX, txtFax.Text);
                        objContext.AddField(EntityMapper.Branch.PHONE1, txtPh1.Text);
                        objContext.AddField(EntityMapper.Branch.PHONE2, txtPh2.Text);
                        objContext.AddField(EntityMapper.Branch.ADDRESS, txtAddress.Text);
                        objContext.AddField(EntityMapper.Branch.DESCRIPTION, txtOtherInfo.Text);
                        objContext.AddField(EntityMapper.Branch.MODIFIEDBY,"Anonymous");
                        objContext.AddField(EntityMapper.Branch.CREATEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.Branch.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Branch.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Branch.ESTABLISHDATE, dtpkEstablishDate.Value);
                        objContext.AddField(EntityMapper.Branch.PRINCIPAL, txtPrincipal.Text);
                        objContext.AddField(EntityMapper.Branch.VICEPRINCIPAL,txtVPrincipal.Text);
                        objContext.AddField(EntityMapper.Branch.ACTIVE, true);
                        objContext.AddRecord(EntityMapper.Entities.BRANCH);
                        objContext.Submit();
                        objContext.Insert(UseTransaction.NO);
                        Saved = 1; //To bypass the SaveDialogBox
                        txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                        MessageBox.Show("New record created successfully....", "Edoft");
                        btnDelete.Enabled = true;
                      
                    }
                    else //update
                    {
                       
                            objContext.AddField(EntityMapper.Branch.BRANCHNAME, txtBranchName.Text);
                       
                        objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                        objContext.AddField(EntityMapper.Branch.BRANCHID,txtId.Text);
                        objContext.AddField(EntityMapper.Branch.ESTABLISHDATE, DateTime.Today);
                        objContext.AddField(EntityMapper.Branch.WEBSITE, txtWebsite.Text);
                        objContext.AddField(EntityMapper.Branch.EMAIL, txtEmail.Text);
                        objContext.AddField(EntityMapper.Branch.FAX, txtFax.Text);
                        objContext.AddField(EntityMapper.Branch.PHONE1, txtPh1.Text);
                        objContext.AddField(EntityMapper.Branch.PHONE2, txtPh2.Text);
                        objContext.AddField(EntityMapper.Branch.ADDRESS, txtAddress.Text);
                        objContext.AddField(EntityMapper.Branch.DESCRIPTION, txtOtherInfo.Text);
                        objContext.AddField(EntityMapper.Branch.PRINCIPAL, txtPrincipal.Text);
                        objContext.AddField(EntityMapper.Branch.VICEPRINCIPAL, txtVPrincipal.Text);
                        objContext.AddField(EntityMapper.Branch.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Branch.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.Branch.MODIFIEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.Branch.CREATEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.Branch.ACTIVE, true);
                        objContext.AddRecord(EntityMapper.Entities.BRANCH);
                        objContext.Submit();

                        objContext.Update(UseTransaction.NO);
                        Saved = 1;
                        txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                        MessageBox.Show("Record updated successfully....", "Edoft");
                
                    }
                    SaveCloseFlag = 1;//To bypass the SaveDialogBox
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue= cmbInstitute.SelectedValue.ConvertInteger();
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = txtId.Text.ConvertInteger();
                    btnDelete.Enabled  = true; //Enable the Delete button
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

            try
            {
                Saved = 0;
                btnSave_Click_1(sender, e);

                if (Saved == 1)
                {
                    txtId.Text = "-1";
                    btnDelete.Enabled = false;
                    // BindSchool();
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            try
            {
                txtId.Text = "-1";
                Saved = 0;
                btnSave_Click_1(sender, e);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            try
            {

                SaveAndClose = 1;
                if (Saved == 0)
                {
                    btnSave_Click_1(sender, e);
                    if (txtBranchName.Text != "")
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                try
                {
                    objContextD.AddField(EntityMapper.Branch.BRANCHID,Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertBranch());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.YES);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = 0;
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
            try
            {
                Saved = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtBranchName_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                if (txtBranchName.Text == "")
                {
                    errProvider.SetError(txtBranchName, "Branch name is requried. ");
                   // txtBranchName.Focus();
                    txtBranchName.BackColor = System.Drawing.Color.AliceBlue;
                }
                else
                {
                    errProvider.SetError(txtBranchName, "");
                    txtBranchName.BackColor = System.Drawing.Color.White;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
           try
           {
            Regex regex = new Regex(@"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" + @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" + @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");
            if ((regex.IsMatch(txtEmail.Text)) || txtEmail.Text=="")
            {
                errProvider.SetError(txtEmail, "");
                txtEmail.BackColor = System.Drawing.Color.White;
            }
            else
            {
                errProvider.SetError(txtEmail, "Invalid Email address.");
               // txtEmail.Focus();
                txtEmail.BackColor = System.Drawing.Color.AliceBlue;
            }
           }
           catch (Exception ex)
           {
               MessageBox.Show(ex.Message);
           }
        }

        private void frmManageBranchDetail_FormClosing(object sender, FormClosingEventArgs e)
        {

            try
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            { 
            
            }

        }

        private void txtFax_Validating(object sender, CancelEventArgs e)
        {
            try{
            Regex regex = new Regex(@"^([0-9\-\0-9]+)$");
            if ((regex.IsMatch(txtFax.Text)) || txtFax.Text == "")
            {
                errProvider.SetError(txtFax, "");
                txtFax.BackColor = System.Drawing.Color.White;
            }
            else
            {
                errProvider.SetError(txtFax, "Invalid Fax No.");
               // txtFax.Focus();
                txtFax.BackColor = System.Drawing.Color.AliceBlue;
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                Saved = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void frmManageBranchDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }
       
    }

       
    
}
