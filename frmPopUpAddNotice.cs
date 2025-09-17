using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;


namespace EdoftExpress
{
    public partial class frmPopUpAddNotice : Form
    {
        public frmPopUpAddNotice()
        {
            InitializeComponent();
        }

        private void lblCancel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void lblAdd_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                objContext.AddField(EntityMapper.Notice.SCHOOLID, Convert.ToInt32(EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue));
                objContext.AddField(EntityMapper.Notice.BRANCHID, Convert.ToInt32(EdoftExpress.Utility.GUIUtility.intBranchSelectedValue));
                objContext.AddField(EntityMapper.Notice.NAME,Convert.ToString(txtNotice.Text));
                objContext.AddField(EntityMapper.Notice.CREATEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Notice.CREATEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Notice.MODIFIEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Notice.MODIFIEDON, DateTime.Today);
                objContext.AddRecord(EntityMapper.Entities.NOTICE);
                objContext.Submit();
                objContext.Insert(UseTransaction.NO);
                MessageBox.Show("Record has been saved successfully.");
                EdoftExpress.Utility.GUIUtility.intNoticeSelectedValue =Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID); 

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                objContext = null;
            }
            this.Close();
        }

        private void frmPopUpAddNotice_Load(object sender, EventArgs e)
        {

        }

        private void lblEdit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                objContext.AddField(EntityMapper.Notice.SCHOOLID, Convert.ToInt32(EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue));
                objContext.AddField(EntityMapper.Notice.BRANCHID, Convert.ToInt32(EdoftExpress.Utility.GUIUtility.intBranchSelectedValue));
                objContext.AddField(EntityMapper.Notice.NOTICEID, Convert.ToInt32(EdoftExpress.Utility.GUIUtility.intNoticeSelectedValue));
                objContext.AddField(EntityMapper.Notice.NAME, Convert.ToString(txtNotice.Text));
                objContext.AddField(EntityMapper.Notice.CREATEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Notice.CREATEDON, DateTime.Today);
                objContext.AddField(EntityMapper.Notice.MODIFIEDBY, "Anonymous");
                objContext.AddField(EntityMapper.Notice.MODIFIEDON, DateTime.Today);
                objContext.AddRecord(EntityMapper.Entities.NOTICE);
                objContext.Submit();
                objContext.Update(UseTransaction.NO);
                MessageBox.Show("Name update successfully.");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                objContext = null;
            }
            this.Close();
        }
    }
}
