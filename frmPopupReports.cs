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
    public partial class frmPopupReports : Form
    {
        public frmPopupReports()
        {
            InitializeComponent();
        }
           
        private void frmPopupReports_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            { 
                if ( (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Branch") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Department") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Class") )
                {
                    cmbInstitute1.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS);
                    cmbInstitute1.DisplayMember = EntityMapper.School.NAME;
                    cmbInstitute1.ValueMember = EntityMapper.School.SCHOOLID;
                }

                if ((EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Department") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Class"))
                {
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute1.SelectedValue);
                    cmbInstitute2.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID_BIND);                    
                    cmbInstitute2.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbInstitute2.ValueMember = EntityMapper.Branch.BRANCHID;
                }
                penInstitute.Show();

                if (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Branch") cmbInstitute1.Visible = true;

                if ( (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Department") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Class") ) 
                        { cmbInstitute1.Visible = true; cmbInstitute2.Visible = true; }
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
                    
        private void cmbInstitute1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                if ( (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Department") || (EdoftExpress.Utility.GUIUtility.TypeReportPopup == "Institute,Class") )
                {
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute1.SelectedValue);
                    cmbInstitute2.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID_BIND);
                    cmbInstitute2.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbInstitute2.ValueMember = EntityMapper.Branch.BRANCHID;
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
            if ( (Utility.GUIUtility.TypeReportPopup == "Institute,Branch") || (Utility.GUIUtility.TypeReportPopup == "Institute,Department") || (Utility.GUIUtility.TypeReportPopup == "Institute,Class") )
                Utility.GUIUtility.ReportPopupReturn = cmbInstitute1.SelectedValue.ToString();
            if ((Utility.GUIUtility.TypeReportPopup == "Institute,Department") || (Utility.GUIUtility.TypeReportPopup == "Institute,Class"))
                Utility.GUIUtility.ReportPopupReturn = Utility.GUIUtility.ReportPopupReturn + "," + cmbInstitute2.SelectedValue;
            this.Close();
        }
    }
}