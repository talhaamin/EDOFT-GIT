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
    public partial class frmManageAdmissionTypeDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageAdmissionTypeDetail()
        {
            InitializeComponent();
        }

        private void frmManageAdmissionTypeDetail_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Amission TYpe";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }

            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {

                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);
                try
                {

                    objContext.AddField(EntityMapper.AdmissionType.ADMISSIONTYPEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.ADMISSIONTYPE, DomainMapper.GET_ADMISSIONTYPE_BY_ID);
                    objContextD = objContext;
                    txtAdmissionTypeDesc.Text = objContext.BusinessObject.DataList[0].ConvertAdmissionType().Description;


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

       

      

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageStudent());

            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                     if (txtAdmissionTypeDesc.Text == "" || txtAdmissionTypeDesc.Text.Length <= 0)
                    {
                        MessageBox.Show("Admission Type is required.");
                        txtAdmissionTypeDesc.Focus();

                        return;
                    }
                    else
                    {
                        objContext.AddField(EntityMapper.AdmissionType.DESCRIPTION, txtAdmissionTypeDesc.Text);
                    }
                    
                    objContext.AddField(EntityMapper.AdmissionType.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.AdmissionType.MODIFIEDON, DateTime.Today);
                    objContext.AddRecord(EntityMapper.Entities.ADMISSIONTYPE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageStudent().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record has been created successfully....", "Edoft");
                    objContextD.AddField(EntityMapper.AdmissionType.ADMISSIONTYPEID, txtId.Text);
                    objContextD.Load(EntityMapper.Entities.ADMISSIONTYPE, DomainMapper.GET_ADMISSIONTYPE_BY_ID);

                }
                else //update
                {
                    if (txtAdmissionTypeDesc.Text == "" || txtAdmissionTypeDesc.Text.Length <= 0)
                    {
                        MessageBox.Show("Admission Type is required.");
                        txtAdmissionTypeDesc.Focus();

                        return;
                    }
                    else
                    {
                        objContext.AddField(EntityMapper.AdmissionType.DESCRIPTION, txtAdmissionTypeDesc.Text);
                    }
                    objContext.AddField(EntityMapper.AdmissionType.ADMISSIONTYPEID,txtId.Text);
                    objContext.AddField(EntityMapper.AdmissionType.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.AdmissionType.MODIFIEDON, DateTime.Today);
                    objContext.AddRecord(EntityMapper.Entities.ADMISSIONTYPE);
                    objContext.Submit();

                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageStudent().ID.ToString();
                    MessageBox.Show("Record has been updated successfully....", "Edoft");
                }
                SaveCloseFlag = 1;
                btnDelete.Enabled = true; //Enable the Delete button
                btnSaveNew.Enabled = true; //Enable the Save As New button 
                EdoftExpress.Utility.GUIUtility.intAdmissionTypeSelectedValue = txtId.Text.ConvertInteger();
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
            if (Saved == 1)
            {
                txtId.Text = "-1";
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
                if (txtAdmissionTypeDesc.Text != "")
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
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertAdmissionType());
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

        private void txtAdmissionTypeDesc_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }
        private void frmManageAdmissionTypeDetail_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}
