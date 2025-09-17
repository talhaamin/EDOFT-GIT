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
    public partial class frmStudentFeesDiscount : EdoftExpress.frmTemplateDetail
    {
        int iRow;
        public frmStudentFeesDiscount()
        {
            InitializeComponent();
        }

        private void frmStudentFeesDiscount_Load(object sender, EventArgs e)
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

                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                
                cmbClass.DisplayMember = "ClassSection";
                cmbClass.ValueMember = EntityMapper.Section.SECTIONID;
               
                cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;



                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

               
                objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BRANCHID);

                //objContext.AddField(EntityMapper.FeesType.b.BRANCHID, cmbBranchStd.SelectedValue);
                // cmbClassSec.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            try
            {
                DomainContext objContext = new DomainContext(new ManageStudent());
              //  grdFeesTypeStd.DataSource = null;
                DALDataContext objDal = new DALDataContext();
                var result =( from oD in objDal.StudentProfiles
                             join objClass in objDal.Classes on
                             oD.Section.Class.ClassesId equals objClass.ClassesId
                             join objSection in objDal.Sections on
                             oD.SectionId equals objSection.SectionId


                             where 
                                    oD.RollNo.ToString().StartsWith(txtRollNo.Text) &&
                                    oD.GeneralRegistrationNo.ToString().StartsWith(txtGRNo.Text) &&
                                    oD.Section.SectionId== Convert.ToInt32(cmbClass.SelectedValue) 
                                   
                             select new { Class = objClass.ClassName+objSection.SectionName, oD.RollNo, oD.FirstName, oD.FatherName, oD.Section.ClassesId ,oD.StudentId}).ToList();

                grdStudent.Rows.Clear();
                for (int iCount = 0; iCount < result.Count; iCount++)
                {
                    grdStudent.Rows.Add("Remove",result[iCount].Class,result[iCount].RollNo,result[iCount].FirstName,result[iCount].FatherName,result[iCount].ClassesId,result[iCount].StudentId);
                
                
                }


                   // grdStudent.DataSource = result;
                //grdStudent.Columns[0].Width = 50;
                //grdStudent.Columns[1].Width = 50;
                //grdStudent.Columns[2].Width = 50;
                //grdStudent.Columns[5].Visible = false;
                if (grdStudent.Rows.Count > 0)
                {
                    btnAddFeesType.Enabled = true;
                }
                else
                {
                    btnAddFeesType.Enabled = false;
                    cmbFeesType.DataSource = null;
                    txtActualFees.Text = "";
                    txtDiscount.Text = "";
                    txtDiscount.Enabled = false;
                    btnAddDiscount.Enabled = false;
                }

                grdStudent.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grdStudent_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DomainContext objContext = new DomainContext(new ManageFees());
                cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
                objContext.AddField(EntityMapper.FeesType.CLASSId,Convert.ToInt32(grdStudent[5,e.RowIndex].Value));
                cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);
                btnAddFeesType.Enabled = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cmbFeesType_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if ((cmbFeesType.Items.Count > 0 && Convert.ToInt32(cmbFeesType.SelectedValue) != -1) && cmbFeesType.SelectedValue !=null)
                {
                    DomainContext objContext = new DomainContext(new ManageFees());
                    objContext.AddField(EntityMapper.FeesType.FEESTYPEID, Convert.ToInt32(cmbFeesType.SelectedValue));
                    objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_ID);

                    txtActualFees.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertFeesType().Amount);
                    txtDiscount.Enabled = true;
                    btnAddDiscount.Enabled = true;
                }
                else
                {
                    txtActualFees.Text = "";
                    txtDiscount.Enabled = false;
                    btnAddDiscount.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddDiscount_Click(object sender, EventArgs e)
        {
            try
            {
                if (btnAddDiscount.Text == "Add")
                {
                    for (int iLoop = 0; iLoop < grdFeesDiscount.Rows.Count; iLoop++)
                    {
                        if (Convert.ToString(grdFeesDiscount[2, iLoop].Value).Equals(cmbFeesType.Text))
                        {
                            grdFeesDiscount.Rows[iLoop].Selected = true;
                            return;
                        }
                    }
                    grdFeesDiscount.Rows.Add("Edit", "Delete", cmbFeesType.Text, txtActualFees.Text, txtDiscount.Text, txtPayableFees.Text,cmbFeesType.SelectedValue.ToString());
                }
                else if (btnAddDiscount.Text == "Edit")
                {

                    grdFeesDiscount[4, iRow].Value = txtDiscount.Text;
                    grdFeesDiscount[5, iRow].Value = txtPayableFees.Text;
                    btnAddDiscount.Text = "Add";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grdFeesDiscount_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    btnAddDiscount.Text = "Edit";
                    cmbFeesType.SelectedText = Convert.ToString(grdFeesDiscount[2, e.RowIndex].Value);
                    txtActualFees.Text = Convert.ToString(grdFeesDiscount[3, e.RowIndex].Value);
                    txtDiscount.Text = Convert.ToString(grdFeesDiscount[4, e.RowIndex].Value);
                    txtPayableFees.Text = Convert.ToString(grdFeesDiscount[5, e.RowIndex].Value);
                    iRow = e.RowIndex;
                }

                else if (e.ColumnIndex == 1)
                {
                    grdFeesDiscount.Rows.RemoveAt(e.RowIndex);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtPayableFees.Text = Convert.ToString((Convert.ToDecimal(txtActualFees.Text) - Convert.ToDecimal(txtDiscount.Text)));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void grdStudent_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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

     

        private void grdStudent_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext();
            try
            {
                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);


                objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BRANCHID);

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

        private void grdStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                grdStudent.Rows.RemoveAt(e.RowIndex);
            
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {  DomainContext objContext = new DomainContext(new ManageStudent());

            try
            {
              
                lblStudent.Focus();
                for (int iCount = 0; iCount < grdStudent.RowCount; iCount++)
                {

                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(grdStudent[6, iCount].Value));
                    objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.DELETE_FEESACCOUNT_BY_STUDENTID);



                    for (int iLoop = 0; iLoop < grdFeesDiscount.RowCount; iLoop++)
                    {


                        objContext.AddField(EntityMapper.FeesAccount.FEESTYPEID, Convert.ToInt32(grdFeesDiscount[6, iLoop].Value));
                        objContext.AddField(EntityMapper.FeesAccount.DISCOUNT, Convert.ToDecimal(grdFeesDiscount[4, iLoop].Value));
                        objContext.AddField(EntityMapper.FeesAccount.ACTIVE, true);
                        objContext.AddField(EntityMapper.FeesAccount.CREATEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.FeesAccount.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.FeesAccount.MODIFIEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.FeesAccount.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.FeesAccount.STUDENTID, Convert.ToInt32(grdStudent[6, iCount].Value));
                        objContext.AddRecord(EntityMapper.Entities.FEESACCOUNT);
                        objContext.Submit();
                        objContext.Insert(UseTransaction.NO);
                    }
                }


                MessageBox.Show("Record successfully saved.");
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

        private void grdFeesDiscount_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    grdFeesDiscount[4, e.RowIndex].ReadOnly = false;
                }
                if (e.ColumnIndex == 1)
                {
                    grdFeesDiscount.Rows.RemoveAt(e.RowIndex);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       


    }
}