using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Data.Linq;
using System.Windows.Forms;
using DomainLayer;
using Utility;
using DataLayer;

namespace EdoftExpress
{
    public partial class frmManageStdDailyAttendanceGrid : Form
    {
        DomainContext objContext = new DomainContext(new ManageInstitute());
        public frmManageStdDailyAttendanceGrid()
        {
            InitializeComponent();
        }

        private void frmManageStdDailyAttendanceGrid_Load(object sender, EventArgs e)
        {
            try
            {
                MainWindow objForm1 = (MainWindow)this.ParentForm;
                objForm1.spltPanelUpper.Panel1Collapsed = true;
                objForm1.spltPanelMiddle.Panel2Collapsed = true;
                objForm1.penSubtask.Visible = false;
                btnMainBar.Text = "Student Attendance";
                this.WindowState = FormWindowState.Maximized;
                BindCombo();
                BindGrid();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            
            }
           
        }

        void BindCombo()
        {
          

            try
            {

                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbClass.DisplayMember ="ClassSection";
                cmbClass.ValueMember = EntityMapper.Section.SECTIONID;



                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL,DomainMapper.GET_SCHOOLS_SORT);
                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                objContext.AddField(EntityMapper.StudentProfile.SECTIONID,Convert.ToInt32(cmbBranch.SelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BRANCHID);
            }
            catch (Exception ex)
            {
            }
            finally
            { 
            
            }

        
        
        }

        void BindGrid()
        {

            try
            {
                grdMain.Rows.Clear();
                lblRecord.Text = "";
                DALDataContext context = new DALDataContext();
                var result = context.MasterStudentAttendances.Where(s => s.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && s.Date == dtpkDate.Value.Date).Select(t => new { t.DailyAttendanceId }).ToList();
                if (result.Count == 0)
                {
                    objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(cmbClass.SelectedValue));
                    objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_SECTION);


                    for (int iCount = 0; iCount < objContext.BusinessObject.DataList.Count; iCount++)
                    {
                        grdMain.Rows.Add(objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().StudentId,
                                         objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().RollNo,
                                         objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().FirstName + " " + objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().LastName,
                                         objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().FatherName,CheckState.Checked , ""
                                         );

                    }

                    lblRecord.Text = "*New Attendance";

                }
                else
                {

                    objContext.AddField(EntityMapper.StudentDailyAttendance.DailyAttendanceId, Convert.ToInt32(cmbClass.SelectedValue)); //sectionid
                    objContext.AddField(EntityMapper.StudentDailyAttendance.ATTENDANCEDATE, dtpkDate.Value.Date);
                    objContext.Load(EntityMapper.Entities.STUDENTDAILYATTENDANCE, DomainMapper.GET_STUDENTDAILYATTENDANCE_BY_SECDATE);
                    Hashtable objHash;

                    for (int iCount = 0; iCount < objContext.BusinessObject.DataList.Count; iCount++)
                    {
                        objHash = new Hashtable();
                        objHash = objContext.BusinessObject.DataList[iCount].ConvertHashTable();

                        grdMain.Rows.Add(objHash["StudentId"],
                                         objHash["RollNo"],
                                         objHash["Student"],
                                         objHash["Father"],
                                         objHash["Status"],
                                         objHash["Remarks"]);

                    }

                    lblRecord.Text = "Previous Attendance";
                }

              
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        
        }

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
        
            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BRANCHID);
                BindGrid();
            }
            catch (Exception ex)
            {
            }
            finally
            {

            }

        }

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {
          
            try
            {

                objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BRANCHID);
                BindGrid();
            }
            catch (Exception ex)
            {
            }
            finally
            {

            }


        }

      
       

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void grdMain_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                lblSchool.Focus();
                DALDataContext context = new DALDataContext();
                MasterStudentAttendance obj = new MasterStudentAttendance();
                var result = context.MasterStudentAttendances.Where(t => t.SectionId == Convert.ToInt32(cmbClass.SelectedValue) && t.Date == dtpkDate.Value.Date).Select(r => new { r.DailyAttendanceId, r.Date, r.SectionId }).ToList();
               
                if (result.Count > 0)

                {
                    obj.DailyAttendanceId = result[0].DailyAttendanceId;
                    obj.Date = result[0].Date;
                    obj.SectionId = result[0].SectionId;

                    context.MasterStudentAttendances.Attach(obj);
                    context.MasterStudentAttendances.DeleteOnSubmit(obj);
                    context.SubmitChanges();
                }

                obj = new MasterStudentAttendance();
                obj.Date = dtpkDate.Value.Date;
                obj.SectionId = Convert.ToInt32(cmbClass.SelectedValue);


                StudentDailyAttendance objStd;




                for (int iRow = 0; iRow < grdMain.RowCount; iRow++)
                {
                    objStd = new StudentDailyAttendance();
                    objStd.Active = true;
                    objStd.AttendanceDate = dtpkDate.Value.Date;
                    objStd.CreatedBY = "Anonymous";
                    objStd.CreatedOn = DateTime.Today;
                    objStd.ModifiedBy = "Anonymous";
                    objStd.ModifiedOn = DateTime.Today;
                    objStd.Remarks = Convert.ToString(grdMain[5, iRow].Value);
                    objStd.Status = Convert.ToString(grdMain[4, iRow].Value);
                    objStd.StudentId = Convert.ToInt32(grdMain[0, iRow].Value);
                    obj.StudentDailyAttendances.Add(objStd);
                    context.MasterStudentAttendances.InsertOnSubmit(obj);

                  
                }
                context.SubmitChanges();
                if (result.Count > 0)
                {
                    MessageBox.Show("Record updated successfully.");
                }
                else
                {
                    MessageBox.Show("Record saved successfully.");
                }
                lblRecord.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }




        }
        private void dtpkDate_ValueChanged(object sender, EventArgs e)
        {

            BindGrid();
        }

        private void grdMain_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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

     
        

    }
}
