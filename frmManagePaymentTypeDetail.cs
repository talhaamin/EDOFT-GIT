using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DataLayer;
using DomainLayer;
using Utility;
using System.Collections;
using System.Text.RegularExpressions;

namespace EdoftExpress
{
    public partial class frmManagePaymentTypeDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0; //By pass the SaveDialogBox
        int SaveCloseFlag = 0; //If requried field is empty then this flag remain 0 
        int Saved; //By pass the SaveDialogBox if Latest entry is already saved
        DomainContext objContextD = new DomainContext(new ManageFees());
        public frmManagePaymentTypeDetail()
        {
            InitializeComponent();
        }

        private void frmManagePaymentTypeDetail_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees()); //To get the table of school by the ManageInstitute Business Class
            
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"]; //To access the control on MainWindow by objForm1
            objForm1.spltPanelUpper.Panel1Collapsed = true;    //To hide the action panel

            btnMainBar.Text = "Payment Type"; //Set the Main Heading to "Institute"
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0) //SelectedRowId is global variable and it's value assign when mouse clicked on such row.If it is null it's mean that now row selected and no any data field on this form
            {
                try
                {

                    objContext.AddField(EntityMapper.PaymentType.PAYMENTTYPEID, EdoftExpress.GlobalVariabel.SelectedRowId); //Get data according to SelectedRowId.Basically SelectedRowId is primary key of School Table
                    objContext.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPE_BY_ID); //Load data by School Id
                    objContextD = objContext;
                    if (objContext.BusinessObject.DataList[0].ConvertPaymentType().AddCustomData == true)
                        chkAddCustomData.Checked = true;
                    else
                        chkAddCustomData.Checked = false;
                    
                    txtPaymentType.Text = objContext.BusinessObject.DataList[0].ConvertPaymentType().Description; //load desired field on TextBoxes
                    txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);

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
        }

        private void frmManagePaymentTypeDetail_FormClosing(object sender, FormClosingEventArgs e)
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
            DomainContext objContext = new DomainContext(new ManageFees());
            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)  //insert new record
                {

                    if (txtPaymentType.Text == "" || txtPaymentType.Text.Length <= 0) //Make sure requried field is not null
                    {
                        MessageBox.Show("Payment Type is required.");
                        txtPaymentType.Focus();

                        return;
                    }
                    else
                    {
                        objContext.AddField(EntityMapper.PaymentType.DESCRIPTION, txtPaymentType.Text);
                    }

                    objContext.AddField(EntityMapper.PaymentType.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.PaymentType.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.PaymentType.ADDCUSTOMDATA, chkAddCustomData.Checked);
                    objContext.AddRecord(EntityMapper.Entities.PAYMENTTYPE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageFees().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record  created successfully....", "Edoft");
                    objContextD.AddField(EntityMapper.PaymentType.PAYMENTTYPEID, txtId.Text);
                    objContextD.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPE_BY_ID);

                }
                else //update
                {
                    if (txtPaymentType.Text == "" || txtPaymentType.Text.Length <= 0)
                    {
                        MessageBox.Show("Payment Type is required.");
                        txtPaymentType.Focus();
                        return;
                    }
                    else
                    {
                        objContext.AddField(EntityMapper.FeesType.DESCRIPTION, txtPaymentType.Text);
                    }
                    objContext.AddField(EntityMapper.PaymentType.PAYMENTTYPEID, txtId.Text); //This syntax is not require at inserting,txtId's text is the SelectRowId and assign when form loading
                    objContext.AddField(EntityMapper.PaymentType.ADDCUSTOMDATA, chkAddCustomData.Checked);
                    objContext.AddField(EntityMapper.PaymentType.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.PaymentType.MODIFIEDON, DateTime.Today);
                    objContext.AddRecord(EntityMapper.Entities.PAYMENTTYPE);
                    objContext.Submit();

                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageFees().ID.ToString(); 
                    MessageBox.Show("Record updated successfully....", "Edoft");
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox
                EdoftExpress.Utility.GUIUtility.intPaymentTypeSelectedValue = txtId.Text.ConvertInteger();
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
                txtPaymentType.Text = "";
            }
            else
            {
                Saved = 1;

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
                if (txtPaymentType.Text != "") //Make sure window not close untill requrie field (txtInstituteName.Text) is empty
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
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertPaymentType());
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
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();  // Close this window
        }

        private void txtPaymentType_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }
    }
}
