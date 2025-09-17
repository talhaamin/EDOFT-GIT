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
    public partial class frmManageJobTitleDetail : EdoftExpress.frmTemplateDetail
    {
        public frmManageJobTitleDetail()
        {
            InitializeComponent();
        }

        int Saved = 0;
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        private void frmManageJobTitleDetail_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
                objForm1.spltPanelUpper.Panel1Collapsed = true;
                btnMainBar.Text = "Job Title";
               

                if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
                {
                    txtId.Text = Convert.ToString(GlobalVariabel.SelectedRowId);



                    objContext.AddField(EntityMapper.JobTitle.JOBTITLEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.JOBTITLE, DomainMapper.GET_JOBTITLE_BY_ID);
                    txtJobTitle.Text = objContext.BusinessObject.DataList[0].ConvertJobTitle().Description.ConvertString();
                    Saved = 1;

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

        private void frmManageJobTitleDetail_FormClosing(object sender, FormClosingEventArgs e)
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
            DomainContext objContext = new DomainContext(new ManageEmployee());
            try
            {
                if (txtJobTitle.Text != "" || txtJobTitle.Text.Length == 0)
                {

                    MessageBox.Show("Job Title is requried field.");
                    return;
                }
                if (txtId.Text != "-1")
                {
                    objContext.AddField(EntityMapper.JobTitle.ACTIVE, true);
                    objContext.AddField(EntityMapper.JobTitle.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.JobTitle.CREATEDON, DateTime.Today.Date);
                    objContext.AddField(EntityMapper.JobTitle.DESCRIPTION, txtJobTitle.Text);
                    objContext.AddField(EntityMapper.JobTitle.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.JobTitle.MODIFIEDON, DateTime.Today.Date);
                    objContext.AddField(EntityMapper.JobTitle.JOBTITLEID, Convert.ToInt32(txtId.Text));
                    objContext.AddRecord(EntityMapper.Entities.JOBTITLE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                   
                    txtId.Text = objContext.BusinessObject.ConvertManageEmployee().ID.ToString();
                }

                else
                {
                    objContext.AddField(EntityMapper.JobTitle.ACTIVE, true);
                    objContext.AddField(EntityMapper.JobTitle.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.JobTitle.CREATEDON, DateTime.Today.Date);
                    objContext.AddField(EntityMapper.JobTitle.DESCRIPTION, txtJobTitle.Text);
                    objContext.AddField(EntityMapper.JobTitle.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.JobTitle.MODIFIEDON, DateTime.Today.Date);
                    objContext.AddRecord(EntityMapper.Entities.JOBTITLE);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    txtId.Text = objContext.BusinessObject.ConvertManageEmployee().ID.ToString();
                    SaveCloseFlag = 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveandNew_Click(object sender, EventArgs e)
        {
            
            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
                txtJobTitle.Text = "";
                txtId.Text = "-1";
                btnDelete.Enabled = false;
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
                if (Saved == 1)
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
            DomainContext objContextD = new DomainContext(new ManageEmployee());
            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                try
                {
                    objContextD.AddField(EntityMapper.JobTitle.JOBTITLEID, Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.JOBTITLE, DomainMapper.GET_JOBTITLE_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertJobTitle());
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

        private void frmManageJobTitleDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;

        }
    }
}
