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
using System.Linq;


namespace EdoftExpress
{
    public partial class frmFeeReminderLetter : EdoftExpress.frmTemplateDetail
    {
        public frmFeeReminderLetter()
        {
            InitializeComponent();
        }
        int Id = -1;
        int SchoolId;
        int BranchId;
        private void frmFeeReminderLetter_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

           
            BindCombo();
        }
        void BindCombo()
        {
            try
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());


                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbTitle.DisplayMember = EntityMapper.Notice.TITLE;
                cmbTitle.ValueMember = EntityMapper.Notice.NOTICEID;


              
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
            

                cmbInstitute.DataSource= objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
         

                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

                objContext.AddField(EntityMapper.Notice.BRANCHID,Convert.ToInt32(cmbBranch.SelectedValue));
                cmbTitle.DataSource= objContext.Load(EntityMapper.Entities.NOTICE,DomainMapper.GET_NOTICE_BY_BRANCHID);


                objContext.AddField(EntityMapper.Notice.NOTICEID, Convert.ToInt32(cmbTitle.SelectedValue));
                objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_ID);
                if (objContext.BusinessObject.DataList.Count > 0)
                {
                    rtxtBody.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertNotice().Body);
                    Id = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertNotice().NoticeId);
                    txtLetter.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertNotice().Title);
                }





            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
        }

        private void btnSaveA_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                if (cmbInstitute.SelectedValue == null)
                {
                    MessageBox.Show("School is requried field.");
                    cmbInstitute.BackColor = Color.AliceBlue;
                    btnAddInstitute.Focus();
                    return;
                }
                if (cmbBranch.SelectedValue == null)
                {
                  MessageBox.Show("Branch is requried field.");
                    cmbBranch.BackColor = Color.AliceBlue;
                    btnAddBranch.Focus();
                    return;
                } 
                if (txtLetter.Text == "" || txtLetter.Text.Length==0)
                {
                   
                    errp.SetError(txtLetter, "Title is requried field.");
                    txtLetter.BackColor = Color.AliceBlue;
                    return;
                }


                objContext.AddField(EntityMapper.Notice.ACTIVE, true);
                objContext.AddField(EntityMapper.Notice.CREATEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Notice.CREATEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Notice.MODIFIEDBY,"Anonymous");
                objContext.AddField(EntityMapper.Notice.MODIFIEDON,DateTime.Today);
                objContext.AddField(EntityMapper.Notice.BODY, rtxtBody.Text);
                objContext.AddField(EntityMapper.Notice.BRANCHID,Convert.ToInt32(cmbBranch.SelectedValue));
                objContext.AddField(EntityMapper.Notice.TITLE, txtLetter.Text);
                objContext.AddField(EntityMapper.Notice.NAME, txtLetter.Text);
           
                if (Id != -1)
                {
                    objContext.AddField(EntityMapper.Notice.NOTICEID, Id);
                    objContext.AddRecord(EntityMapper.Entities.NOTICE);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    
                }
                else
                {
                    objContext.AddRecord(EntityMapper.Entities.NOTICE);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    MessageBox.Show("Record saved successfully.");
                    Id = Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID);
                    
                }

                objContext.AddField(EntityMapper.Notice.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbTitle.DataSource = objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_BRANCHID);
                if (Id != -1)
                {
                    cmbTitle.SelectedValue = Id;
                    cmbTitle_SelectionChangeCommitted(sender, e);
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

        private void btnFont_Click(object sender, EventArgs e)
        {
            try
            {
                fontDialog1.ShowDialog();
                rtxtBody.SelectionFont = fontDialog1.Font;
                rtxtBody.SelectionColor = fontDialog1.Color;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Id = -1;
            rtxtBody.Text = "";
            txtLetter.Text = "";
        }

      

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                cmbBranch_SelectionChangeCommitted(sender, e);
              
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Notice.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbTitle.DataSource = objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_BRANCHID);
                cmbTitle_SelectionChangeCommitted(sender, e);


               

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }


        private void cmbTitle_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {

                objContext.AddField(EntityMapper.Notice.NOTICEID, Convert.ToInt32(cmbTitle.SelectedValue));
                objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_ID);
                if (objContext.BusinessObject.DataList.Count > 0)
                {
                    rtxtBody.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertNotice().Body);
                    Id = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertNotice().NoticeId);
                    txtLetter.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertNotice().Title);
                }
                else
                {
                    rtxtBody.Text = "";
                    txtLetter.Text = "";
                    Id = -1;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void cmbTitle_SelectedIndexChanged(object sender, EventArgs e)
        {
           

        }

        private void cmbInstitute_Validating(object sender, CancelEventArgs e)
        {
            if (cmbInstitute.SelectedValue != null)
            {
                cmbInstitute.BackColor = Color.White;
            }
        }

        private void txtLetter_Validating(object sender, CancelEventArgs e)
        {

            if (txtLetter.Text.Length >0)
            {
                errp.Clear();
                txtLetter.BackColor = Color.White;

            }
        }

        private void cmbBranch_Validating(object sender, CancelEventArgs e)
        {
            if (cmbBranch.SelectedValue != null)
            {
                cmbBranch.BackColor = Color.White;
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
                    cmbTitle.DataSource = null;
                    cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                    cmbTitle.DisplayMember = EntityMapper.Notice.TITLE;
                    cmbTitle.ValueMember = EntityMapper.Notice.NOTICEID;
                   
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

        private void btnAddBranch_Click(object sender, EventArgs e)
        {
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

                    cmbInstitute_SelectionChangeCommitted(sender, e);
                    cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                    if (SchoolId != EdoftExpress.Utility.GUIUtility.intBranchSelectedValue)
                    {
                        
                        cmbTitle.DataSource = null;
                        cmbTitle.DisplayMember = EntityMapper.Notice.TITLE;
                        cmbTitle.ValueMember = EntityMapper.Notice.NOTICEID;
                   

                    }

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

        private void btnSaveNew_Click(object sender, EventArgs e)
        {

            Id = -1;
            btnSaveA_Click(sender,e);

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            if (Id != -1)
            {
                if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    try
                    {
                        objContext.AddField(EntityMapper.Notice.NOTICEID, Id);
                        objContext.Load(EntityMapper.Entities.NOTICE, DomainMapper.GET_NOTICE_BY_ID);
                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertNotice());
                        objContext.Submit();
                        objContext.Delete(UseTransaction.YES);
                        MessageBox.Show("Deleted successfully");
                        cmbBranch_SelectionChangeCommitted(sender,e);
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

        private void btnIssue_Click(object sender, EventArgs e)
        {
            try
            {
                frmIssueLetter obj = new frmIssueLetter();
                Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                Utility.GUIUtility.strBody = rtxtBody.Text;
              
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

      
    }
}
