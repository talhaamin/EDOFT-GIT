using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;
using System.Collections;
using Microsoft.Reporting.WinForms;

namespace EdoftExpress
{
    public partial class frmPopupReportsInstitute : Form
    {
        bool Allowed = false;
        bool Allowed1 = false;

        public frmPopupReportsInstitute()
        {
            InitializeComponent();
        }
           
        private void frmPopupReports_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            DomainContext objContext1 = new DomainContext(new ManageFees());

            try
            {
                if ((EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Branch") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Department") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Class" || EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Fee Collection" || EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Outstanding List" || EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Student,List" || EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Employee,List") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,FeeCollection"))
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                    cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                    Allowed = true;
                    cmbInstitute_SelectedIndexChanged(sender, e);
                }

                cmbInstitute.Visible = true;

                if ((Utility.GUIUtility.TypeReportPopup == "Institute,Class") && (Utility.GUIUtility.TypeReportPopup == "Institute,Department"))
                { lblBranch.Visible = true; cmbBranch.Visible = true; }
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
                    
        private void cmbInstitute_SelectedIndexChanged(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                if (Allowed)
                {
                    if ( (EdoftExpress.Utility.GUIUtility.TypeReportPopup != "Institute,Branch") && cmbInstitute.Items.Count > 0 )
                    {
                        objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                        cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID_BIND);
                        cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                        cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                        Allowed1 = true;
                        cmbBranch_SelectedIndexChanged(sender, e);
                    }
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

        private void Show_Click(object sender, EventArgs e)
        {
            Utility.GUIUtility.ReportPopupReturn = cmbInstitute.SelectedValue.ToString()+ "," + cmbInstitute.Text;
            if ( (Utility.GUIUtility.TypeReportPopup == "Institute,Class") || (Utility.GUIUtility.TypeReportPopup == "Institute,Department") )
                Utility.GUIUtility.ReportPopupReturn += "," + cmbBranch.SelectedValue;
            this.Close();
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            DomainContext objContext1 = new DomainContext(new ManageFees());
            if (Allowed1)
            {
                if (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Fee Collection" && cmbBranch.Items.Count > 0)
                {
                    if (cmbBranch.Text == "All")
                    {
                        objContext1.AddField(EntityMapper.FeesType.FEESTYPEID, Convert.ToInt32(cmbInstitute.SelectedValue));
                        cmbFeesType.DataSource = objContext1.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_SCHOOL_ID);
                        cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                        cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;

                    }
                    else
                    {
                        objContext1.AddField(EntityMapper.FeesType.FEESTYPEID,Convert.ToInt32( cmbInstitute.SelectedValue));
                        cmbFeesType.DataSource = objContext1.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPES_BIND);
                        cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                        cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
                    }
                }
            }
        }
    }
}