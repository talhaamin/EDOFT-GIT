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
    public partial class frmManageInstituteDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0; //By pass the SaveDialogBox
        int SaveCloseFlag = 0; //If requried field is empty then this flag remain 0 
        int Saved; //By pass the SaveDialogBox if Latest entry is already saved
        
        DomainContext objContextD = new DomainContext(new ManageInstitute());
   
        public frmManageInstituteDetail()
        {
            InitializeComponent();

        }


        private void frmManageInstituteDetail_Load(object sender, EventArgs e)
        {

          
            DomainContext objContext = new DomainContext(new ManageInstitute()); //To get the table of school by the ManageInstitute Business Class
           
                try
                {
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"]; //To access the control on MainWindow by objForm1
            objForm1.spltPanelUpper.Panel1Collapsed = true;    //To hide the action panel
           
            btnMainBar.Text = "Institute"; //Set the Main Heading to "Institute"
            if (this.ParentForm !=null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            } 
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0) //SelectedRowId is global variable and it's value assign when mouse clicked on such row.If it is null it's mean that now row selected and no any data field on this form
                                     
            {

                    objContext.AddField(EntityMapper.School.SCHOOLID, EdoftExpress.GlobalVariabel.SelectedRowId); //Get data according to SelectedRowId.Basically SelectedRowId is primary key of School Table
                    objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_ID); //Load data by School Id
                    txtInstituteName.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Name; //load desired field on TextBoxes
                    txtEmail.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Email;
                    txtAdminFName.Text = objContext.BusinessObject.DataList[0].ConvertSchool().AdministratorFirstName;
                    txtAdminLName.Text = objContext.BusinessObject.DataList[0].ConvertSchool().AdministratorLastName;
                    txtAddress.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Address;
                    txtFax.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Fax;
                    txtPh1.Text = objContext.BusinessObject.DataList[0].ConvertSchool().PhoneNo1;
                    txtPh2.Text = objContext.BusinessObject.DataList[0].ConvertSchool().PhoneNo2;
                    txtWebsite.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Website;
                    txtBankAccount.Text = objContext.BusinessObject.DataList[0].ConvertSchool().BankAccountNo;
                    txtOtherInfo.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Description;
                    dtpkEstablishDate.Value = (DateTime)objContext.BusinessObject.DataList[0].ConvertSchool().EstablishDate;
                    txtAnnualCharges.Text = objContext.BusinessObject.DataList[0].ConvertSchool().AnnualCharges.ToString(); 
                    txtId.Text = GlobalVariabel.SelectedRowId.ToString();
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = objContext.BusinessObject.DataList[0].ConvertSchool().SchoolId;

              
            }
            else
            {
                btnSaveNew.Enabled = false;  //In "New" case
                btnDelete.Enabled = false;   //In New case 
            }
            Saved = 1;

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





        private void btnSaveNew_Click(object sender, EventArgs e)
        {
      

            txtId.Text = "-1"; // Ready for insert
            Saved = 0;         //Make sure data must store on database as new record (even data remain same)
            btnSave_Click_1(sender, e); //Call the actions occur on btnSave_Click_1 
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            SaveAndClose = 1; //To By pass the SaveDialogBox Message
            if (Saved == 0)   //Check either changes occur on textboxes etc. or not if occur then save changes and then close
            {
                btnSave_Click_1(sender, e);
                if (txtInstituteName.Text != "") //Make sure window not close untill requrie field (txtInstituteName.Text) is empty
                {
                    this.Close(); 
                }
            }

            else if (Saved != 0) //If not changes occur then show Close MessageBox 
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
                    objContextD.AddField(EntityMapper.School.SCHOOLID,Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.SCHOOL,DomainMapper.GET_SCHOOL_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertSchool());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = 0;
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
           this.Close();  // Close this window
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

          
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());
                try
                {
                    if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)  //insert new record
                    {

                        if (txtInstituteName.Text == "" || txtInstituteName.Text.Length <= 0) //Make sure requried field is not null
                        {
                            MessageBox.Show("Institute name is required.");
                            txtInstituteName.Focus();
                           
                            return ;
                        }
                        else
                        {
                            objContext.AddField(EntityMapper.School.NAME, txtInstituteName.Text);
                        }
                        if (txtAnnualCharges.Text == "" || txtAnnualCharges.Text.Length <= 0)
                        {
                            MessageBox.Show("Annual charges are required.");
                            txtAnnualCharges.Focus();

                            return;
                        }
                        else
                        {
                            objContext.AddField(EntityMapper.School.ANNUALCHARGES , txtAnnualCharges.Text);
                        }


                        objContext.AddField(EntityMapper.School.WEBSITE, txtWebsite.Text);
                        objContext.AddField(EntityMapper.School.EMAIL, txtEmail.Text);
                        objContext.AddField(EntityMapper.School.FAX, txtFax.Text);
                        objContext.AddField(EntityMapper.School.PHONENO1, txtPh1.Text);
                        objContext.AddField(EntityMapper.School.PHONENO2, txtPh2.Text);
                        objContext.AddField(EntityMapper.School.ADDRESS, txtAddress.Text);
                        objContext.AddField(EntityMapper.School.DESCRIPTION, txtOtherInfo.Text);
                        objContext.AddField(EntityMapper.School.BANKACCOUNTNO, txtBankAccount.Text);
                        objContext.AddField(EntityMapper.School.CREATEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.School.MODIFIEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.School.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.School.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.School.ESTABLISHDATE, dtpkEstablishDate.Value);
                        objContext.AddField(EntityMapper.School.ADMINISTRATORFIRSTNAME, txtAdminFName.Text);
                        objContext.AddField(EntityMapper.School.ADMINISTRATORLASTNAME, txtAdminLName.Text);
                        objContext.AddField(EntityMapper.School.ACTIVE,true);
                        objContext.AddRecord(EntityMapper.Entities.SCHOOL);
                        objContext.Submit();
                        objContext.Insert(UseTransaction.NO);
                        Saved = 1; //To bypass the SaveDialogBox
                        txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                        MessageBox.Show("New record  created successfully....", "Edoft");
                        EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = txtId.Text.ConvertInteger();
                        btnDelete.Enabled = true;
                    }
                    else //update
                    {
                        if (txtInstituteName.Text == "" || txtInstituteName.Text.Length <= 0)
                        {
                            MessageBox.Show("Institute name is required.");
                            txtInstituteName.Focus();
                           
                            return;
                        }
                        else
                        {
                            objContext.AddField(EntityMapper.School.NAME, txtInstituteName.Text);
                        }
                        if (txtAnnualCharges.Text == "" || txtAnnualCharges.Text.Length <= 0)
                        {
                            MessageBox.Show("Annual charges are required.");
                            txtAnnualCharges.Focus();

                            return;
                        }
                        else
                        {
                            objContext.AddField(EntityMapper.School.ANNUALCHARGES, txtAnnualCharges.Text);
                        }

                        objContext.AddField(EntityMapper.School.SCHOOLID, txtId.Text); //This syntax is not require at inserting,txtId's text is the SelectRowId and assign when form loading
                        objContext.AddField(EntityMapper.School.ESTABLISHDATE, dtpkEstablishDate.Value);
                        objContext.AddField(EntityMapper.School.ADMINISTRATORFIRSTNAME, txtAdminFName.Text);
                        objContext.AddField(EntityMapper.School.ADMINISTRATORLASTNAME, txtAdminLName.Text);
                        objContext.AddField(EntityMapper.School.WEBSITE, txtWebsite.Text);
                        objContext.AddField(EntityMapper.School.EMAIL, txtEmail.Text);
                        objContext.AddField(EntityMapper.School.FAX, txtFax.Text);
                        objContext.AddField(EntityMapper.School.PHONENO1, txtPh1.Text);
                        objContext.AddField(EntityMapper.School.PHONENO2, txtPh2.Text);
                        objContext.AddField(EntityMapper.School.ADDRESS, txtAddress.Text);
                        objContext.AddField(EntityMapper.School.DESCRIPTION, txtOtherInfo.Text);
                        objContext.AddField(EntityMapper.School.BANKACCOUNTNO, txtBankAccount.Text);
                        objContext.AddField(EntityMapper.School.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.School.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.School.CREATEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.School.MODIFIEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.School.ACTIVE, true);
                        objContext.AddRecord(EntityMapper.Entities.SCHOOL);
                        objContext.Submit();

                        objContext.Update(UseTransaction.NO);
                        Saved = 1;
                        txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                        MessageBox.Show("Record updated successfully....", "Edoft");
                    }
                    SaveCloseFlag = 1;//To bypass the SaveDialogBox
                
                    btnDelete.Enabled  = true; //Enable the Delete button
                    btnSaveNew.Enabled = true; //Enable the Save As New button 
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = txtId.Text.ConvertInteger();
               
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
        private void frmManageInstituteDetail_FormClosing(object sender, FormClosingEventArgs e)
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
        // Set Saved as 0 if any changes ocuur on textbox,comboboxes etc..
        private void txtChange_TextChanged(object sender, EventArgs e)
        {

            Saved = 0;
        }

       

        private void frmManageInstituteDetail_MouseMove(object sender, MouseEventArgs e)
        {
            //MessageBox.
        }

      //Validate the requried field
        private void btnSaveandNew_Click(object sender, EventArgs e)
        {
     
            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
               
                txtId.Text = "-1";
                btnDelete.Enabled = false;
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
            txtInstituteName.Focus();
        }

        private void txtInstituteName_Validating(object sender, CancelEventArgs e)
        {
            //Regex regex = new Regex("^[]$");
            if (txtInstituteName.Text == "")
            {
                errProvider.SetError(txtInstituteName, "Institute Name is requried. ");
               // txtInstituteName.Focus();
                txtInstituteName.BackColor = System.Drawing.Color.AliceBlue;
            }
            else
            {
                errProvider.SetError(txtInstituteName, "");
                txtInstituteName.BackColor = System.Drawing.Color.White;
               
            }
           
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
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

        private void txtWebsite_Validating(object sender, CancelEventArgs e)
        {

        }

        private void txtFax_Validating(object sender, CancelEventArgs e)
        {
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

        private void frmManageInstituteDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }


    }
}
