using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmManageResultDetail : EdoftExpress.frmTemplateDetail
    {
        public frmManageResultDetail()
        {
            InitializeComponent();
        }

        private void frmManageResultDetail_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.IsDetailOpen = 1;
            btnMainBar.Text = "Results";

            DomainContext objContext1 = new DomainContext(new ManageInstitute());

            try
            {
                cmbInstitute.DataSource = objContext1.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS);
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;

                objContext1.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                cmbBranch.DataSource = objContext1.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                objContext1.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);

                //cmbClass.DisplayMember = EntityMapper.Classes.CLASSESID;
                //cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                //objContext1.AddField(EntityMapper.Classes.BRANCHID, cmbInstitute.SelectedValue);




            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                objContext1 = null;
            }


        }

        private void frmManageResultDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Do you want save?", "Edoft SaveDialogBox", MessageBoxButtons.YesNoCancel) == DialogResult.Cancel)
            {
                e.Cancel = true;
                EdoftExpress.Utility.GUIUtility.result = DialogResult.Cancel;
            }
            else
            {
                EdoftExpress.Utility.GUIUtility.result = DialogResult.No;
                EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
            }
        }

        private void cmbInstitute_SelectedIndexChanged(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;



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
