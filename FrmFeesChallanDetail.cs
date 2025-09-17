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
using System.Text.RegularExpressions;

namespace EdoftExpress
{
    public partial class FrmFeesChallanDetail : EdoftExpress.frmTemplateDetail
    {
        DALDataContext Context = new DALDataContext();
      
        bool valid = true;
        bool load = false;
        public FrmFeesChallanDetail()
        {
            InitializeComponent();
           
           
        }

        private void FrmFeesChallanDetail_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            btnMainBar.Text = "Fees Challan Distribution";
            BindCombo();
            chkGrid(grdFeesTypeAll);
            chkGrid(grdFeesTypeClass);
            chkGrid(grdFeesTypeSec);
            chkGrid(grdFeesTypeStd);
            chkGrid(grdSelectClass);
            chkGrid(grdSelectSection);
            chkGrid(grdSelectStudentSec);
            chkGrid(grdStudent);
            cmbClass.DisplayMember = "Class";
            cmbClass.ValueMember = "SectionId";
            cmbFrom.DisplayMember = "IssueDate";
            cmbTo.DisplayMember = "IssueDate";

            grdBalance.DataSource = Context.StudentProfiles.Where(s =>  s.Section.Class.BranchId == Convert.ToInt32(cmbBranchC.SelectedValue)).Select(s => new { s.RollNo, Class = s.Section.Class.ClassName + s.Section.SectionName, s.FirstName, s.Balance, s.StudentId }).ToList();
            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).OrderByDescending(t => t.IssueDate).Distinct().ToList();
            var result2 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
            var result3 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
            cmbFrom.DataSource = result2;
            cmbTo.DataSource = result3;
            FillGrid(result1);
            cmbClass.DataSource = Context.Sections.Where(s => s.Class.Branch.BranchId == Convert.ToInt32(cmbBranchC.SelectedValue)).Select(s => new { Class = s.Class.ClassName + s.SectionName,s.SectionId}).Distinct().ToList(); 
            grdBalance.Columns[5].Visible = false;
            cmbSearchBy.SelectedIndex = 0;
            cmbBalance.SelectedIndex =0;
            txtKey.Focus();
            load = true;
            dtpkIssueDate_ValueChanged(sender,e);
            dtpkIssueDateSec_ValueChanged(sender, e);
            dtpkIssueDateClass_ValueChanged(sender, e);
            dtpkIssueDateAll_ValueChanged(sender,e);
           
        }
        void BindCombo()
        {
            DomainContext  objContext = new DomainContext(new ManageInstitute());
            DomainContext objContext1 = new DomainContext(new ManageInstitute());
            try
            {
                IList objListInstitute = new ArrayList();
                cmbInstituteStd.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstituteStd.DisplayMember = EntityMapper.School.NAME;
                cmbInstituteSec.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstituteSec.DisplayMember = EntityMapper.School.NAME;
                cmbInstituteClass.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstituteClass.DisplayMember = EntityMapper.School.NAME;
                cmbInstituteAll.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstituteAll.DisplayMember = EntityMapper.School.NAME;
                cmbInstituteC.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstituteC.DisplayMember = EntityMapper.School.NAME;
                cmbInstituteH.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstituteH.DisplayMember = EntityMapper.School.NAME;


                cmbSessionStd.DisplayMember = EntityMapper.Session.DESCRIPTION;
                cmbSessionStd.ValueMember = EntityMapper.Session.BRANCHID;
                cmbSessionSec.DisplayMember = EntityMapper.Session.DESCRIPTION;
                cmbSessionSec.ValueMember = EntityMapper.Session.BRANCHID;
                cmbSessionClass.DisplayMember = EntityMapper.Session.DESCRIPTION;
                cmbSessionClass.ValueMember = EntityMapper.Session.BRANCHID;
                cmbSessionAll.DisplayMember = EntityMapper.Session.DESCRIPTION;
                cmbSessionAll.ValueMember = EntityMapper.Session.SESSIONID;
              
              
                cmbBranchAll.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranchAll.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranchAll.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranchClass.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranchClass.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranchH.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranchH.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranchSec.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranchSec.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranchStd.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranchStd.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranchC.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranchC.ValueMember = EntityMapper.Branch.BRANCHID;

                //cmbClassStd.DisplayMember = EntityMapper.Classes.CLASSNAME;
                //cmbClassStd.ValueMember = EntityMapper.Classes.CLASSESID;
                cmbClassSec.DisplayMember = EntityMapper.Classes.CLASSNAME;
                cmbClassSec.ValueMember = EntityMapper.Classes.CLASSESID;
                cmbClassClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                cmbClassClass.ValueMember = EntityMapper.Classes.CLASSESID;
           

                //cmbSectionStd.DisplayMember = EntityMapper.Section.SECTIONNAME;
                //cmbSectionStd.ValueMember = EntityMapper.Section.SECTIONID;
                cmbSectionSec.DisplayMember = EntityMapper.Section.SECTIONNAME;
                cmbSectionSec.ValueMember = EntityMapper.Section.SECTIONID;

                objListInstitute =objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                cmbInstituteStd.DataSource = objListInstitute;
                cmbInstituteAll.DataSource = objListInstitute;
                cmbInstituteSec.DataSource = objListInstitute;
                cmbInstituteH.DataSource = objListInstitute;
                cmbInstituteClass.DataSource = objListInstitute;
                cmbInstituteC.DataSource = objListInstitute;

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstituteStd.SelectedValue));
                cmbBranchStd.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                
               




                objContext.AddField(EntityMapper.Classes.BRANCHID,Convert.ToInt32(cmbBranchStd.SelectedValue));
                cmbClassSec.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                objContext.AddField(EntityMapper.Section.CLASSESID, Convert.ToInt32(cmbClassSec.SelectedValue));
                cmbSectionSec.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
                objContext.AddField(EntityMapper.FeesType.CLASSId, Convert.ToInt32(cmbClassSec.SelectedValue));
                grdFeesTypeSec.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID2);
                grdFeesTypeSec.Columns[1].Width = 95;
                grdFeesTypeSec.Columns[3].Visible = false;
                chkGrid(grdFeesTypeSec);


                objContext.AddField(EntityMapper.Section.CLASSESID,Convert.ToInt32(cmbClassSec.SelectedValue));
                cmbSectionSec.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
               






                objContext.AddField(EntityMapper.Session.BRANCHID, Convert.ToInt32(cmbBranchStd.SelectedValue));
                cmbSessionStd.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_BRANCHID);
               
                cmbBranchAll.DataSource = cmbBranchStd.DataSource;
                cmbBranchClass.DataSource = cmbBranchStd.DataSource;
                cmbBranchH.DataSource = cmbBranchStd.DataSource;
                cmbBranchSec.DataSource = cmbBranchStd.DataSource;
                cmbClassClass.DataSource = cmbClassSec.DataSource;
            
                cmbSessionSec.DataSource = cmbSessionStd.DataSource;
                cmbSessionAll.DataSource = cmbSessionStd.DataSource;
                cmbSessionClass.DataSource = cmbSessionStd.DataSource;
            
                cmbBranchC.DataSource = cmbBranchStd.DataSource;

               
           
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

        private void cmbInstituteStd_SelectionChangeCommitted(object sender, EventArgs e)
        {
           DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
            objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstituteStd.SelectedValue);
            cmbBranchStd.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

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

        private void cmbInstituteSec_SelectionChangeCommitted(object sender, EventArgs e)
        {
          DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstituteSec.SelectedValue);
                cmbBranchSec.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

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

        private void cmbInstituteClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstituteClass.SelectedValue);
                cmbBranchClass.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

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

  

        private void cmbClassSec_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Section.CLASSESID,Convert.ToInt32(cmbClassSec.SelectedValue));
                cmbSectionSec.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
                objContext.AddField(EntityMapper.FeesType.CLASSId,Convert.ToInt32(cmbClassSec.SelectedValue));
                grdFeesTypeSec.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE,DomainMapper.GET_FEESTYPE_BY_CLASS_ID2);
                grdFeesTypeSec.Columns[1].Width = 95;
                grdFeesTypeSec.Columns[3].Visible = false;
                chkGrid(grdFeesTypeSec);
               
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

      

        private void cmbSectionSec_SelectedValueChanged(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.StudentProfile.SECTIONID, cmbSectionSec.SelectedValue);
                grdSelectStudentSec.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_SECTIONID);
                grdSelectStudentSec.Columns[1].Width = 50;
                grdSelectStudentSec.Columns[2].Width = 50;
                grdSelectStudentSec.Columns[3].Width = 145;
                grdSelectStudentSec.Columns[5].Visible = false;
                chkGrid(grdSelectStudentSec);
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

        private void cmbClassClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Section.CLASSESID, cmbClassClass.SelectedValue);
                grdSelectSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
                grdSelectSection.Columns[1].Visible = false;
                grdSelectSection.Columns[2].ReadOnly = true;
                grdSelectSection.Columns[2].Width = 186;
                if (cmbSectionSec.Items.Count == 0)
                {
                    grdSelectStudentSec.DataSource = null;
                }
                objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClassClass.SelectedValue);
                grdFeesTypeClass.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID2);
                grdFeesTypeClass.Columns[1].Width = 95;
                grdFeesTypeClass.Columns[3].Visible = false;
                chkGrid(grdSelectSection);
                chkGrid(grdFeesTypeClass);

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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DomainContext objContext = new DomainContext(new ManageStudent());
                grdFeesTypeStd.DataSource = null;
                DALDataContext objDal = new DALDataContext();
                var result = from oD in objDal.StudentProfiles
                             join objClass in objDal.Classes on
                             oD.Section.ClassesId equals objClass.ClassesId
                             join objSection in objDal.Sections on
                             oD.SectionId equals objSection.SectionId


                             where (oD.FirstName).StartsWith(txtStudentName.Text) &&
                                   (oD.FatherName).StartsWith(txtFatherName.Text) &&
                                    oD.RollNo.ToString().StartsWith(txtRollNo.Text) &&
                                    oD.GeneralRegistrationNo.ToString().StartsWith(txtGRNo.Text) &&
                                   (oD.MotherName).StartsWith(txtMotherName.Text) &&
                                   (oD.CellNo).StartsWith(txtCellNo.Text) &&
                                   (oD.CNIC).StartsWith(txtCNIC.Text) &&
                                   (oD.PhoneNo).StartsWith(txtPhoneNo.Text) &&
                                   (objClass.ClassName).StartsWith(txtClass.Text) &&
                                    oD.Section.Class.BranchId==Convert.ToInt32(cmbBranchStd.SelectedValue)&&
                                   (objSection.SectionName).StartsWith(txtSection.Text)


                             select new { Class=objClass.ClassName,Section=objSection.SectionName,oD.RollNo, oD.FirstName, oD.FatherName,oD.Section.ClassesId,oD.StudentId };

                 grdStudent.DataSource = result;
                 grdStudent.Columns[1].Width = 50;
                 grdStudent.Columns[2].Width = 50;
                 grdStudent.Columns[3].Width = 50;
                 grdStudent.Columns[6].Visible = false;
                 grdStudent.Columns[7].Visible = false;
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grdStudent_SelectionChanged(object sender, EventArgs e)
        {
          
        }

        private void grdStudent_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //DomainContext objContext = new DomainContext(new ManageInstitute());
            //try
            //{
            //    GlobalVariabel.iStudentId =Convert.ToInt32( grdStudent[6,e.RowIndex].Value);
            //    objContext.AddField(EntityMapper.FeesType.CLASSId, Convert.ToInt32(grdStudent[5, e.RowIndex].Value));
            //    grdFeesTypeStd.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID2);
            //    if (objContext.BusinessObject.DataList.Count <= 0)
            //    {
            //        grdFeesTypeStd.DataSource = null;
            //    }
            //    else
            //    {
            //        grdFeesTypeStd.Columns[2].Width = 95;
            //        grdFeesTypeStd.Columns[4].Visible = false;
            //        chkGrid(grdFeesTypeStd);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    objContext = null;
            //}
        }

        private void cmbBranchStd_SelectedValueChanged(object sender, EventArgs e)
        {
            //DomainContext objContext = new DomainContext(new ManageInstitute());
            //try
            //{
            //    objContext.AddField(EntityMapper.Classes.BRANCHID, cmbBranchStd.SelectedValue);
            //    cmbClassStd.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    objContext = null;
            //}
        
        }

        private void cmbClassStd_SelectedValueChanged(object sender, EventArgs e)
        {
            //DomainContext objContext = new DomainContext(new ManageInstitute());
            //try
            //{
            //    objContext.AddField(EntityMapper.Section.CLASSESID, cmbClassStd.SelectedValue);
            //    cmbSectionStd.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    objContext = null;
            //}
        }

        private void cmbClassClass_SelectedValueChanged(object sender, EventArgs e)
        {
        //    DomainContext objContext = new DomainContext(new ManageInstitute());
        //    try
        //    {
        //        objContext.AddField(EntityMapper.Section.CLASSESID, cmbClassClass.SelectedValue);
        //        grdSelectSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);
        //        grdSelectSection.Columns[1].Visible = false;
        //        grdSelectSection.Columns[2].ReadOnly = true;
        //        grdSelectSection.Columns[2].Width = 186;
        //        if (cmbSectionSec.Items.Count == 0)
        //        {
        //            grdSelectStudentSec.DataSource = null;
        //        }
        //        objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClassClass.SelectedValue);
        //        grdFeesTypeClass.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID2);
        //        grdFeesTypeClass.Columns[1].Width = 95;
        //        grdFeesTypeClass.Columns[3].Visible = false;
        //        chkGrid(grdSelectSection);
        //        chkGrid(grdFeesTypeClass);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //    finally
        //    {
        //        objContext = null;
        //    }
        }

        private void cmbBranchAll_SelectedValueChanged(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Classes.BRANCHID, cmbBranchAll.SelectedValue);
                grdSelectClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                grdSelectClass.Columns[1].Visible = false;
                grdSelectClass.Columns[2].Width = 165;
                //lblAllFees.Focus();
                chkGrid(grdSelectClass);

                if (cmbBranchAll.Items.Count == 0)
                {
                    grdSelectClass.DataSource = null;
                }
                objContext.AddField(EntityMapper.FeesType.FEESTYPEID,Convert.ToInt32(cmbBranchAll.SelectedValue));
                grdFeesTypeAll.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_BRANCH_ID);
                grdFeesTypeAll.Columns[1].Width = 95;
                grdFeesTypeAll.Columns[3].Visible = false;
                chkGrid(grdSelectClass);
                chkGrid(grdFeesTypeAll);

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

        void chkGrid(DataGridView grd)
        {
            for (int iLoop = 0; iLoop < grd.RowCount; iLoop++)
            {
                grd[0, iLoop].Value = CheckState.Checked;
            
            }
        
        }

        private void tbcFeesChallan_SelectedIndexChanged(object sender, EventArgs e)
        {

            chkGrid(grdFeesTypeAll);
            chkGrid(grdFeesTypeClass);
            chkGrid(grdFeesTypeSec);
            chkGrid(grdFeesTypeStd);
             chkGrid(grdSelectClass);
            chkGrid(grdSelectSection);
            chkGrid(grdSelectStudentSec);
          //  chkGrid(grdStudent);
            if (tbcFeesChallan.SelectedIndex == 4)
            {
                cmbSearchBy.SelectedIndex = 0;
                cmbBalance.SelectedIndex = 0;
                txtKey.Focus();
            }
          
        }

        private void chkCommentsSec_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCommentsSec.Checked)
            {
                txtCommentsSec.Enabled = true;
            }
            else if (!chkCommentsSec.Checked)
            {
                txtCommentsSec.Enabled = false;
            }
        }

        private void chkComments_CheckedChanged(object sender, EventArgs e)
        {

            if (chkComments.Checked)
            {
                txtComments.Enabled = true;
            }
            else if (!chkComments.Checked)
            {
                txtComments.Enabled = false;
            }
        }

        private void chkCommentsClass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCommentsClass.Checked)
            {
                txtCommentsClass.Enabled = true;
            }
            else if (!chkCommentsClass.Checked)
            {
                txtCommentsClass.Enabled = false;
            }
        }

        private void chkCommentsAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCommentsAll.Checked)
            {
                txtCommentsAll.Enabled = true;
            }
            else if (!chkCommentsAll.Checked)
            {
                txtCommentsAll.Enabled = false;
            }
        }

        private void chkSpecialFeesAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSpecialFeesAll.Checked)
            {
                txtFeesParticullarAll.Enabled = true;
                txtActualAmountAll.Enabled = true;
     
            }
            else if (!chkSpecialFeesAll.Checked)
            {
                txtFeesParticullarAll.Enabled = false;
                txtActualAmountAll.Enabled = false;
              
            }
        }

        private void chkSpecialFeesClass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSpecialFeesClass.Checked)
            {
                txtFeesParticullarClass.Enabled = true;
                txtActualAmountClass.Enabled = true;
                txtDiscount.Enabled = true;
               
            }
            else if (!chkSpecialFeesClass.Checked)
            {
                txtFeesParticullarClass.Enabled = false;
                txtActualAmountClass.Enabled = false;
                txtDiscount.Enabled = false;
            
            }
        }

        private void chkSpecialFeesSec_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSpecialFeesSec.Checked)
            {
                txtFeesParticullarSec.Enabled = true;
                txtActualAmountSec.Enabled = true;
                txtDiscountSec.Enabled = true;
              
            }
            else if (!chkSpecialFeesSec.Checked)
            {
                txtFeesParticullarSec.Enabled = false;
                txtActualAmountSec.Enabled = false;
                txtDiscountSec.Enabled = false;
              
            }
        }

        private void chkSpecialFees_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSpecialFees.Checked)
            {
                txtFeesParticullar.Enabled = true;
                txtActualAmount.Enabled = true;
                txtDiscountAmount.Enabled = true;
             
            }
            else if (!chkSpecialFees.Checked)
            {
                txtFeesParticullar.Enabled = false;
                txtActualAmount.Enabled = false;
                txtDiscountAmount.Enabled = false;
        
            }
        }

        private void tlpbtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                DALDataContext objContext = new DALDataContext();
                var result = objContext.Branches.Where(s => s.BranchId == Convert.ToInt32(cmbBranchStd.SelectedValue)).ToList();
                GlobalVariabel.iSerial = Convert.ToInt32(result[0].Serial);
                GlobalVariabel.iBranchId = Convert.ToInt32(cmbBranchStd.SelectedValue);

                frmPrintFeeVoucher PopUp = new frmPrintFeeVoucher();
                lblInstitute.Focus();
                Utility.GUIUtility.FeesList = new ArrayList();
                Utility.GUIUtility.FeesTypeList = new ArrayList();
                GlobalVariabel.Comments = "";
                GlobalVariabel.AddFees = new V_HaqFoundationFeesVoucher();
                GlobalVariabel.AddSpecialFees = false;

                for (int iRow = 0; iRow < grdStudent.RowCount; iRow++)
                {

                    if (Convert.ToBoolean(grdStudent[0, iRow].Value))
                    {
                        Utility.GUIUtility.FeesList.Add(Convert.ToInt32(grdStudent[7, iRow].Value));
                    }
                }
                for (int iRow = 0; iRow < grdFeesTypeStd.RowCount; iRow++)
                {


                    if (Convert.ToBoolean(grdFeesTypeStd[0, iRow].Value))
                    {
                        Utility.GUIUtility.FeesTypeList.Add(Convert.ToInt32(grdFeesTypeStd[3, iRow].Value));
                    }
                }

                GlobalVariabel.IssueDate = dtpkIssueDate.Value.ToShortDateString();
                GlobalVariabel.DueDate = dtpkDueDate.Value.ToShortDateString();
                GlobalVariabel.FeesTerm = cmbSessionStd.Text;

                if (chkComments.Checked)
                {
                    GlobalVariabel.Comments = txtComments.Text;
                }

                if (chkSpecialFees.Checked)
                {
                    if (!valid) { errpFees.SetError(txtActualAmount, "Please Enter amount in number."); txtActualAmount.BackColor = Color.AliceBlue; return; }
                    GlobalVariabel.AddSpecialFees = true;
                    GlobalVariabel.AddFees.Description = txtFeesParticullar.Text;

                    GlobalVariabel.AddFees.Amount = Convert.ToDecimal(txtActualAmount.Text);
                    GlobalVariabel.AddFees.Discount = Convert.ToDecimal(txtDiscountAmount.Text);
                    // GlobalVariabel.AddFees.Balance = Convert.ToDecimal(txtLateFeesSec.Text);
                }




                PopUp.ShowDialog();
            }
            catch (Exception ex)
            { 
            
            }
        }


        private void grd_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {




            if (e.RowIndex == -1)
            {
                // fill gradient background
                Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                e.CellBounds, Color.FromArgb(220, 235, 254), Color.FromArgb(177, 211, 255),
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                gradientBrush.Dispose();

                //// paint rest of cell
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                DataGridViewPaintParts.ContentForeground);
                e.Handled = true;

            }

        }



        private void tlp_Paint(object sender, PaintEventArgs e)
        {
            Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
               e.ClipRectangle, Color.FromArgb(220, 235, 254), Color.FromArgb(177, 211, 255),
               System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(gradientBrush, e.ClipRectangle);
            gradientBrush.Dispose();
        }

        private void btnPrintFeesVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                DALDataContext objContext = new DALDataContext();
                var result = objContext.Branches.Where(s => s.BranchId == Convert.ToInt32(cmbBranchSec.SelectedValue)).ToList();
                GlobalVariabel.iSerial = Convert.ToInt32(result[0].Serial);
                GlobalVariabel.iBranchId = Convert.ToInt32(cmbBranchSec.SelectedValue);


                frmPrintFeeVoucher PopUp = new frmPrintFeeVoucher();
                lblInstituteSec.Focus();
                Utility.GUIUtility.FeesList = new ArrayList();
                Utility.GUIUtility.FeesTypeList = new ArrayList();
                GlobalVariabel.Comments = "";
                GlobalVariabel.AddFees = new V_HaqFoundationFeesVoucher();
                GlobalVariabel.AddSpecialFees = false;

                for (int iRow = 0; iRow < grdSelectStudentSec.RowCount; iRow++)
                {

                    if (Convert.ToBoolean(grdSelectStudentSec[0, iRow].Value))
                    {
                        Utility.GUIUtility.FeesList.Add(Convert.ToInt32(grdSelectStudentSec[5, iRow].Value));
                    }
                }
                for (int iRow = 0; iRow < grdFeesTypeSec.RowCount; iRow++)
                {

                    if (Convert.ToBoolean(grdFeesTypeSec[0, iRow].Value))
                    {
                        Utility.GUIUtility.FeesTypeList.Add(Convert.ToInt32(grdFeesTypeSec[3, iRow].Value));
                    }
                }

                GlobalVariabel.IssueDate = dtpkIssueDateSec.Value.ToShortDateString();
                GlobalVariabel.DueDate = dtpkDueDateSec.Value.ToShortDateString();
                GlobalVariabel.FeesTerm = cmbSessionStd.Text;

                if (chkCommentsSec.Checked)
                {
                    GlobalVariabel.Comments = txtCommentsSec.Text;
                }

                if (chkSpecialFeesSec.Checked)
                {
                    if (!valid) { errpFees.SetError(txtActualAmountSec, "Please Enter amount in number."); txtActualAmountSec.BackColor = Color.AliceBlue; return; }
                    GlobalVariabel.AddSpecialFees = true;
                    GlobalVariabel.AddFees.Description = txtFeesParticullarSec.Text;

                    GlobalVariabel.AddFees.Amount = Convert.ToDecimal(txtActualAmountSec.Text);
                    GlobalVariabel.AddFees.Discount = Convert.ToDecimal(txtDiscountSec.Text);
                    // GlobalVariabel.AddFees.Balance = Convert.ToDecimal(txtLateFeesSec.Text);
                }




                PopUp.ShowDialog();
            }
            catch (Exception ex)
            { 
            
            }
        }

        private void chkSecStd_CheckedChanged(object sender, EventArgs e)
        {

            if (chkSecStd.CheckState == CheckState.Checked)
            {
                chkGrid(grdSelectStudentSec);
            }
            else
            {
                UnchkGrid(grdSelectStudentSec);
            }
        }


        void UnchkGrid(DataGridView grd)
        {
            for (int iLoop = 0; iLoop < grd.RowCount; iLoop++)
            {
                grd[0, iLoop].Value = CheckState.Unchecked;

            }

        }

        private void chkSecStdFess_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSecStdFess.CheckState == CheckState.Checked)
            {
                chkGrid(grdFeesTypeSec);
            }
            else
            {
                UnchkGrid(grdFeesTypeSec);
            }
        }

        private void dtpkIssueDate_ValueChanged(object sender, EventArgs e)
        {
            dtpkDueDate.Value = dtpkIssueDate.Value.AddDays(10);
            
        }

        private void dtpkIssueDateSec_ValueChanged(object sender, EventArgs e)
        {
            dtpkDueDateSec.Value = dtpkIssueDateSec.Value.AddDays(10);
        }

        private void grdSelectStudentSec_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                chkSecStd.CheckState = CheckState.Indeterminate;
            }
        }

        private void grdFeesTypeSec_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                chkSecStdFess.CheckState = CheckState.Indeterminate;
            }
        }

        private void txtActualAmountSec_Validating(object sender, CancelEventArgs e)
        {
            TextBox txtTepm = (TextBox)sender;

            Regex regex = new Regex("^[0-9]+$");

            if (!regex.IsMatch(txtTepm.Text))
            {
                errpFees.SetError(txtTepm, "Please Enter Amount in Number");
                txtTepm.BackColor = Color.AliceBlue;
                valid = false;
            }
          
            else
            {
                errpFees.SetError(txtTepm, "");
                txtTepm.BackColor = Color.White;
                valid = true;
            }
           


        }

        private void btnPrintClassFeesVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                DALDataContext objContext = new DALDataContext();
                var result1 = objContext.Branches.Where(s => s.BranchId == Convert.ToInt32(cmbBranchClass.SelectedValue)).ToList();
                GlobalVariabel.iSerial = Convert.ToInt32(result1[0].Serial);
                GlobalVariabel.iBranchId = Convert.ToInt32(cmbBranchClass.SelectedValue);
                frmPrintFeeVoucher PopUp = new frmPrintFeeVoucher();
                lblInstituteClass.Focus();
                Utility.GUIUtility.FeesList = new ArrayList();
                Utility.GUIUtility.FeesTypeList = new ArrayList();
                GlobalVariabel.Comments = "";
                GlobalVariabel.AddFees = new V_HaqFoundationFeesVoucher();
                GlobalVariabel.AddSpecialFees = false;

                for (int iRow = 0; iRow < grdSelectSection.RowCount; iRow++)
                {

                    if (Convert.ToBoolean(grdSelectSection[0, iRow].Value))
                    {
                        var result = objContext.StudentProfiles.Where(s => s.SectionId == Convert.ToInt32(grdSelectSection[1, iRow].Value)).ToList();
                        for (int iCount = 0; iCount < result.Count; iCount++)
                        {
                            Utility.GUIUtility.FeesList.Add(Convert.ToInt32(result[iCount].StudentId));

                        }


                    }
                }
                for (int iRow = 0; iRow < grdFeesTypeClass.RowCount; iRow++)
                {

                    if (Convert.ToBoolean(grdFeesTypeClass[0, iRow].Value))
                    {
                        Utility.GUIUtility.FeesTypeList.Add(Convert.ToInt32(grdFeesTypeClass[3, iRow].Value));
                    }
                }

                GlobalVariabel.IssueDate = dtpkIssueDateClass.Value.ToShortDateString();
                GlobalVariabel.DueDate = dtpkDueDateClass.Value.ToShortDateString();
                GlobalVariabel.FeesTerm = cmbSessionClass.Text;

                if (chkCommentsClass.Checked)
                {
                    GlobalVariabel.Comments = txtCommentsClass.Text;
                }

                if (chkSpecialFeesClass.Checked)
                {
                    if (!valid) { errpFees.SetError(txtActualAmountClass, "Please Enter amount in number."); txtActualAmountClass.BackColor = Color.AliceBlue; return; }
                    GlobalVariabel.AddSpecialFees = true;
                    GlobalVariabel.AddFees.Description = txtFeesParticullarClass.Text;

                    GlobalVariabel.AddFees.Amount = Convert.ToDecimal(txtActualAmountClass.Text);
                    GlobalVariabel.AddFees.Discount = Convert.ToDecimal(txtDiscount.Text);
                    // GlobalVariabel.AddFees.Balance = Convert.ToDecimal(txtLateFeesSec.Text);
                }




                PopUp.ShowDialog();

            }
            catch (Exception ex)
            { 
            
            }


        }

        private void chkSelectSec_CheckedChanged(object sender, EventArgs e)
        {

            if (chkSelectSec.CheckState == CheckState.Checked)
            {
                chkGrid(grdSelectSection);
            }
            else
            {
                UnchkGrid(grdSelectSection);
            }
        }

        private void grdSelectSection_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                chkSelectSec.CheckState = CheckState.Indeterminate;
            }
        }

        private void chkSelectSecFeesType_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectSecFeesType.CheckState == CheckState.Checked)
            {
                chkGrid(grdFeesTypeClass);
            }
            else
            {
                UnchkGrid(grdFeesTypeClass);
            }
        }

        private void grdFeesTypeClass_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                chkSelectSecFeesType.CheckState = CheckState.Indeterminate;
            }
        }

       

        private void grdSelectClass_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                chkSelectAllClass.CheckState = CheckState.Indeterminate;
            }
        }

        private void chkSelectAllClass_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectAllClass.CheckState == CheckState.Checked)
            {
                chkGrid(grdSelectClass);
            }
            else
            {
                UnchkGrid(grdSelectClass);
            }
        }

        private void chkSelectFeesType_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectFeesType.CheckState == CheckState.Checked)
            {
                chkGrid(grdFeesTypeAll);
            }
            else
            {
                UnchkGrid(grdFeesTypeAll);
            }
        }

        private void grdFeesTypeAll_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                chkSelectFeesType.CheckState = CheckState.Indeterminate;
            }
        }

        private void btnPrintAllFeesVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                DALDataContext objContext = new DALDataContext();
                var result1 = objContext.Branches.Where(s => s.BranchId == Convert.ToInt32(cmbBranchAll.SelectedValue)).ToList();
                GlobalVariabel.iSerial = Convert.ToInt32(result1[0].Serial);
                GlobalVariabel.iBranchId = Convert.ToInt32(cmbBranchAll.SelectedValue);
                frmPrintFeeVoucher PopUp = new frmPrintFeeVoucher();
                lblInstituteA.Focus();
                Utility.GUIUtility.FeesList = new ArrayList();
                Utility.GUIUtility.FeesTypeList = new ArrayList();
                GlobalVariabel.Comments = "";
                GlobalVariabel.AddFees = new V_HaqFoundationFeesVoucher();
                GlobalVariabel.AddSpecialFees = false;

                for (int iRow = 0; iRow < grdSelectClass.RowCount; iRow++)
                {

                    if (Convert.ToBoolean(grdSelectClass[0, iRow].Value))
                    {
                        var result = objContext.StudentProfiles.Where(s => s.Section.ClassesId == Convert.ToInt32(grdSelectClass[1, iRow].Value)).ToList();
                        for (int iCount = 0; iCount < result.Count; iCount++)
                        {
                            Utility.GUIUtility.FeesList.Add(Convert.ToInt32(result[iCount].StudentId));

                        }


                    }
                }
                for (int iRow = 0; iRow < grdFeesTypeAll.RowCount; iRow++)
                {

                    if (Convert.ToBoolean(grdFeesTypeAll[0, iRow].Value))
                    {
                        Utility.GUIUtility.FeesTypeList.Add(Convert.ToInt32(grdFeesTypeAll[3, iRow].Value));
                    }
                }

                GlobalVariabel.IssueDate = dtpkIssueDateAll.Value.ToShortDateString();
                GlobalVariabel.DueDate = dtpkDueDateAll.Value.ToShortDateString();
                GlobalVariabel.FeesTerm = cmbSessionAll.Text;

                if (chkCommentsAll.Checked)
                {
                    GlobalVariabel.Comments = txtCommentsAll.Text;
                }

                if (chkSpecialFeesAll.Checked)
                {
                    // if (!valid) { errpFees.SetError(txtActualAmountClass, "Please Enter amount in number."); txtActualAmountClass.BackColor = Color.AliceBlue; return; }
                    GlobalVariabel.AddSpecialFees = true;
                    GlobalVariabel.AddFees.Description = txtFeesParticullarAll.Text;

                    GlobalVariabel.AddFees.Amount = Convert.ToDecimal(txtActualAmountAll.Text);
                    GlobalVariabel.AddFees.Discount = Convert.ToDecimal(txtDiscountAll.Text);

                }




                PopUp.ShowDialog();
            }
            catch (Exception ex)
            { 
            
            }
        }

        private void chkSelectStdFeesType_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectStdFeesType.CheckState == CheckState.Checked)
            {
                chkGrid(grdFeesTypeStd);
            }
            else
            {
                UnchkGrid(grdFeesTypeStd);
            }
        }

        private void grdFeesTypeStd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                chkSelectStdFeesType.CheckState = CheckState.Indeterminate;
            }
        }

        private void grdStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.ColumnIndex == 0)
            {
                UnchkGrid(grdStudent);


                DomainContext objContext = new DomainContext(new ManageInstitute());
                try
                {
                    //GlobalVariabel.iStudentId = Convert.ToInt32(grdStudent[7, e.RowIndex].Value);
                    objContext.AddField(EntityMapper.FeesType.CLASSId, Convert.ToInt32(grdStudent[6, e.RowIndex].Value));
                    grdFeesTypeStd.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID2);
                    if (objContext.BusinessObject.DataList.Count <= 0)
                    {
                        grdFeesTypeStd.DataSource = null;
                    }
                    else
                    {
                        grdFeesTypeStd.Columns[2].Width = 95;
                        grdFeesTypeStd.Columns[3].Visible = false;
                        chkGrid(grdFeesTypeStd);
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


        }

        private void dtpkIssueDateAll_ValueChanged(object sender, EventArgs e)
        {
            dtpkDueDateAll.Value = dtpkIssueDateAll.Value.AddDays(10);
        }

        private void dtpkIssueDateClass_ValueChanged(object sender, EventArgs e)
        {
            dtpkDueDateClass.Value = dtpkIssueDateClass.Value.AddDays(10);
        }

        private void btnMainBar_Click(object sender, EventArgs e)
        {

        }

        private void btnSearchKey_Click(object sender, EventArgs e)
        {
            try
            {
                switch (cmbSearchBy.Text)
                {
                    case "Class":
                        {
                            grdBalance.DataSource = Context.StudentProfiles.Where(s => s.Section.Class.ClassName == txtKey.Text && s.Section.Class.BranchId == Convert.ToInt32(cmbBranchC.SelectedValue)).Select(s => new { s.RollNo, Class = s.Section.Class.ClassName + s.Section.SectionName, s.FirstName, s.Balance,s.StudentId }).ToList();
                            break;
                        }
                    case "RollNo":
                        {
                            grdBalance.DataSource = Context.StudentProfiles.Where(s => s.RollNo == Convert.ToInt32(txtKey.Text) && s.Section.Class.BranchId == Convert.ToInt32(cmbBranchC.SelectedValue)).Select(s => new { s.RollNo, Class = s.Section.Class.ClassName + s.Section.SectionName, s.FirstName, s.Balance, s.StudentId }).ToList();
                            break;
                        }
                    case "First Name":
                        {
                            grdBalance.DataSource = Context.StudentProfiles.Where(s => s.FirstName.StartsWith(Convert.ToString(txtKey.Text)) && s.Section.Class.BranchId == Convert.ToInt32(cmbBranchC.SelectedValue)).Select(s => new { s.RollNo, Class = s.Section.Class.ClassName + s.Section.SectionName, s.FirstName, s.Balance, s.StudentId}).ToList();
                            break;
                        }


                }

                //  grdBalance.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_BALANCE);

            }

            catch (Exception ex)
            { 
            
            }
        }


        private void btnFilter_Click(object sender, EventArgs e)
        {
    
            grdBalance.DataSource = Context.StudentProfiles.Where(s => s.Balance > Convert.ToDecimal(cmbBalance.Text) && s.Section.Class.BranchId == Convert.ToInt32(cmbBranchC.SelectedValue)).Select(s => new { s.RollNo, Class = s.Section.Class.ClassName + s.Section.SectionName, s.FirstName, s.Balance,s.StudentId }).ToList();
            grdBalance.Columns[5].Visible = false;
        }

        private void btnPrintClearance_Click(object sender, EventArgs e)
        {
            Utility.GUIUtility.FeesList = new ArrayList();
            frmPrinFeesClearnceM objForm = new frmPrinFeesClearnceM();
            lblOutstanding.Focus();
            for (int iRow = 0; iRow < grdBalance.RowCount; iRow++)
            {

                if (Convert.ToBoolean(grdBalance[0, iRow].Value))
                {
                    Utility.GUIUtility.FeesList.Add(Convert.ToInt32(grdBalance[5, iRow].Value));
                }
            }

            objForm.ShowDialog();




        }



        void FillGrid(IList<FeesVoucherSerial> result)
        {
            try
            {
                grdRecieptList.DataSource = null;
                grdRecieptList.Rows.Clear();

                for (int iRow = 0; iRow < result.Count; iRow++)
                {
                    grdRecieptList.Rows.Add();
                    grdRecieptList[0, iRow].Value = result[iRow].StudentProfile.Section.Class.ClassName;
                    grdRecieptList[1, iRow].Value = result[iRow].StudentProfile.Section.SectionName;
                    grdRecieptList[2, iRow].Value = result[iRow].Serial;
                    grdRecieptList[3, iRow].Value = result[iRow].IssueDate;
                    grdRecieptList[4, iRow].Value = result[iRow].StudentProfile.FirstName;
                    grdRecieptList[5, iRow].Value = result[iRow].StudentProfile.FatherName;
                    grdRecieptList[6, iRow].Value = result[iRow].StudentProfile.RollNo;

                    var total = Context.FeesVouchers.Where(s => s.Serial == Convert.ToInt32(result[iRow].Serial)).ToList();
                    grdRecieptList[7, iRow].Value = total[0].TotalAmount;

                }
            }
            catch (Exception ex)
            {

               
            }

        }

        private void chkClassSec_CheckStateChanged(object sender, EventArgs e)
        {

            if (chkClassSec.CheckState == CheckState.Checked)
            {
                cmbClass.Enabled = true;
                cmbClass_SelectionChangeCommitted(sender, e);
            }
            if (chkClassSec.CheckState == CheckState.Unchecked)
            {
                cmbClass.Enabled = false;
                cmbClass_SelectionChangeCommitted(sender, e);
            }

        }

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (load)
                {
                    if (chkDate.CheckState == CheckState.Unchecked)
                    {
                        grdRecieptList.Rows.Clear();
                        if (cmbClass.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Distinct().ToList();
                          
                            FillGrid(result1);
                        }
                        else if (!cmbClass.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Distinct().ToList();
                          
                            FillGrid(result1);
                        }
                    }


                    else if (chkDate.CheckState == CheckState.Checked)
                    {
                        grdRecieptList.Rows.Clear();
                        if (cmbClass.Enabled)
                        {

                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text) && s.IssueDate <= Convert.ToDateTime(cmbTo.Text))).Distinct().ToList();
                          
                            FillGrid(result1);

                        }

                        else if (!cmbClass.Enabled)
                        {

                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text) && s.IssueDate <= Convert.ToDateTime(cmbTo.Text))).Distinct().ToList();
                          
                            FillGrid(result1);

                        }
                    }




                }
            }
            catch (Exception ex)
            {



            }
        }

        private void chkDate_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkDate.CheckState == CheckState.Checked)
            {
                cmbTo.Enabled = true;
                cmbFrom.Enabled = true;
                cmbFrom_SelectionChangeCommitted(sender, e);

            }
            if (chkDate.CheckState == CheckState.Unchecked)
            {
                cmbTo.Enabled = false;
                cmbFrom.Enabled = false;
                cmbFrom_SelectionChangeCommitted(sender, e);
            }
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbFrom_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (load)
                {
                    if (chkClassSec.CheckState == CheckState.Unchecked)
                    {
                        grdRecieptList.Rows.Clear();

                        if (cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text) && s.IssueDate <= Convert.ToDateTime(cmbTo.Text)) ).Distinct().ToList();
                         
                            FillGrid(result1);
                        }
                        else if (!cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) ).Distinct().ToList();
                          
                            FillGrid(result1);
                        }

                    }


                    else if (chkClassSec.CheckState == CheckState.Checked)
                    {
                        grdRecieptList.Rows.Clear();

                        if (cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && (s.IssueDate >= Convert.ToDateTime(cmbFrom.Text) && s.IssueDate <= Convert.ToDateTime(cmbTo.Text)) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Distinct().ToList();
                         
                            FillGrid(result1);

                        }

                        else if (!cmbFrom.Enabled)
                        {
                            var result1 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue) && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue)  && s.StudentProfile.SectionId == Convert.ToInt32(cmbClass.SelectedValue)).Distinct().ToList();
                         
                            FillGrid(result1);
                        }
                    }




                }
            }
            catch (Exception ex)
            {



            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            IList<FeesVoucherSerial> list;
            list = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).OrderByDescending(t => t.IssueDate).Distinct().ToList();
            var result2 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
            var result3 = Context.FeesVoucherSerials.Where(s => s.BranchId == Convert.ToInt32(cmbBranchH.SelectedValue)).Select(q => new { q.IssueDate }).Distinct().OrderByDescending(t => t.IssueDate).ToList();
            cmbFrom.DataSource = list.Select(s =>  s.IssueDate ).Distinct().ToList();                            
            cmbTo.DataSource = result3;
            chkClassSec.CheckState = CheckState.Unchecked;
            chkDate.CheckState = CheckState.Unchecked;
            FillGrid(list);
        }

        private void cmbInstituteC_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstituteC.SelectedValue));
                cmbBranchC.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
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
