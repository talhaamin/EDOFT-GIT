using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Data.SqlClient;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;
using Microsoft.Reporting.WinForms;
using System.Configuration;
using System.Drawing.Imaging;
using System.Data.OleDb;
using System.IO;
namespace EdoftExpress
{

    public partial class frmMainTimetable : Form
    {
        string strEntityName = string.Empty;
        string htmlBody = string.Empty;
        StringBuilder sb;
        int iGridRowIndex;
        protected Form _Parent;
        protected string _FormName;
        DateTime dtpkFrom = new DateTime();
        DateTime dtpkTo = new DateTime();

        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        bool Generate = true;
        bool ConstrainPass = true;
        private List<Timetable> objList;
        private List<Timetable> objListTemp1;
        private List<Timetable> objListTemp2;
        private List<SubjectGroup> objListSubjectGroup;
        private List<Timetable> objListMaster;
        private string[] row = new string[100];
        private int id = -1;
        object ctrl = new object();



        private class Timetable
        {
            public string Day;
            public string Period;
            public string Class;
            public string Section;
            public string Teacher;
            public string Subject;
            public bool DoublePeriod;
            public string MaxOcc;
            public int MaxTeacherOcc;
            public int MaxSubjectOcc;
            public string ShortName;
            public int Id;


            public int TimetableSetupId;
            public int SectionTimingId;
            public int SubjectTimingId;
            public int TeacherTimingId;
            public int RoomTimingId;
            public int SubjectRelationId;




        }

        private class SubjectGroup
        {
            public string Subject;
            public string Class;
            public int QNo;
            public int GroupId;

        }



        public frmMainTimetable()
        {

            InitializeComponent();
        }



        private void grdFromSchool_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            grdToSchool.Rows[e.RowIndex].ReadOnly = false;


            for (int iLoop = 1; iLoop < grdFromSchool.Columns.Count; iLoop++)
            {
                grdFromSchool[iLoop, e.RowIndex].Value = false;
                grdToSchool[iLoop, e.RowIndex].Style.BackColor = System.Drawing.SystemColors.InactiveCaptionText;

                if (Convert.ToString(grdToSchool.Columns[iLoop].Name) == "Recess")
                {
                    grdToSchool[iLoop, e.RowIndex].Style.BackColor = Color.CornflowerBlue;
                }
            }

            for (int iLoop1 = 1; iLoop1 < e.ColumnIndex + 1; iLoop1++)
            {
                grdToSchool[iLoop1, e.RowIndex].ReadOnly = true;
                grdToSchool[iLoop1, e.RowIndex].Value = false;
                grdToSchool[iLoop1, e.RowIndex].Style.BackColor = Color.Red;
            }
            grpSchoolTiming.Focus();
            btnDoneSchoolTiming_Click(sender, e);

            for (int iRowIndex = 0; iRowIndex < grdFromSection.RowCount; iRowIndex++)
            {
                for (int iColumnIndex = 0; iColumnIndex < grdFromSection.ColumnCount; iColumnIndex++)
                {
                    if (grdFromSection[iColumnIndex, iRowIndex].Style.BackColor == Color.Red)
                    {
                        grdFromSection[iColumnIndex + 1, iRowIndex].Value = true;
                        grdFromSection[iColumnIndex, iRowIndex].Value = false;
                        grdToSection[iColumnIndex + 1, iRowIndex].Style.BackColor = Color.Red;

                    }


                }

            }

        }

        private void grdToSchool_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            for (int iLoop = 1; iLoop < grdToSchool.Columns.Count; iLoop++)
            {
                if (grdToSchool[e.ColumnIndex, e.RowIndex].Style.BackColor != Color.Red)
                {
                    grdToSchool[iLoop, e.RowIndex].Value = false;
                }
            }


            btnDoneSchoolTiming.Focus();
            btnDoneSchoolTiming_Click(sender, e);



            for (int iRowIndex = 0; iRowIndex < grdFromSection.RowCount; iRowIndex++)
            {
                for (int iColumnIndex = 0; iColumnIndex < grdFromSection.ColumnCount; iColumnIndex++)
                {
                    if (grdFromSection[iColumnIndex, iRowIndex].Style.BackColor == Color.Red)
                    {
                        grdFromSection[iColumnIndex + 1, iRowIndex].Value = CheckState.Checked;
                        grdFromSection[iColumnIndex, iRowIndex].Value = CheckState.Unchecked;



                    }
                }
            }



            for (int iRowIndex = 0; iRowIndex < grdToSection.RowCount; iRowIndex++)
            {
                for (int iColumnIndex = grdToSection.ColumnCount - 1; iColumnIndex > 1; iColumnIndex--)
                {
                    if (grdToSection[iColumnIndex, iRowIndex].Style.BackColor == Color.Red)
                    {
                        grdToSection[iColumnIndex - 1, iRowIndex].Value = CheckState.Checked;
                        grdToSection[iColumnIndex, iRowIndex].Value = CheckState.Unchecked;
                    }
                }
            }



        }

        private void frmMain_Load(object sender, EventArgs e)
        {
          //  backWorkerfrmMainTimetable.RunWorkerAsync();
            
            MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
            objfrm.spltPanelUpper.Panel1Collapsed = true;
            objfrm.penSubtask.Visible = true;
            //objfrm.spltPanelMiddle.Panel2Collapsed = true;                        
            //objfrm.spltPanelUpper.Panel1Collapsed = true;
            objfrm.penSubtaskTimetable.BringToFront();
         
            objfrm.spltPanelMiddle.Panel2Collapsed = true;
          
            this.WindowState = FormWindowState.Maximized;
            // objfrm.spltPanelMiddle.Panel2Collapsed = true;
            //objfrm.penRightSide.Visible = false;
            // this.WindowState = FormWindowState.Maximized;

            frmPopUpSchool objfrmPopUpSchool = new frmPopUpSchool();
            //objfrmPopUpSchool.ShowDialog();
            if (GlobalVariabel.ShowTimetable)
            {
                lblSchoolBranch.Text = "Institute: " + GlobalVariabel.Institute +
                    "              Branch: " + GlobalVariabel.Branch +
                    "              Session: " + GlobalVariabel.Session +
                    "              Shift: " + GlobalVariabel.Shift;

                grdSchoolDays.Rows.Add();
                if (GlobalVariabel.iTimetableSetupId == 0)
                {
                    btnDeleteSetup.Enabled = false;
                    for (int iLoop = 0; iLoop < grdSchoolDays.ColumnCount - 2; iLoop++)
                    {
                        grdSchoolDays[iLoop, 0].Value = true;
                    }
                    GUIUtility.funcRecessOccupancy();
                    grdRecessDuration[0, 0].Value = "30";
                    GUIUtility.FromToGrid(grdSchoolDays, grdFromSchool, grdToSchool, CheckState.Unchecked);
                    GUIUtility.SchoolDays(grdSectionDays);
                    GUIUtility.FromToGrid(grdSectionDays, grdFromSection, grdToSection, CheckState.Unchecked);
                    GUIUtility.SchoolDays(grdTeacherDays);
                    GUIUtility.FromToGrid(grdTeacherDays, grdToTeacher, grdFromTeacher, CheckState.Checked);
                    GUIUtility.SchoolDays(grdSubjectDays);
                    GUIUtility.FromToGrid(grdSubjectDays, grdFromSubject, grdToSubject, CheckState.Checked);
                    //GUIUtility.SchoolDays(grdRoomDays);
                    //GUIUtility.FromToGrid(grdRoomDays, grdFromRoom, grdToRoom, CheckState.Checked);


                    for (int iLoop1 = 0; iLoop1 < grdFromSchool.RowCount; iLoop1++)
                    {
                        grdToSection[1, iLoop1].ReadOnly = true;
                        grdToSection[1, iLoop1].Style.BackColor = Color.Red;
                    }
                    for (int iLoop1 = 0; iLoop1 < grdFromSchool.RowCount; iLoop1++)
                    {
                        grdToSchool[1, iLoop1].ReadOnly = true;
                        grdToSchool[1, iLoop1].Style.BackColor = Color.Red;
                    }
                }
                else
                {
                   

                    GUIUtility.LoadInitialSetup();
                }

                BindCombo();


                cmbDoublePeriod.SelectedIndex = 0;
                cmbFirst.SelectedIndex = 1;
                cmbBefore.SelectedIndex = 1;
                cmbAfter.SelectedIndex = 1;
                cmbLast.SelectedIndex = 1;
                dtpkFrom = dtpkFromTime.Value;
                dtpkTo = dtpkToTime.Value;

                if (GlobalVariabel.iTimetableSetupId > 0)
                {
                    GUIUtility.LoadList(GlobalVariabel.iTimetableSetupId);
                }
            }
            else if (!GlobalVariabel.ShowTimetable)
            {

            }

          
        }



        void BindCombo()
        {

            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());

                try
                {
                    lstSubject.DisplayMember = EntityMapper.Subject.SUBJECTNAME;
                    lstSubject.ValueMember = EntityMapper.Subject.SUBJECTID;
                    lstSubjectRelation.DisplayMember = EntityMapper.Subject.SUBJECTNAME;
                    lstSubjectRelation.ValueMember = EntityMapper.Subject.SUBJECTID;
                    cmbSectionClass.ValueMember = EntityMapper.Classes.CLASSESID;
                    cmbSectionClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    cmbSubjectClass.ValueMember = EntityMapper.Classes.CLASSESID;
                    cmbSubjectClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    cmbTeacherClassSubject.ValueMember = EntityMapper.Classes.CLASSESID;
                    cmbTeacherClassSubject.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    //cmbRoomClass.ValueMember = EntityMapper.Classes.CLASSESID;
                   // cmbRoomClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    cmbSubjectrelationClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                    cmbSubjectrelationClass.ValueMember = EntityMapper.Classes.CLASSESID;
                    objContext.AddField(EntityMapper.Classes.BRANCHID, Convert.ToInt32(GlobalVariabel.SelectedRowId));
                    cmbSectionClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                    cmbSubjectClass.DataSource = cmbSectionClass.DataSource;
                    cmbTeacherClassSubject.DataSource = cmbSubjectClass.DataSource;
                   // cmbRoomClass.DataSource = cmbSubjectClass.DataSource;
                    cmbSubjectrelationClass.DataSource = cmbSubjectClass.DataSource;

                    cmbTeacher.ValueMember = EntityMapper.Employee.EMPLOYEEID;
                    cmbTeacher.DisplayMember = EntityMapper.Employee.FIRSTNAME;
                    objContext.AddField(EntityMapper.Employee.BRANCHID, Convert.ToInt32(GlobalVariabel.SelectedRowId));
                    cmbTeacher.DataSource = objContext.Load(EntityMapper.Entities.EMPLOYEE, DomainMapper.GET_EMPLOYEE_BY_BRANCHID);

                  //  cmbBuilding.ValueMember = EntityMapper.Building.BUILDINGID;
                   // cmbBuilding.DisplayMember = EntityMapper.Building.BUILDINGNAME;
                   // objContext.AddField(EntityMapper.Floor.BRANCHID, Convert.ToInt32(GlobalVariabel.SelectedRowId));
                  //  cmbBuilding.DataSource = objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_BRANCH_ID);


                    objContext.AddField(EntityMapper.Subject.CLASSID, Convert.ToInt32(cmbSubjectrelationClass.SelectedValue));
                    lstSubject.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_CLASSID);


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
        private void numudPeriods_ValueChanged(object sender, EventArgs e)
        {

            GUIUtility.funcRecessOccupancy();

            btnDoneInitialSetup_Click(sender, e);

        }


      

        private void btnDoneRecessOccupancy_Click(object sender, EventArgs e)
        {
            GUIUtility.funcDurationGrid();
            txtPeriodDuration.Text = "0";
        }

        private void btnDoneDuration_Click(object sender, EventArgs e)
        {

        }



        private void tbcMain_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                if (GlobalVariabel.iTimetableSetupId <= 0 && tbcMain.SelectedIndex > 0)
                {
                    MessageBox.Show("Save 'Initial Setup' First", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    tbcMain.SelectedIndex = 0;
                    return;
                }

                switch (tbcMain.SelectedIndex)
                {
                    case 1:
                        {


                            break;
                        }

                    case 4:
                        {
                            DALDataContext objContext = new DALDataContext();
                            try
                            {

                                grdTimetableList.DataSource = objContext.MasterTimetables.Where(t => t.TimetableSetupId == GlobalVariabel.iTimetableSetupId).Select(s => s);

                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }
                           
                            
                            
                            
                            //if (Generate)
                            //{
                            //    tbcMain.Enabled = false;
                            //    tbcTimetable.Enabled = false;
                            //    TimetableProgress.Show();



                            //    tblSection.Rows.Clear();
                            //    tblMonday.Rows.Clear();
                            //    tblMonday.Columns.Clear();
                            //    tblTuesday.Rows.Clear();
                            //    tblTuesday.Columns.Clear();
                            //    tblWednesday.Rows.Clear();
                            //    tblWednesday.Columns.Clear();
                            //    tblThursday.Rows.Clear();
                            //    tblThursday.Columns.Clear();
                            //    tblFriday.Rows.Clear();
                            //    tblFriday.Columns.Clear();
                            //    tblSaturday.Rows.Clear();
                            //    tblSaturday.Columns.Clear();
                            //    tblSunday.Rows.Clear();
                            //    tblSunday.Columns.Clear();





                            //    backWorker.RunWorkerAsync();
                               

                            //}
                            break;
                        }



                }
            }
            catch (Exception ex)
            { 
            
            }

        }




        void Assign()
        {

            var finalresult = from oD in objList
                              orderby oD.Day, oD.Period, oD.Class, oD.Section
                              select new { oD.Day, oD.Period, oD.Class, oD.Section, oD.Subject, oD.Teacher, oD.MaxOcc, oD.DoublePeriod, oD.Id, oD.ShortName };


            foreach (var obj in finalresult)
            {
                int i = Array.IndexOf(row, obj.Class + obj.Section);

                switch (obj.Day)
                {
                    case "Monday":
                        {

                            tblMonday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblMonday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            //tblMonday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblMonday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Tuesday":
                        {
                            tblTuesday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblTuesday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            //tblTuesday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblTuesday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Wednesday":
                        {
                            tblWednesday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblWednesday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            //tblWednesday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblWednesday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Thursday":
                        {
                            tblThursday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblThursday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            //tblThursday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblThursday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Friday":
                        {
                            tblFriday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblFriday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            //tblFriday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblFriday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Saturday":
                        {
                            tblSaturday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblSaturday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            //tblSaturday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblSaturday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }

                    case "Sunday":
                        {
                            tblSunday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblSunday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            //tblSunday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblSunday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }

                }
            }

            tblMaster.RowStyles[1].Height = 200;
        }



        private void btnDoneSectionDays_Click(object sender, EventArgs e)
        {
            GUIUtility.FromToGrid(grdSectionDays, grdFromSection, grdToSection, CheckState.Unchecked);
            GUIUtility.OffTiming(grdFromSection, grdToSection, true);
            for (int iLoop1 = 0; iLoop1 < grdFromSection.RowCount; iLoop1++)
            {
                grdToSection[1, iLoop1].ReadOnly = true;
                grdToSection[1, iLoop1].Style.BackColor = Color.Red;
            }

        }


        private void btnDoneTeacherDays_Click_1(object sender, EventArgs e)
        {
            GUIUtility.FromToGrid(grdTeacherDays, grdFromTeacher, grdToTeacher, CheckState.Checked);
            GUIUtility.OffTiming(grdFromTeacher, grdFromTeacher, true);
        }

        private void btnDoneTeacherSubject_Click(object sender, EventArgs e)
        {



            if (cmbTeacherClassSubject.Text.Length > 0 && cmbTeacherSubject.Text.Length > 0)
            {



                for (int iRow = 0; iRow < grdTeacherSubject.RowCount; iRow++)
                {
                    if (Convert.ToInt32(cmbTeacherSubject.SelectedValue) == Convert.ToInt32(grdTeacherSubject[4, iRow].Value))
                    {
                        return;
                    }
                }
                grdTeacherSubject.Rows.Add("Delete", cmbTeacherClassSubject.Text, cmbTeacherSection.Text, cmbTeacherSubject.Text, cmbTeacherClassSubject.SelectedValue, cmbTeacherSubject.SelectedValue, cmbTeacherSection.SelectedValue);
            }

            else
            {
                MessageBox.Show("Please Select Requried Field.");
            }
        }

        private void grdTeacherSubject_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (e.ColumnIndex == 0 && grdTeacherSubject.RowCount > 0)
            {
                grdTeacherSubject.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void btnDoneSubjectDays_Click(object sender, EventArgs e)
        {
            GUIUtility.FromToGrid(grdSubjectDays, grdFromSubject, grdToSubject, CheckState.Checked);
            GUIUtility.OffTiming(grdFromSubject, grdFromSubject, true);
            cmbFirst.SelectedIndex = 1;
            cmbBefore.SelectedIndex = 1;
            cmbAfter.SelectedIndex = 1;
            cmbLast.SelectedIndex = 1;

        }

        private void cmbFirst_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbFirst.SelectedIndex == 1)
            {
                CustomizationGrid(1, true);
            }
            else
            {
                CustomizationGrid(1, false);
            }
        }



        void CustomizationGrid(int select, bool IsSelect)
        {


            for (int iRow = 0; iRow < grdFromSubject.RowCount; iRow++)
            {
                if (grdFromSubject[select, iRow].Style.BackColor != Color.Red)
                {
                    grdFromSubject[select, iRow].Value = IsSelect;
                }
            }

        }

        private void cmbBefore_SelectionChangeCommitted(object sender, EventArgs e)
        {

            for (int iCol = 0; iCol < grdFromSubject.ColumnCount; iCol++)
            {
                if (grdFromSubject.Columns[iCol].DefaultCellStyle.BackColor == Color.CornflowerBlue)
                {
                    if (cmbBefore.SelectedIndex == 1)
                    {
                        CustomizationGrid(iCol - 1, true);
                    }
                    else
                    {
                        CustomizationGrid(iCol - 1, false);
                    }
                }
            }


        }

        private void cmbAfter_SelectionChangeCommitted(object sender, EventArgs e)
        {
            for (int iCol = 0; iCol < grdFromSubject.ColumnCount; iCol++)
            {
                if (grdFromSubject.Columns[iCol].DefaultCellStyle.BackColor == Color.CornflowerBlue)
                {
                    if (cmbAfter.SelectedIndex == 1)
                    {
                        CustomizationGrid(iCol + 1, true);
                    }
                    else
                    {
                        CustomizationGrid(iCol + 1, false);
                    }
                }
            }
        }

        private void cmbLast_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbLast.SelectedIndex == 1)
            {
                CustomizationGrid(grdFromSubject.ColumnCount - 1, true);
            }
            else
            {
                CustomizationGrid(grdFromSubject.ColumnCount - 1, false);
            }
        }

        private void btnDoneRoomDays_Click(object sender, EventArgs e)
        {
           // GUIUtility.FromToGrid(grdRoomDays, grdFromRoom, grdToRoom, CheckState.Checked);
           // GUIUtility.OffTiming(grdFromRoom, grdFromRoom, true);
        }

        private void btnAddSubjectRelation_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstSubjectRelation.Items.Contains(lstSubject.SelectedItem))
                {
                    return;
                }
                lstSubjectRelation.ValueMember = "SubjectId";
                lstSubjectRelation.DisplayMember = "SubjectName";
                lstSubjectRelation.Items.Add(lstSubject.SelectedItem);
            }
            catch (Exception ex)
            { 
            
            }

        }

        private void btnRemoveSubjectRelation_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lstSubjectRelation.SelectedItems.Count; i++)
            {
                lstSubjectRelation.Items.Remove(lstSubjectRelation.SelectedItems[i]);
            }
        }

        private void btnDoneInitialSetup_Click(object sender, EventArgs e)
        {
            if (dtpkToTime.Value > dtpkFromTime.Value)
            {
                GUIUtility.SchoolDays(grdSectionDays);
                GUIUtility.SchoolDays(grdSubjectDays);
              //GUIUtility.SchoolDays(grdRoomDays);
                GUIUtility.SchoolDays(grdTeacherDays);
                GUIUtility.FromToGrid(grdSchoolDays, grdFromSchool, grdToSchool, CheckState.Unchecked);
                GUIUtility.FromToGrid(grdSchoolDays, grdFromSection, grdToSection, CheckState.Unchecked);
                GUIUtility.FromToGrid(grdSchoolDays, grdToTeacher, grdFromTeacher, CheckState.Checked);
                GUIUtility.FromToGrid(grdSchoolDays, grdFromSubject, grdToSubject, CheckState.Checked);
               // GUIUtility.FromToGrid(grdSchoolDays, grdFromRoom, grdToRoom, CheckState.Checked);
                int iCount = 0;

                for (int iLoop = 0; iLoop < 7; iLoop++)
                {
                    if (Convert.ToBoolean(grdSchoolDays[iLoop, 0].Value))
                    {
                        iCount++;
                    }

                }
                if (iCount == 0)
                {
                    ClearGrids();

                    return;
                }

                for (int iLoop1 = 0; iLoop1 < grdFromSchool.RowCount; iLoop1++)
                {
                    grdToSchool[1, iLoop1].ReadOnly = true;
                    grdToSchool[1, iLoop1].Style.BackColor = Color.Red;
                }


                int iRecessDuration = 0;

                for (int iLoop = 0; iLoop < grdRecessDuration.ColumnCount; iLoop++)
                {

                    iRecessDuration += Convert.ToInt32(grdRecessDuration[iLoop, 0].Value);

                }
                txtPeriodDuration.Text = "" + Math.Floor(((((int)((dtpkToTime.Value - dtpkFromTime.Value).TotalMinutes)) - iRecessDuration) / (numudPeriods.Value)));
            }

            else
            {
                MessageBox.Show("'To Time' must be greater than 'From Time'.");
                dtpkToTime.Value = dtpkTo;



            }
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            GUIUtility.OffTiming(grdFromSection, grdToSection, true);
            GUIUtility.OffTiming(grdFromTeacher, grdFromTeacher, true);
            GUIUtility.OffTiming(grdFromSubject, grdFromSubject, true);
           // GUIUtility.OffTiming(grdFromRoom, grdFromRoom, true);
        }



        private void btnSchool_Click(object sender, EventArgs e)
        {
            tbcMain.SelectedIndex = 0;

        }



        private void tbcTeacher_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbcTeacher.SelectedIndex == 0)
            {
                //  panTool.Visible = true;
                tlpTeacher.Enabled = false;

            }
            else
            {
                //  panTool.Visible = false;
                tlpTeacher.Enabled = true;
                if (GlobalVariabel.iTeacherTimingId != 0)
                {
                    GUIUtility.LoadTeacherTiming();
                }
            }
        }

        private void tbcSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbcSubject.SelectedIndex == 0 || tbcSubject.SelectedIndex == 1)
            {
                //  panTool.Visible = true;
                tlpSubject.Enabled = false;
            }
            else
            {
                // panTool.Visible = false;
                tlpSubject.Enabled = true;
                if (tbcSubject.SelectedIndex == 2)
                {
                    if (GlobalVariabel.iSubjectTimingId != 0)
                    {
                        GUIUtility.LoadSubjectTiming();
                    }
                }
                else if (tbcSubject.SelectedIndex == 3)
                {
                    if (GlobalVariabel.iSubjectRelationId != 0)
                    {
                        GUIUtility.LoadSubjectGroup();
                    }
                }

            }
        }

        //private void tbcRoom_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (tbcRoom.SelectedIndex == 0)
        //    {
        //        //  panTool.Visible = true;
        //        tlpRoom.Enabled = false;
        //    }
        //    else
        //    {
        //        // panTool.Visible = false;
        //        tlpRoom.Enabled = true;
        //        if (GlobalVariabel.iRoomTimingId != 0)
        //        {
        //            GUIUtility.LoadRoomTiming();
        //        }
        //    }
        //}

        private void btnAdd_Click(object sender, EventArgs e)
        {
            switch (tbcMain.SelectedIndex)
            {
                case 0:
                    {

                        frmPopUpSchool objfrmPopUpSchool = new frmPopUpSchool();
                        objfrmPopUpSchool.ShowDialog();
                        break;
                    }

                case 1:
                    {
                        tbcSection.SelectedIndex = 1;
                        break;

                    }

                case 2:
                    {
                        tbcTeacher.SelectedIndex = 1;
                        break;

                    }
                case 3:
                    {
                        tbcSubject.SelectedIndex = 1;
                        break;

                    }
                //case 4:
                //    {
                //        tbcRoom.SelectedIndex = 1;
                //        break;

                //    }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            switch (tbcMain.SelectedIndex)
            {

                case 1:
                    {
                        tbcSection.SelectedIndex = 1;
                        break;

                    }

                case 2:
                    {
                        tbcTeacher.SelectedIndex = 1;
                        break;

                    }
                case 3:
                    {
                        tbcSubject.SelectedIndex = 1;
                        break;

                    }
                //case 4:
                //    {
                //        tbcRoom.SelectedIndex = 1;
                //        break;

                //    }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());




            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    if (tbcMain.SelectedIndex == 1)
                    {
                        objContext.AddField(EntityMapper.SectionTiming.SECTIONTIMINGID, Convert.ToInt32(grdSectionTiming[2, iGridRowIndex].Value));
                        objContext.Load(EntityMapper.Entities.SECTIONTIMING, DomainMapper.GET_SECTIONTIMING_BY_ID);
                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertSectionTiming());
                        objContext.Submit();
                        objContext.Delete(UseTransaction.YES);
                        //  MessageBox.Show("Deleted successfully");

                        objContext.AddField(EntityMapper.SectionTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        grdSectionTiming.DataSource = objContext.Load(EntityMapper.Entities.SECTIONTIMING, DomainMapper.GET_SECTIONTIMING_BY_INITIALSETUPID);
                        if (objContext.BusinessObject.DataList.Count == 0)
                        {
                            GlobalVariabel.iSectionTimingId = 0;
                        }
                    }
                    else if (tbcMain.SelectedIndex == 2)
                    {
                        objContext.AddField(EntityMapper.TeacherTiming.TEACHERTIMINGID, Convert.ToInt32(grdTeacherTimingList[2, iGridRowIndex].Value));
                        objContext.Load(EntityMapper.Entities.TEACHERTIMING, DomainMapper.GET_TEACHERTIMING_BY_ID);
                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertTeacherTiming());
                        objContext.Submit();
                        objContext.Delete(UseTransaction.YES);
                        //  MessageBox.Show("Deleted successfully");

                        objContext.AddField(EntityMapper.TeacherTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        grdTeacherTimingList.DataSource = objContext.Load(EntityMapper.Entities.TEACHERTIMING, DomainMapper.GET_TEACHERTIMING_BY_INITIALSETUPID);
                        if (objContext.BusinessObject.DataList.Count == 0)
                        {
                            GlobalVariabel.iTeacherTimingId = 0;
                        }
                    }
                    else if (tbcMain.SelectedIndex == 3)
                    {
                        if (tbcSubject.SelectedIndex == 0)
                        {
                            objContext.AddField(EntityMapper.SubjectTiming.SUBJECTTIMINGID, Convert.ToInt32(grdSublectList[3, iGridRowIndex].Value));
                            objContext.Load(EntityMapper.Entities.SUBJECTTIMING, DomainMapper.GET_SUBJECTTIMING_BY_ID);
                            objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertSubjectTiming());
                            objContext.Submit();
                            objContext.Delete(UseTransaction.YES);
                            //   MessageBox.Show("Deleted successfully");

                            objContext.AddField(EntityMapper.SubjectTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            grdSublectList.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTTIMING, DomainMapper.GET_SUBJECTTIMING_BY_INITIALSETUPID);
                            if (objContext.BusinessObject.DataList.Count == 0)
                            {
                                GlobalVariabel.iSubjectTimingId = 0;
                            }
                        }
                        else if (tbcSubject.SelectedIndex == 1)
                        {
                            objContext.AddField(EntityMapper.SubjectRelation.SUBJECTRELATIONID, Convert.ToInt32(grdSubjectGroupList[1, iGridRowIndex].Value));
                            objContext.Load(EntityMapper.Entities.SUBJECTRELATION, DomainMapper.GET_SUBJECTRELATION_BY_ID);
                            objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertSubjectRelation());
                            objContext.Submit();
                            objContext.Delete(UseTransaction.YES);
                            //    MessageBox.Show("Deleted successfully");

                            objContext.AddField(EntityMapper.SubjectRelation.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            grdSubjectGroupList.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTRELATION, DomainMapper.GET_SUBJECTRELATION_BY_INITIALSETUPID);
                            if (objContext.BusinessObject.DataList.Count == 0)
                            {
                                GlobalVariabel.iSubjectRelationId = 0;
                            }
                        }
                    }

                    //else if (tbcMain.SelectedIndex == 4)
                    //{
                    //    objContext.AddField(EntityMapper.RoomTiming.ROOMTIMINGID, Convert.ToInt32(grdRoomList[3, iGridRowIndex].Value));
                    //    objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_ID);
                    //    objContext.AddDeleteEntity(objContext.BusinessObject.DataList[0].ConvertRoomTiming());
                    //    objContext.Submit();
                    //    objContext.Delete(UseTransaction.YES);
                    //    // MessageBox.Show("Deleted successfully");

                    //    objContext.AddField(EntityMapper.RoomTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                    //    grdRoomList.DataSource = objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_INITIALSETUPID);
                    //    if (objContext.BusinessObject.DataList.Count == 0)
                    //    {
                    //        GlobalVariabel.iRoomTimingId = 0;
                    //    }
                    //}
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }


        }

        //private void btnAddHomeClass_Click(object sender, EventArgs e)
        //{
        //    if (cmbRoomSection.Items.Count > 0)
        //    {

        //        for (int iRow = 0; iRow < grdClassRoom.RowCount; iRow++)
        //        {
        //            if (Convert.ToInt32(cmbRoomSection.SelectedValue) == Convert.ToInt32(grdClassRoom[4, iRow].Value))
        //            {
        //                return;
        //            }
        //        }

        //        grdClassRoom.Rows.Add("Delete", cmbRoomClass.Text, cmbRoomSection.Text, cmbRoomClass.SelectedValue, cmbRoomSection.SelectedValue);
        //    }
        //    else
        //    {
        //        MessageBox.Show("Please add Section.");
        //    }
        //}

        //private void grdClassRoom_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        //{
        //    if (e.ColumnIndex == 0)
        //    {

        //        grdClassRoom.Rows.RemoveAt(e.RowIndex);
        //    }
        //}

        private void grdRecessDuration_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {

            //ComboBox cb = e.Control as ComboBox;
            //if (cb != null)
            //{
            //    // first remove event handler to keep from attaching multiple:
            //    cb.SelectedIndexChanged -= new
            //    EventHandler(cb_SelectedIndexChanged);

            //    // now attach the event handler
            //    cb.SelectedIndexChanged += new
            //    EventHandler(cb_SelectedIndexChanged);


            //}
        }

        void cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            //btnDoneRecessDuration.Focus();
            //btnDoneRecessDuration_Click(sender,e);

            //int iRecessDuration = 0;

            //for (int iLoop = 0; iLoop < grdRecessDuration.ColumnCount; iLoop++)
            //{

            //    iRecessDuration += Convert.ToInt32(grdRecessDuration[iLoop, 0].Value);

            //}
            //txtPeriodDuration.Text = "" + Math.Floor(((((int)((dtpkToTime.Value - dtpkFromTime.Value).TotalMinutes)) - iRecessDuration) / (numudPeriods.Value)));

        }



        private void grdRecess_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDoneRecessOccupancy.Focus();
            btnDoneRecessOccupancy_Click(sender, e);
            btnDoneRecessDuration.Focus();
            btnDoneRecessDuration_Click(sender, e);

            //if (grdRecess.CurrentCell is DataGridViewCheckBoxCell)
            //{

            //    funcDurationGrid();
            //    txtPeriodDuration.Text = "0";

            //}

        }


        void chk_CheckedChanged(object sender, EventArgs e)
        {
            MessageBox.Show("check change");
        }

        private void grdRecess_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {


        }

        private void cmbTimingfor_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbSectionClass.Items.Count > 0)
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());

                try
                {
                    cmbSection.ValueMember = EntityMapper.Section.SECTIONID;
                    cmbSection.DisplayMember = EntityMapper.Section.SECTIONNAME;
                    objContext.AddField(EntityMapper.Section.CLASSESID, cmbSectionClass.SelectedValue);
                    cmbSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);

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

        //private void cmbBuilding_SelectedValueChanged(object sender, EventArgs e)
        //{
        //    if (cmbBuilding.Items.Count > 0)
        //    {
        //        DomainContext objContext = new DomainContext(new ManageInstitute());

        //        try
        //        {
        //            cmbFloor.ValueMember = EntityMapper.Floor.FLOORID;
        //            cmbFloor.DisplayMember = EntityMapper.Floor.FLOORNAME;
        //            objContext.AddField(EntityMapper.Floor.BUILDINGID, cmbBuilding.SelectedValue);
        //            cmbFloor.DataSource = objContext.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOOR_BY_BUILDING_ID);

        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show(ex.Message);
        //        }
        //        finally
        //        {
        //            objContext = null;
        //        }
        //    }
        //}

        //private void cmbFloor_SelectedValueChanged(object sender, EventArgs e)
        //{
        //    if (cmbFloor.Items.Count > 0)
        //    {
        //        DomainContext objContext = new DomainContext(new ManageInstitute());

        //        try
        //        {
        //            cmbRoom.ValueMember = EntityMapper.Room.ROOMID;
        //            cmbRoom.DisplayMember = EntityMapper.Room.ROOMNAME;
        //            objContext.AddField(EntityMapper.Room.FLOORID, cmbFloor.SelectedValue);
        //            cmbRoom.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_FLOORID);

        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show(ex.Message);
        //        }
        //        finally
        //        {
        //            objContext = null;
        //        }
        //    }
        //}

        private void cmbSubjectClass_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbSubjectClass.Items.Count > 0)
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());

                try
                {
                    cmbSubject.ValueMember = EntityMapper.Subject.SUBJECTID;
                    cmbSubject.DisplayMember = EntityMapper.Subject.SUBJECTNAME;
                    objContext.AddField(EntityMapper.Subject.CLASSID, cmbSubjectClass.SelectedValue);
                    cmbSubject.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_CLASSID);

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

        private void cmbTeacherClassSubject_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbTeacherClassSubject.Items.Count > 0)
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());

                try
                {
                    cmbTeacherSubject.ValueMember = EntityMapper.Subject.SUBJECTID;
                    cmbTeacherSubject.DisplayMember = EntityMapper.Subject.SUBJECTNAME;
                    objContext.AddField(EntityMapper.Subject.CLASSID, cmbTeacherClassSubject.SelectedValue);
                    cmbTeacherSubject.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_CLASSID);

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

        //private void cmbRoomClass_SelectedValueChanged(object sender, EventArgs e)
        //{
        //    if (cmbRoomClass.Items.Count > 0)
        //    {
        //        DomainContext objContext = new DomainContext(new ManageInstitute());

        //        try
        //        {
        //            cmbRoomSection.ValueMember = EntityMapper.Section.SECTIONID;
        //            cmbRoomSection.DisplayMember = EntityMapper.Section.SECTIONNAME;
        //            objContext.AddField(EntityMapper.Section.CLASSESID, cmbRoomClass.SelectedValue);
        //            cmbRoomSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);

        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show(ex.Message);
        //        }
        //        finally
        //        {
        //            objContext = null;
        //        }
        //    }
        //}



        private void btnDoneSetup_Click(object sender, EventArgs e)
        {
            btnDoneInitialSetup_Click(sender, e);
        }

        private void btnDoneRecessDuration_Click(object sender, EventArgs e)
        {
            int iRecessDuration = 0;

            for (int iLoop = 0; iLoop < grdRecessDuration.ColumnCount; iLoop++)
            {

                iRecessDuration += Convert.ToInt32(grdRecessDuration[iLoop, 0].Value);

            }
            txtPeriodDuration.Text = "" + Math.Floor(((((int)((dtpkToTime.Value - dtpkFromTime.Value).TotalMinutes)) - iRecessDuration) / (numudPeriods.Value)));
            btnDoneInitialSetup_Click(sender, e);


        }

        private void btnDoneSchoolTiming_Click(object sender, EventArgs e)
        {
            btnDoneSectionDays_Click(sender, e);
            btnDoneTeacherDays_Click_1(sender, e);
            btnDoneSubjectDays_Click(sender, e);
            btnDoneRoomDays_Click(sender, e);
        }

        private void tlpInitialSetupSave_Click(object sender, EventArgs e)
        {

            // MessageBox.Show(grdRecessDuration[0,0].);
            grpSchoolDays.Focus();

            if (GlobalVariabel.iTimetableSetupId <= 0)
            {
                try
                {
                    int iCol = 0;
                    int iRow = 0;
                    DomainContext objContext = new DomainContext(new ManageInstitute());
                    objContext.AddField(EntityMapper.TimetableSetup.BRANCHID, Convert.ToInt32(GlobalVariabel.SelectedRowId));
                    objContext.AddField(EntityMapper.TimetableSetup.FROMTIME, dtpkFromTime.Value);
                    objContext.AddField(EntityMapper.TimetableSetup.MAXPERIOD, numudPeriods.Value);
                    objContext.AddField(EntityMapper.TimetableSetup.PERIODDURATION, txtPeriodDuration.Text);
                    objContext.AddField(EntityMapper.TimetableSetup.SCHOOLID, EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue);
                    objContext.AddField(EntityMapper.TimetableSetup.SESSIONID, EdoftExpress.Utility.GUIUtility.intSessionId);
                    objContext.AddField(EntityMapper.TimetableSetup.SHIFT, EdoftExpress.Utility.GUIUtility.strShift);
                    objContext.AddField(EntityMapper.TimetableSetup.TOTIME, dtpkToTime.Value);
                    objContext.AddRecord(EntityMapper.Entities.TIMETABLESETUP);

                    for (int iLoop = 0; iLoop < grdRecess.Columns.Count; iLoop++)
                    {
                        if (Convert.ToBoolean(grdRecess[iLoop, 0].Value))
                        {
                            objContext.AddField(EntityMapper.Recess.RECESSOCCUPANCY, iLoop);
                            objContext.AddField(EntityMapper.Recess.RECESSDURATION, Convert.ToInt32(grdRecessDuration[iCol, 0].Value));
                            objContext.AddRecord(EntityMapper.Entities.RECESS);
                            objContext.Append();
                            iCol++;
                        }
                    }


                    for (int iLoop = 0; iLoop < 7; iLoop++)
                    {
                        int iTo = 0;
                        int iFrom = 0;

                        if (Convert.ToBoolean(grdSchoolDays[iLoop, 0].Value))
                        {
                            objContext.AddField(EntityMapper.SchoolDays.DAY, grdSchoolDays.Columns[iLoop].HeaderText);
                            for (int iCount = 1; iCount < grdFromSchool.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdFromSchool[iCount, iRow].Value))
                                {
                                    objContext.AddField(EntityMapper.SchoolDays.FIRSTPERIOD, Convert.ToDateTime(grdFromSchool.Columns[iCount].HeaderText));
                                    objContext.AddField(EntityMapper.SchoolDays.FPeriod, iCount);
                                   // objContext.AddField(EntityMapper.SchoolDays.FPeriod, iCount-1);
                                    iFrom++;
                                }
                                //if (iFrom == 0)
                                //{
                                //    MessageBox.Show("Please select " + grdFromSchool[0, iRow].Value.ToString() + "From Time.");
                                //    grdFromSchool.Focus();
                                //    return;
                                //}
                            }


                            for (int iCount = 1; iCount < grdToSchool.Columns.Count; iCount++)
                            {


                                if (Convert.ToBoolean(grdToSchool[iCount, iRow].Value))
                                {
                                    objContext.AddField(EntityMapper.SchoolDays.LASTPERIOD, Convert.ToDateTime(grdToSchool.Columns[iCount].HeaderText));
                                    objContext.AddField(EntityMapper.SchoolDays.LPeriod, iCount);
                                //    objContext.AddField(EntityMapper.SchoolDays.LPeriod, iCount-1);
                                    iTo++;
                                }


                            }

                            //if (iTo == 0)
                            //{
                            //    MessageBox.Show("Please select " + grdToSchool[0, iRow].Value.ToString() + "To Time.");
                            //    grdToSchool.Focus();
                            //    return;
                            //}
                            objContext.AddRecord(EntityMapper.Entities.SCHOOLDAYS);
                            objContext.Append();
                            iRow++;
                        }

                    }

                    objContext.Submit();
                    objContext.Insert(UseTransaction.YES);

                    GlobalVariabel.iTimetableSetupId = objContext.BusinessObject.ConvertManageInstitute().ID; //New Id store in txtId 
                    MessageBox.Show("New record has been created successfully....", "Edoft");
                    btnDeleteSetup.Enabled = true;
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }



            }
            else
            {

                try
                {
                    int iCol = 0;
                    int iRow = 0;
                    DomainContext objContext = new DomainContext(new ManageInstitute());
                    objContext.AddField(EntityMapper.TimetableSetup.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                    objContext.AddField(EntityMapper.TimetableSetup.BRANCHID, Convert.ToInt32(GlobalVariabel.SelectedRowId));
                    objContext.AddField(EntityMapper.TimetableSetup.FROMTIME, dtpkFromTime.Value);
                    objContext.AddField(EntityMapper.TimetableSetup.MAXPERIOD, numudPeriods.Value);
                    objContext.AddField(EntityMapper.TimetableSetup.PERIODDURATION, txtPeriodDuration.Text);
                    objContext.AddField(EntityMapper.TimetableSetup.SCHOOLID, EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue);
                    objContext.AddField(EntityMapper.TimetableSetup.SESSIONID, EdoftExpress.Utility.GUIUtility.intSessionId);
                    objContext.AddField(EntityMapper.TimetableSetup.SHIFT, EdoftExpress.Utility.GUIUtility.strShift);
                    objContext.AddField(EntityMapper.TimetableSetup.TOTIME, dtpkToTime.Value);
                    objContext.AddRecord(EntityMapper.Entities.TIMETABLESETUP);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    objContext = null;
                    objContext = new DomainContext(new ManageInstitute());
                    objContext.AddField(EntityMapper.Recess.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                    objContext.Load(EntityMapper.Entities.RECESS, DomainMapper.GET_RECESS_BY_INITIALSETUPID);
                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                    {
                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertRecess());
                        objContext.Submit();

                    }
                    objContext.Delete(UseTransaction.NO);

                    objContext = null;
                    objContext = new DomainContext(new ManageInstitute());
                    for (int iLoop = 0; iLoop < grdRecess.Columns.Count; iLoop++)
                    {
                        if (Convert.ToBoolean(grdRecess[iLoop, 0].Value))
                        {
                            objContext.AddField(EntityMapper.Recess.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            objContext.AddField(EntityMapper.Recess.RECESSOCCUPANCY, iLoop);
                            objContext.AddField(EntityMapper.Recess.RECESSDURATION, Convert.ToInt32(grdRecessDuration[iCol, 0].Value));
                            objContext.AddRecord(EntityMapper.Entities.RECESS);
                            objContext.Submit();
                            iCol++;
                        }
                    }
                    objContext.Insert(UseTransaction.NO);

                    objContext = null;
                    objContext = new DomainContext(new ManageInstitute());

                    objContext.AddField(EntityMapper.SchoolDays.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                    objContext.Load(EntityMapper.Entities.SCHOOLDAYS, DomainMapper.GET_SCHOOLDAY_BY_INITIALSETUPID);
                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                    {
                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertSchoolDay());
                        objContext.Submit();
                    }
                    objContext.Delete(UseTransaction.NO);

                    objContext = null;
                    objContext = new DomainContext(new ManageInstitute());

                    for (int iLoop = 0; iLoop < 7; iLoop++)
                    {
                        int iTo = 0;
                        int iFrom = 0;

                        if (Convert.ToBoolean(grdSchoolDays[iLoop, 0].Value))
                        {
                            objContext.AddField(EntityMapper.SchoolDays.DAY, grdSchoolDays.Columns[iLoop].HeaderText);
                            objContext.AddField(EntityMapper.SchoolDays.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            for (int iCount = 1; iCount < grdFromSchool.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdFromSchool[iCount, iRow].Value))
                                {
                                    objContext.AddField(EntityMapper.SchoolDays.FIRSTPERIOD, Convert.ToDateTime(grdFromSchool.Columns[iCount].HeaderText));
                                   // objContext.AddField(EntityMapper.SchoolDays.FPeriod,);
                                    iFrom++;
                                }
                                //if (iFrom == 0)
                                //{
                                //    MessageBox.Show("Please select " + grdFromSchool[0, iRow].Value.ToString() + "From Time.");
                                //    grdFromSchool.Focus();
                                //    return;
                                //}
                            }


                            for (int iCount = 1; iCount < grdToSchool.Columns.Count; iCount++)
                            {


                                if (Convert.ToBoolean(grdToSchool[iCount, iRow].Value))
                                {
                                    objContext.AddField(EntityMapper.SchoolDays.LASTPERIOD, Convert.ToDateTime(grdToSchool.Columns[iCount].HeaderText));
                                    iTo++;
                                }


                            }

                            //if (iTo == 0)
                            //{
                            //    MessageBox.Show("Please select " + grdToSchool[0, iRow].Value.ToString() + "To Time.");
                            //    grdToSchool.Focus();
                            //    return;
                            //}
                            objContext.AddRecord(EntityMapper.Entities.SCHOOLDAYS);
                            // objContext.Append();
                            iRow++;
                            objContext.Submit();
                            objContext.Insert(UseTransaction.NO);
                        }

                    }



                    //  txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("Record has been updated successfully....", "Edoft");
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }




        }

        private void tlpInitialSetupReset_Click(object sender, EventArgs e)
        {
            if (GlobalVariabel.iTimetableSetupId == 0)
            {
                btnDoneDays.Focus();
                for (int i = 0; i < 7; i++)
                {
                    if (i < 5)
                    {
                        grdSchoolDays[i, 0].Value = CheckState.Checked;
                    }
                    else
                    {
                        grdSchoolDays[i, 0].Value = CheckState.Unchecked;
                    }
                }

                GUIUtility.funcRecessOccupancy();
                BindCombo();


                cmbDoublePeriod.SelectedIndex = 0;
                cmbFirst.SelectedIndex = 0;
                cmbBefore.SelectedIndex = 0;
                cmbAfter.SelectedIndex = 0;
                cmbLast.SelectedIndex = 0;
              //  cmbFloor.SelectedIndex = 0;
             //   cmbRoom.SelectedIndex = 0;

              //  cmbRoomSection.SelectedIndex = 0;
              //  cmbRoomClass.SelectedIndex = 0;
                GUIUtility.FromToGrid(grdSchoolDays, grdFromSchool, grdToSchool, CheckState.Unchecked);
                GUIUtility.SchoolDays(grdSectionDays);
                GUIUtility.FromToGrid(grdSectionDays, grdFromSection, grdToSection, CheckState.Unchecked);
                GUIUtility.SchoolDays(grdTeacherDays);
                GUIUtility.FromToGrid(grdTeacherDays, grdToTeacher, grdFromTeacher, CheckState.Checked);
                GUIUtility.SchoolDays(grdSubjectDays);
                GUIUtility.FromToGrid(grdSubjectDays, grdFromSubject, grdToSubject, CheckState.Checked);
              //  GUIUtility.SchoolDays(grdRoomDays);
              //  GUIUtility.FromToGrid(grdRoomDays, grdFromRoom, grdToRoom, CheckState.Checked);
                numudPeriods.Value = 8;
                dtpkFromTime.Value = dtpkFrom;
                dtpkToTime.Value = dtpkTo;

                grdRecessDuration[0, 0].Value = "30";
            }
            else
            {
                GUIUtility.LoadInitialSetup();
            }


        }

        //private void btntlpRoomReset_Click(object sender, EventArgs e)
        //{
        //    if (GlobalVariabel.iRoomTimingId == 0)
        //    {
        //        GUIUtility.SchoolDays(grdRoomDays);
        //        btnDoneRoomDays.Focus();
        //        btnDoneRoomDays_Click(sender, e);
        //        grdClassRoom.Rows.Clear();
        //    }
        //    else
        //    {
        //        GUIUtility.LoadRoomTiming();
        //    }
        //}

        private void btntlpSubjectReset_Click(object sender, EventArgs e)
        {
            if (GlobalVariabel.iSubjectTimingId == 0)
            {
                GUIUtility.SchoolDays(grdSubjectDays);
                btnDoneSubjectDays.Focus();
                btnDoneSubjectDays_Click(sender, e);
                cmbDoublePeriod.SelectedIndex = 0;
                txtShortSubjectName.Text = "";
                if (cmbSubjectClass.Items.Count > 0)
                {
                    cmbSubjectClass.SelectedIndex = 0;
                }
                if (cmbSubject.Items.Count > 0)
                {
                    cmbSubject.SelectedIndex = 0;
                }

                numudPeriodPerWeek.Value = 30;
            }

            else
            {
                GUIUtility.LoadSubjectTiming();
            }
        }
        private void btntlpTeacherReset_Click(object sender, EventArgs e)
        {
            if (GlobalVariabel.iTeacherTimingId == 0)
            {
                GUIUtility.SchoolDays(grdTeacherDays);
                btnDoneTeacherDays.Focus();
                btnDoneTeacherDays_Click_1(sender, e);
                grdTeacherSubject.Rows.Clear();
                if (cmbTeacher.Items.Count > 0)
                {
                    cmbTeacher.SelectedIndex = 0;
                }
                numudTeacherPeriod.Value = 6;
            }

            else
            {
                GUIUtility.LoadTeacherTiming();

            }
        }

        private void cmbTeacherClassSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTeacherClassSubject.Items.Count > 0)
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());

                try
                {
                    cmbTeacherSubject.ValueMember = EntityMapper.Subject.SUBJECTID;
                    cmbTeacherSubject.DisplayMember = EntityMapper.Subject.SUBJECTNAME;
                    objContext.AddField(EntityMapper.Subject.CLASSID, cmbTeacherClassSubject.SelectedValue);
                    cmbTeacherSubject.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_CLASSID);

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

        private void btntlpSectionreset_Click(object sender, EventArgs e)
        {
            if (GlobalVariabel.iSectionTimingId == 0)
            {
                GUIUtility.SchoolDays(grdSectionDays);
                btnDoneSectionDays_Click(sender, e);
                if (cmbSectionClass.Items.Count > 0)
                {
                    cmbSectionClass.SelectedIndex = 0;
                }
                if (cmbSection.Items.Count > 0)
                {
                    cmbSection.SelectedIndex = 0;
                }
            }
            else
            {

                GUIUtility.LoadSectionTiming();

            }
        }

        private void grdFromSection_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            GUIUtility.grdToOffTiming(e.RowIndex, e.ColumnIndex, grdFromSection, grdToSection);
        }

        private void grdToSection_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {



            for (int iLoop = 1; iLoop < grdToSection.Columns.Count; iLoop++)
            {
                if (grdToSection[e.ColumnIndex, e.RowIndex].Style.BackColor != Color.Red)
                {
                    grdToSection[iLoop, e.RowIndex].Value = false;
                }
            }
        }

        private void btnResetSchoolDays_Click(object sender, EventArgs e)
        {
            tlpInitialSetupReset_Click(sender, e);
            //btnDoneDays.Focus();
            //for (int i = 0; i < 7; i++)
            //{
            //    if (i < 5)
            //    {
            //        grdSchoolDays[i, 0].Value = CheckState.Checked;
            //    }
            //    else
            //    {
            //        grdSchoolDays[i, 0].Value = CheckState.Unchecked;
            //    }
            //}
        }

        private void btnResetSchoolTiming_Click(object sender, EventArgs e)
        {
            numudPeriods.Value = 8;
            dtpkFromTime.Value = dtpkFrom;
            dtpkToTime.Value = dtpkTo;

        }

        private void btnResetRecessOccupancy_Click(object sender, EventArgs e)
        {
            GUIUtility.funcRecessOccupancy();
            grdRecessDuration[0, 0].Value = "30";
            btnDoneRecessDuration_Click(sender, e);
        }

        private void btnResetSchoolTimes_Click(object sender, EventArgs e)
        {
            btnDoneSetup_Click(sender, e);
        }

        private void btnResetSectionTimes_Click(object sender, EventArgs e)
        {
            btnDoneSectionDays_Click(sender, e);

        }

        private void btnResetTeacherDays_Click(object sender, EventArgs e)
        {
            GUIUtility.SchoolDays(grdTeacherDays);
            btnDoneTeacherDays_Click_1(sender, e);
        }

        private void btnResetTeacherParticular_Click(object sender, EventArgs e)
        {
            numudTeacherPeriod.Value = 6;
        }

        private void btnResetTeacherTimes_Click(object sender, EventArgs e)
        {
            btnDoneTeacherDays_Click_1(sender, e);
        }

        private void btnResetTeacherSubject_Click(object sender, EventArgs e)
        {
            grdTeacherSubject.Rows.Clear();
        }

        private void btnResetSubjectParticular_Click(object sender, EventArgs e)
        {
            cmbDoublePeriod.SelectedIndex = 0;
            txtShortSubjectName.Text = "";
            if (cmbSubjectClass.Items.Count > 0)
            {
                cmbSubjectClass.SelectedIndex = 0;
            }
            if (cmbSubject.Items.Count > 0)
            {
                cmbSubject.SelectedIndex = 0;
            }

            numudPeriodPerWeek.Value = 30;
        }

        private void btnResetSubjectDays_Click(object sender, EventArgs e)
        {
            GUIUtility.SchoolDays(grdSubjectDays);
        }

        private void btnResetSubjectOccupancy_Click(object sender, EventArgs e)
        {
            btnDoneSubjectDays_Click(sender, e);

        }

        private void btnResetSubjectCustomization_Click(object sender, EventArgs e)
        {
            btnResetSubjectOccupancy_Click(sender, e);
        }

        private void btntlpSubjectGroupsReset_Click(object sender, EventArgs e)
        {
            lstSubjectRelation.Items.Clear();
        }

        //private void btnResetSubjectGroups_Click(object sender, EventArgs e)
        //{
        //    lstSubjectRelation.Items.Clear();
        //    rdbtnQ1.Checked = false;
        //    rdbtnQ2.Checked = false;
        //    rdbtnQ3.Checked = false;
        //    rdbtnQ4.Checked = false;
        //    rdbtnQ5.Checked = false;
        //}

        //private void btnResetRoomDays_Click(object sender, EventArgs e)
        //{
        //    GUIUtility.SchoolDays(grdRoomDays);
        //    btnDoneRoomDays.Focus();
        //    //btnDoneRoomDays_Click(sender,e);

        //}

        private void btnResetRoomAvailability_Click(object sender, EventArgs e)
        {
            btnDoneRoomDays_Click(sender, e);
        }

        //private void btnResetgrdClassRoom_Click(object sender, EventArgs e)
        //{
        //    grdClassRoom.Rows.Clear();
        //}

        private void grdRecessDuration_SelectionChanged(object sender, EventArgs e)
        {
            btnDoneRecessDuration.Focus();
        }

        private void grdSchoolDays_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDoneDays.Focus();
            btnDoneSetup_Click(sender, e);
            btnDoneSchoolTiming_Click(sender, e);


        }



        void ClearGrids()
        {
            grdSectionDays.Columns.Clear();
            grdTeacherDays.Columns.Clear();
            grdSubjectDays.Columns.Clear();
            grdFromSubject.Columns.Clear();
          //  grdRoomDays.Columns.Clear();
          //  grdToRoom.Columns.Clear();
          //  grdFromRoom.Columns.Clear();
            grdToSchool.Columns.Clear();
            grdFromSchool.Columns.Clear();
            grdFromSection.Columns.Clear();
            grdToSection.Columns.Clear();
            grdFromTeacher.Columns.Clear();
            grdToTeacher.Columns.Clear();
        }

        private void grdRecessDuration_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void grdSectionDays_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDoneSectionDays.Focus();
            btnDoneSectionDays_Click(sender, e);
        }

        private void grdTeacherDays_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDoneTeacherDays.Focus();
            btnDoneTeacherDays_Click_1(sender, e);
        }

        private void grdSubjectDays_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnDoneSubjectDays.Focus();
            btnDoneSubjectDays_Click(sender, e);
        }

        private void grdRoomDays_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           // btnDoneRoomDays.Focus();
            btnDoneRoomDays_Click(sender, e);
        }



        private void btntlpSectionSave_Click(object sender, EventArgs e)
        {
            cmbSectionClass.Focus();
            if (cmbSection.SelectedValue != null)
            {
                if (GlobalVariabel.iSectionTimingId == 0)
                {
                    try
                    {
                        int iCol = 0;
                        int iRow = 0;
                        DomainContext objContext = new DomainContext(new ManageInstitute());
                        objContext.AddField(EntityMapper.SectionTiming.CLASSID, cmbSectionClass.SelectedValue);
                        objContext.AddField(EntityMapper.SectionTiming.SECTIONID, cmbSection.SelectedValue);
                        objContext.AddField(EntityMapper.SectionTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        objContext.AddRecord(EntityMapper.Entities.SECTIONTIMING);

                        for (int iLoop = 0; iLoop < grdFromSection.RowCount; iLoop++)
                        {
                            int iTo = 0;
                            int iFrom = 0;

                            objContext.AddField(EntityMapper.SectionDaysTiming.DAY, Convert.ToString(grdFromSection[0, iLoop].Value));
                            for (int iCount = 1; iCount < grdFromSection.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdFromSection[iCount, iRow].Value))
                                {

                                    objContext.AddField(EntityMapper.SectionDaysTiming.FIRSTPERIOD, Convert.ToDateTime(grdFromSection.Columns[iCount].HeaderText));
                                    objContext.AddField(EntityMapper.SectionDaysTiming.FPERIOD, Convert.ToInt32(iCount));
                                    iFrom++;
                                }


                            }

                            //if (iFrom == 0)
                            //{
                            //    MessageBox.Show("Please select section " + grdFromSection[0, iRow].Value.ToString() + "From Time.");
                            //    // grdFromSection.Focus();
                            //    return;
                            //}

                            for (int iCount = 1; iCount < grdToSection.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdToSection[iCount, iRow].Value))
                                {
                                    objContext.AddField(EntityMapper.SectionDaysTiming.LASTPERIOD, Convert.ToDateTime(grdToSection.Columns[iCount].HeaderText));
                                    objContext.AddField(EntityMapper.SectionDaysTiming.LPERIOD, Convert.ToInt32(iCount - 1));
                                    iTo++;
                                }

                            }

                            //if (iTo == 0)
                            //{
                            //    MessageBox.Show("Please select section " + grdToSection[0, iRow].Value.ToString() + "To Time.");
                            //    //   grdToSection.Focus();
                            //    return;
                            //}

                            iRow++;
                            objContext.AddRecord(EntityMapper.Entities.SECTIONDAYSTIMING);
                            objContext.Append();

                        }





                        objContext.Submit();

                        objContext.Insert(UseTransaction.YES);

                        GlobalVariabel.iSectionTimingId = Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID); //New Id store in txtId 
                        MessageBox.Show("New record created successfully....", "Edoft");

                        objContext.AddField(EntityMapper.SectionTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        grdSectionTiming.DataSource = objContext.Load(EntityMapper.Entities.SECTIONTIMING, DomainMapper.GET_SECTIONTIMING_BY_INITIALSETUPID);
                        //grdSectionTiming.Columns[0].Width = 330;
                        //grdSectionTiming.Columns[1].Width = 330;
                        grdSectionTiming.Columns[2].Visible = false;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }



                }
                else
                {

                    try
                    {
                        int iCol = 0;
                        int iRow = 0;
                        DomainContext objContext = new DomainContext(new ManageInstitute());
                        objContext.AddField(EntityMapper.SectionTiming.SECTIONTIMINGID, GlobalVariabel.iSectionTimingId);
                        objContext.AddField(EntityMapper.SectionTiming.CLASSID, cmbSectionClass.SelectedValue);
                        objContext.AddField(EntityMapper.SectionTiming.SECTIONID, cmbSection.SelectedValue);
                        objContext.AddField(EntityMapper.SectionTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        objContext.AddRecord(EntityMapper.Entities.SECTIONTIMING);
                        objContext.Submit();
                        objContext.Update(UseTransaction.YES);

                        objContext = null;
                        objContext = new DomainContext(new ManageInstitute());

                        objContext.AddField(EntityMapper.SectionDaysTiming.SECTIONTIMINGID, GlobalVariabel.iSectionTimingId);
                        objContext.Load(EntityMapper.Entities.SECTIONDAYSTIMING, DomainMapper.GET_SECTIONDAYSTIMING_BY_SECTIONTIMINGID);
                        if (objContext.BusinessObject.DataList.Count > 0)
                        {
                            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                            {
                                objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertSectionDaysTiming());
                                objContext.Submit();

                            }
                            objContext.Delete(UseTransaction.NO);
                        }

                        objContext = null;
                        objContext = new DomainContext(new ManageInstitute());
                        for (int iLoop = 0; iLoop < grdFromSection.RowCount; iLoop++)
                        {
                            int iTo = 0;
                            int iFrom = 0;
                            objContext.AddField(EntityMapper.SectionDaysTiming.SECTIONTIMINGID, GlobalVariabel.iSectionTimingId);
                            objContext.AddField(EntityMapper.SectionDaysTiming.DAY, Convert.ToString(grdFromSection[0, iLoop].Value));
                            for (int iCount = 1; iCount < grdFromSection.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdFromSection[iCount, iRow].Value))
                                {
                                    objContext.AddField(EntityMapper.SectionDaysTiming.FIRSTPERIOD, Convert.ToDateTime(grdFromSection.Columns[iCount].HeaderText));
                                    objContext.AddField(EntityMapper.SectionDaysTiming.FPERIOD, Convert.ToInt32(iCount));
                                    iFrom++;
                                }
                                //if (iFrom == 0)
                                //{
                                //    MessageBox.Show("Please select section " + grdFromSection[0, iRow].Value.ToString() + "To Time.");
                                //    grdFromSection.Focus();
                                //    return;
                                //}

                            }
                            for (int iCount = 1; iCount < grdToSection.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdToSection[iCount, iRow].Value))
                                {
                                    objContext.AddField(EntityMapper.SectionDaysTiming.LASTPERIOD, Convert.ToDateTime(grdToSection.Columns[iCount].HeaderText));
                                    objContext.AddField(EntityMapper.SectionDaysTiming.LPERIOD, Convert.ToInt32(iCount - 1));
                                    iTo++;
                                }

                            }
                            //if (iTo == 0)
                            //{
                            //    MessageBox.Show("Please select section " + grdToSection[0, iRow].Value.ToString() + "From Time.");
                            //    grdToSection.Focus();
                            //    return;
                            //}
                            iRow++;
                            objContext.AddRecord(EntityMapper.Entities.SECTIONDAYSTIMING);
                            objContext.Submit();
                            objContext.Insert(UseTransaction.YES);
                            //  objContext.Append();

                        }







                        MessageBox.Show("Record updated successfully....", "Edoft");
                        objContext.AddField(EntityMapper.SectionTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        grdSectionTiming.DataSource = objContext.Load(EntityMapper.Entities.SECTIONTIMING, DomainMapper.GET_SECTIONTIMING_BY_INITIALSETUPID);
                        //grdSectionTiming.Columns[0].Width = 330;
                        //grdSectionTiming.Columns[1].Width = 330;
                        grdSectionTiming.Columns[2].Visible = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }


                }

            }
            else
            {

                MessageBox.Show("Please add Section.");
            }
        }

        private void btnResetSectionDays_Click(object sender, EventArgs e)
        {
            GUIUtility.SchoolDays(grdSectionDays);
            btnDoneSectionDays_Click(sender, e);
        }

        private void btntlpTeacherSave_Click(object sender, EventArgs e)
        {
            grpTeacherParticular.Focus();
            if (cmbTeacher.SelectedValue != null)
            {

                if (GlobalVariabel.iTeacherTimingId == 0)
                {


                    try
                    {
                        int iCol = 0;
                        int iRow = 0;
                        DomainContext objContext = new DomainContext(new ManageInstitute());
                        objContext.AddField(EntityMapper.TeacherTiming.PERIODSPERDAY, numudTeacherPeriod.Value);
                        objContext.AddField(EntityMapper.TeacherTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        objContext.AddField(EntityMapper.TeacherTiming.TEACHERID, Convert.ToUInt32(cmbTeacher.SelectedValue));
                        objContext.AddRecord(EntityMapper.Entities.TEACHERTIMING);

                        for (int iLoop = 0; iLoop < grdFromTeacher.RowCount; iLoop++)
                        {
                            objContext.AddField(EntityMapper.TeacherAvailability.DAY, Convert.ToString(grdFromTeacher[0, iLoop].Value));
                            objContext.AddRecord(EntityMapper.Entities.TEACHERAVAILABILITY);
                            for (int iCount = 1; iCount < grdFromTeacher.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdFromTeacher[iCount, iLoop].Value))
                                {

                                    objContext.AddField(EntityMapper.TeacherAvailabilityDetail.PERIOD, Convert.ToString(iCount));
                                    objContext.AddRecord(EntityMapper.Entities.TEACHERAVAILABILITYDETAIL);
                                    objContext.Append();
                                }

                            }

                            objContext.Append();
                        }
                        if (grdTeacherSubject.RowCount > 0)
                        {

                            for (int iCount = 0; iCount < grdTeacherSubject.RowCount; iCount++)
                            {

                                objContext.AddField(EntityMapper.TeacherClassSubject.CLASSID, Convert.ToInt32(grdTeacherSubject[4, iCount].Value));
                                objContext.AddField(EntityMapper.TeacherClassSubject.SUBJECTID, Convert.ToInt32(grdTeacherSubject[5, iCount].Value));
                                objContext.AddField(EntityMapper.TeacherClassSubject.SECTIONID, Convert.ToInt32(grdTeacherSubject[6, iCount].Value));
                                objContext.AddRecord(EntityMapper.Entities.TEACHERCLASSSUBJECT);
                                objContext.Append();

                            }
                        }
                        else
                        {
                            MessageBox.Show("Please add Teacher's subject.");
                            btnDoneTeacherSubject.Focus();
                            return;
                        }

                        objContext.Submit();

                        objContext.Insert(UseTransaction.YES);

                        GlobalVariabel.iTeacherTimingId = Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID); //New Id store in txtId 
                        MessageBox.Show("New record created successfully....", "Edoft");

                        objContext.AddField(EntityMapper.TeacherTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        grdTeacherTimingList.DataSource = objContext.Load(EntityMapper.Entities.TEACHERTIMING, DomainMapper.GET_TEACHERTIMING_BY_INITIALSETUPID);
                        grdTeacherTimingList.Columns[0].Width = 330;
                        grdTeacherTimingList.Columns[1].Width = 330;
                        grdTeacherTimingList.Columns[2].Visible = false;

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }



                }

                else if (GlobalVariabel.iTeacherTimingId > 0)
                {

                    try
                    {
                        int iCol = 0;
                        int iRow = 0;
                        DomainContext objContext = new DomainContext(new ManageInstitute());
                        objContext.AddField(EntityMapper.TeacherTiming.TEACHERTIMINGID, Convert.ToInt32(GlobalVariabel.iTeacherTimingId));
                        objContext.AddField(EntityMapper.TeacherTiming.PERIODSPERDAY, numudTeacherPeriod.Value);
                        objContext.AddField(EntityMapper.TeacherTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        objContext.AddField(EntityMapper.TeacherTiming.TEACHERID, Convert.ToUInt32(cmbTeacher.SelectedValue));
                        objContext.AddRecord(EntityMapper.Entities.TEACHERTIMING);
                        objContext.Submit();
                        objContext.Update(UseTransaction.YES);





                        objContext = null;
                        objContext = new DomainContext(new ManageInstitute());

                        objContext.AddField(EntityMapper.TeacherAvailability.TEACHERTIMINGID, GlobalVariabel.iTeacherTimingId);
                        objContext.Load(EntityMapper.Entities.TEACHERAVAILABILITY, DomainMapper.GET_TEACHERAVAILABILITY_BY_TEACHERTIMINGID);

                        if (objContext.BusinessObject.DataList.Count > 0)
                        {
                            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                            {
                                objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertTeacherAvailability());
                                objContext.Submit();

                            }
                            objContext.Delete(UseTransaction.YES);

                        }
                        objContext = null;
                        objContext = new DomainContext(new ManageInstitute());



                        for (int iLoop = 0; iLoop < grdFromTeacher.RowCount; iLoop++)
                        {
                            objContext.AddField(EntityMapper.TeacherAvailability.DAY, Convert.ToString(grdFromTeacher[0, iLoop].Value));
                            objContext.AddField(EntityMapper.TeacherAvailability.TEACHERTIMINGID, GlobalVariabel.iTeacherTimingId);
                            objContext.AddRecord(EntityMapper.Entities.TEACHERAVAILABILITY);
                            for (int iCount = 1; iCount < grdFromTeacher.Columns.Count; iCount++)
                            {
                                if (Convert.ToBoolean(grdFromTeacher[iCount, iLoop].Value))
                                {
                                    objContext.AddField(EntityMapper.TeacherAvailabilityDetail.PERIOD, Convert.ToString(iCount));
                                    objContext.AddRecord(EntityMapper.Entities.TEACHERAVAILABILITYDETAIL);
                                    objContext.Append();
                                }
                            }
                            objContext.Submit();
                            objContext.Insert(UseTransaction.YES);


                        }






                        objContext = null;
                        objContext = new DomainContext(new ManageInstitute());
                        objContext.AddField(EntityMapper.TeacherClassSubject.TEACHERTIMINGID, GlobalVariabel.iTeacherTimingId);
                        objContext.Load(EntityMapper.Entities.TEACHERCLASSSUBJECT, DomainMapper.GET_TEACHERCLASSSUBJECT_BY_TEACHERTIMINGID1);
                        if (objContext.BusinessObject.DataList.Count > 0)
                        {

                            for (int iCount = 0; iCount < objContext.BusinessObject.DataList.Count; iCount++)
                            {
                                objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iCount].ConvertTeacherClassSubject());
                                objContext.Submit();
                            }
                            objContext.Delete(UseTransaction.NO);
                        }
                        objContext = null;

                        objContext = new DomainContext(new ManageInstitute());
                        if (grdTeacherSubject.RowCount > 0)
                        {
                            for (int iCount = 0; iCount < grdTeacherSubject.RowCount; iCount++)
                            {
                                objContext.AddField(EntityMapper.TeacherClassSubject.CLASSID, Convert.ToInt32(grdTeacherSubject[4, iCount].Value));
                                objContext.AddField(EntityMapper.TeacherClassSubject.SUBJECTID, Convert.ToInt32(grdTeacherSubject[5, iCount].Value));
                                objContext.AddField(EntityMapper.TeacherClassSubject.SECTIONID, Convert.ToInt32(grdTeacherSubject[6, iCount].Value));
                                objContext.AddField(EntityMapper.TeacherClassSubject.TEACHERTIMINGID, GlobalVariabel.iTeacherTimingId);
                                objContext.AddRecord(EntityMapper.Entities.TEACHERCLASSSUBJECT);
                                objContext.Submit();

                            }
                            objContext.Insert(UseTransaction.NO);
                        }





                        MessageBox.Show("Record updated successfully....", "Edoft");

                        objContext.AddField(EntityMapper.TeacherTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                        grdTeacherTimingList.DataSource = objContext.Load(EntityMapper.Entities.TEACHERTIMING, DomainMapper.GET_TEACHERTIMING_BY_INITIALSETUPID);
                        grdTeacherTimingList.Columns[0].Width = 330;
                        grdTeacherTimingList.Columns[1].Width = 330;
                        grdTeacherTimingList.Columns[2].Visible = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please add Teacher.");
            }
        }

        private void grdTeacherSubject_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private void btntlpRoomSave_Click(object sender, EventArgs e)
        //{
        //    grpRoomParticular.Focus();
        //    if (cmbRoom.SelectedValue != null)
        //    {
        //        if (GlobalVariabel.iRoomTimingId == 0)
        //        {
        //            try
        //            {


        //                DomainContext objContext = new DomainContext(new ManageInstitute());
        //                objContext.AddField(EntityMapper.RoomTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
        //                objContext.AddField(EntityMapper.RoomTiming.BUILDINGID, cmbBuilding.SelectedValue);
        //                objContext.AddField(EntityMapper.RoomTiming.FLOORID, cmbFloor.SelectedValue);
        //                objContext.AddField(EntityMapper.RoomTiming.ROOMID, cmbRoom.SelectedValue);
        //                objContext.AddRecord(EntityMapper.Entities.ROOMTIMING);

        //                for (int iLoop = 0; iLoop < grdFromRoom.RowCount; iLoop++)
        //                {
        //                    objContext.AddField(EntityMapper.RoomAvailability.DAY, Convert.ToString(grdFromRoom[0, iLoop].Value));
        //                    objContext.AddRecord(EntityMapper.Entities.ROOMAVAILABILITY);
        //                    for (int iCount = 1; iCount < grdFromRoom.Columns.Count; iCount++)
        //                    {
        //                        if (Convert.ToBoolean(grdFromRoom[iCount, iLoop].Value))
        //                        {

        //                            objContext.AddField(EntityMapper.RoomAvailabilityDetail.PERIOD, Convert.ToString(iCount));
        //                            objContext.AddRecord(EntityMapper.Entities.ROOMAVAILABILITYDETAIL);
        //                            objContext.Append();
        //                        }
        //                    }
        //                    objContext.Append();

        //                }
        //                if (grdClassRoom.RowCount > 0)
        //                {
        //                    for (int iLoop = 0; iLoop < grdClassRoom.RowCount; iLoop++)
        //                    {
        //                        objContext.AddField(EntityMapper.RoomFor.CLASSID, Convert.ToInt32(grdClassRoom[3, iLoop].Value));
        //                        objContext.AddField(EntityMapper.RoomFor.SECTIONID, Convert.ToInt32(grdClassRoom[4, iLoop].Value));
        //                        objContext.AddRecord(EntityMapper.Entities.ROOMFOR);
        //                        objContext.Append();

        //                    }
        //                }




        //                objContext.Submit();
        //                objContext.Insert(UseTransaction.YES);
        //                GlobalVariabel.iRoomTimingId = objContext.BusinessObject.ConvertManageInstitute().ID;
        //                MessageBox.Show("New record  created successfully....", "Edoft");
        //                objContext.AddField(EntityMapper.RoomTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
        //                grdRoomList.DataSource = objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_INITIALSETUPID);
        //                grdRoomList.Columns[0].Width = 220;
        //                grdRoomList.Columns[1].Width = 220;
        //                grdRoomList.Columns[2].Width = 220;
        //                grdRoomList.Columns[3].Visible = false;
        //            }

        //            catch (Exception ex)
        //            {
        //                MessageBox.Show(ex.Message);
        //            }
        //        }

        //        else if (GlobalVariabel.iRoomTimingId > 0)
        //        {
        //            try
        //            {

        //                DomainContext objContext = new DomainContext(new ManageInstitute());
        //                objContext.AddField(EntityMapper.RoomTiming.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //                objContext.AddField(EntityMapper.RoomTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
        //                objContext.AddField(EntityMapper.RoomTiming.BUILDINGID, cmbBuilding.SelectedValue);
        //                objContext.AddField(EntityMapper.RoomTiming.FLOORID, cmbFloor.SelectedValue);
        //                objContext.AddField(EntityMapper.RoomTiming.ROOMID, cmbRoom.SelectedValue);
        //                objContext.AddRecord(EntityMapper.Entities.ROOMTIMING);


        //                objContext.Submit();
        //                objContext.Update(UseTransaction.YES);

        //                objContext = null;
        //                objContext = new DomainContext(new ManageInstitute());

        //                objContext.AddField(EntityMapper.RoomAvailability.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //                objContext.Load(EntityMapper.Entities.ROOMAVAILABILITY, DomainMapper.GET_ROOMAVAILABILITY_BY_ROOMTIMINGID);

        //                if (objContext.BusinessObject.DataList.Count > 0)
        //                {
        //                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
        //                    {
        //                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertRoomAvailability());
        //                        objContext.Submit();

        //                    }
        //                    objContext.Delete(UseTransaction.YES);

        //                }
        //                objContext = null;
        //                objContext = new DomainContext(new ManageInstitute());



        //                for (int iLoop = 0; iLoop < grdFromRoom.RowCount; iLoop++)
        //                {
        //                    objContext.AddField(EntityMapper.RoomAvailability.DAY, Convert.ToString(grdFromRoom[0, iLoop].Value));
        //                    objContext.AddField(EntityMapper.RoomAvailability.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //                    objContext.AddRecord(EntityMapper.Entities.ROOMAVAILABILITY);
        //                    for (int iCount = 1; iCount < grdFromRoom.Columns.Count; iCount++)
        //                    {
        //                        if (Convert.ToBoolean(grdFromRoom[iCount, iLoop].Value))
        //                        {
        //                            objContext.AddField(EntityMapper.RoomAvailabilityDetail.PERIOD, Convert.ToString(iCount));
        //                            objContext.AddRecord(EntityMapper.Entities.ROOMAVAILABILITYDETAIL);
        //                            objContext.Append();
        //                        }
        //                    }
        //                    objContext.Submit();
        //                    objContext.Insert(UseTransaction.YES);


        //                }






        //                objContext = null;
        //                objContext = new DomainContext(new ManageInstitute());
        //                objContext.AddField(EntityMapper.RoomFor.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //                objContext.Load(EntityMapper.Entities.ROOMFOR, DomainMapper.GET_ROOMFOR_BY_ROOMTIMINGID1);
        //                if (objContext.BusinessObject.DataList.Count > 0)
        //                {
        //                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
        //                    {
        //                        objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertRoomFor());
        //                        objContext.Submit();

        //                    }
        //                    objContext.Delete(UseTransaction.NO);
        //                }

        //                objContext = null;
        //                objContext = new DomainContext(new ManageInstitute());
        //                if (grdClassRoom.RowCount > 0)
        //                {
        //                    for (int iLoop = 0; iLoop < grdClassRoom.RowCount; iLoop++)
        //                    {
        //                        objContext.AddField(EntityMapper.RoomFor.CLASSID, Convert.ToInt32(grdClassRoom[3, iLoop].Value));
        //                        objContext.AddField(EntityMapper.RoomFor.SECTIONID, Convert.ToInt32(grdClassRoom[4, iLoop].Value));
        //                        objContext.AddField(EntityMapper.RoomFor.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //                        objContext.AddRecord(EntityMapper.Entities.ROOMFOR);
        //                        objContext.Submit();

        //                    }
        //                    objContext.Insert(UseTransaction.NO);
        //                }

        //                MessageBox.Show("Record  updated successfully....", "Edoft");
        //                objContext.AddField(EntityMapper.RoomTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
        //                grdRoomList.DataSource = objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_INITIALSETUPID);
        //                grdRoomList.Columns[0].Width = 220;
        //                grdRoomList.Columns[1].Width = 220;
        //                grdRoomList.Columns[2].Width = 220;
        //                grdRoomList.Columns[3].Visible = false;
        //            }

        //            catch (Exception ex)
        //            {
        //                MessageBox.Show(ex.Message);
        //            }
        //        }

        //    }
        //    else
        //    {
        //        MessageBox.Show("Please add Room.");
        //    }
        //}

        private void btntlpSubjectSave_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grpSubjectParticular.Focus();

            if (cmbSubject.SelectedValue != null)
            {


                try
                {
                    if (tbcSubject.SelectedIndex == 2)
                    {
                        if (GlobalVariabel.iSubjectTimingId == 0)
                        {

                            objContext.AddField(EntityMapper.SubjectTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            objContext.AddField(EntityMapper.SubjectTiming.CLASSID, Convert.ToInt32(cmbSubjectClass.SelectedValue));
                            objContext.AddField(EntityMapper.SubjectTiming.SUBJECTID, Convert.ToInt32(cmbSubject.SelectedValue));
                            objContext.AddField(EntityMapper.SubjectTiming.SHORTNAME, Convert.ToString(txtShortSubjectName.Text));
                            objContext.AddField(EntityMapper.SubjectTiming.DOUBLEPERIOD, Convert.ToInt32(cmbDoublePeriod.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.PERWEEK, Convert.ToInt32(numudPeriodPerWeek.Value));
                            objContext.AddField(EntityMapper.SubjectTiming.FIRST, Convert.ToInt32(cmbFirst.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.BEFORE, Convert.ToInt32(cmbBefore.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.AFTER, Convert.ToInt32(cmbAfter.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.LAST, Convert.ToInt32(cmbLast.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.MAXOCCURANCE, Convert.ToString(numupdMaxOcc.Value));
                            objContext.AddRecord(EntityMapper.Entities.SUBJECTTIMING);

                            for (int iLoop = 0; iLoop < grdFromSubject.RowCount; iLoop++)
                            {
                                objContext.AddField(EntityMapper.SubjectAvailability.DAY, Convert.ToString(grdFromSubject[0, iLoop].Value));
                                objContext.AddRecord(EntityMapper.Entities.SUBJECTAVAILABILITY);

                                for (int iCount = 1; iCount < grdFromSubject.Columns.Count; iCount++)
                                {
                                    if (Convert.ToBoolean(grdFromSubject[iCount, iLoop].Value))
                                    {

                                        objContext.AddField(EntityMapper.SubjectAvailabilityDetail.PERIOD, Convert.ToString(iCount));
                                        objContext.AddRecord(EntityMapper.Entities.SUBJECTAVAILABILITYDETAIL);
                                        objContext.Append();
                                    }
                                }
                                objContext.Append();

                            }

                            objContext.Submit();
                            objContext.Insert(UseTransaction.YES);
                            GlobalVariabel.iSubjectTimingId = objContext.BusinessObject.ConvertManageInstitute().ID;
                            MessageBox.Show("New record  created successfully....", "Edoft");

                            objContext.AddField(EntityMapper.SubjectTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            grdSublectList.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTTIMING, DomainMapper.GET_SUBJECTTIMING_BY_INITIALSETUPID);
                            grdSublectList.Columns[0].Width = 221;
                            grdSublectList.Columns[1].Width = 221;
                            grdSublectList.Columns[2].Width = 221;
                            grdSublectList.Columns[3].Visible = false;

                        }

                        else if (GlobalVariabel.iSubjectTimingId > 0)
                        {

                            objContext.AddField(EntityMapper.SubjectTiming.SUBJECTTIMINGID, GlobalVariabel.iSubjectTimingId);
                            objContext.AddField(EntityMapper.SubjectTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            objContext.AddField(EntityMapper.SubjectTiming.CLASSID, Convert.ToInt32(cmbSubjectClass.SelectedValue));
                            objContext.AddField(EntityMapper.SubjectTiming.SUBJECTID, Convert.ToInt32(cmbSubject.SelectedValue));
                            objContext.AddField(EntityMapper.SubjectTiming.SHORTNAME, Convert.ToString(txtShortSubjectName.Text));
                            objContext.AddField(EntityMapper.SubjectTiming.DOUBLEPERIOD, Convert.ToInt32(cmbDoublePeriod.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.PERWEEK, Convert.ToInt32(numudPeriodPerWeek.Value));
                            objContext.AddField(EntityMapper.SubjectTiming.FIRST, Convert.ToInt32(cmbFirst.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.BEFORE, Convert.ToInt32(cmbBefore.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.AFTER, Convert.ToInt32(cmbAfter.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.LAST, Convert.ToInt32(cmbLast.SelectedIndex));
                            objContext.AddField(EntityMapper.SubjectTiming.MAXOCCURANCE, Convert.ToString(numupdMaxOcc.Value));
                            objContext.AddRecord(EntityMapper.Entities.SUBJECTTIMING);
                            objContext.Submit();
                            objContext.Update(UseTransaction.YES);



                            objContext = null;
                            objContext = new DomainContext(new ManageInstitute());

                            objContext.AddField(EntityMapper.SubjectAvailability.SUBJECTTIMINGID, GlobalVariabel.iSubjectTimingId);
                            objContext.Load(EntityMapper.Entities.SUBJECTAVAILABILITY, DomainMapper.GET_SUBJECTAVAILABILITY_BY_SUBJECTTIMINGID);

                            if (objContext.BusinessObject.DataList.Count > 0)
                            {
                                for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                                {
                                    objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertSubjectAvailability());
                                    objContext.Submit();
                                }
                                objContext.Delete(UseTransaction.NO);
                            }


                            objContext = null;
                            objContext = new DomainContext(new ManageInstitute());



                            for (int iLoop = 0; iLoop < grdFromSubject.RowCount; iLoop++)
                            {
                                objContext.AddField(EntityMapper.SubjectAvailability.DAY, Convert.ToString(grdFromSubject[0, iLoop].Value));
                                objContext.AddField(EntityMapper.SubjectAvailability.SUBJECTTIMINGID, GlobalVariabel.iSubjectTimingId);
                                objContext.AddRecord(EntityMapper.Entities.SUBJECTAVAILABILITY);
                                for (int iCount = 1; iCount < grdFromSubject.Columns.Count; iCount++)
                                {
                                    if (Convert.ToBoolean(grdFromSubject[iCount, iLoop].Value))
                                    {
                                        objContext.AddField(EntityMapper.SubjectAvailabilityDetail.PERIOD, Convert.ToString(iCount));
                                        objContext.AddRecord(EntityMapper.Entities.SUBJECTAVAILABILITYDETAIL);
                                        objContext.Append();
                                    }
                                }
                                objContext.Submit();
                                objContext.Insert(UseTransaction.YES);


                            }



                            MessageBox.Show("Record  updated successfully....", "Edoft");

                            objContext.AddField(EntityMapper.SubjectTiming.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                            grdSublectList.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTTIMING, DomainMapper.GET_SUBJECTTIMING_BY_INITIALSETUPID);
                            grdSublectList.Columns[0].Width = 221;
                            grdSublectList.Columns[1].Width = 221;
                            grdSublectList.Columns[2].Width = 221;
                            grdSublectList.Columns[3].Visible = false;


                        }
                    }
                    else if (tbcSubject.SelectedIndex == 3)
                    {
                        if (lstSubjectRelation.Items.Count > 1)
                        {


                            Hashtable objHash = new Hashtable();
                            ArrayList objList = new ArrayList();

                            if (GlobalVariabel.iSubjectRelationId == 0)
                            {

                                objContext.AddField(EntityMapper.SubjectRelation.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                                objContext.AddField(EntityMapper.SubjectRelation.CLASSID, Convert.ToInt32(cmbSubjectrelationClass.SelectedValue));
                                foreach (Control ctr in grpSubjectGroup.Controls)
                                {
                                    RadioButton rdtTemp = ctr as RadioButton;
                                    if (rdtTemp != null)
                                    {
                                        if (rdtTemp.Checked)
                                        {
                                            objContext.AddField(EntityMapper.SubjectRelation.QUESTIONNO, Convert.ToInt32(rdtTemp.Tag));
                                        }
                                    }

                                }
                                objContext.AddRecord(EntityMapper.Entities.SUBJECTRELATION);
                                for (int i = 0; i < lstSubject.Items.Count; i++)
                                {

                                    lstSubject.SelectedIndex = i;
                                    if (lstSubjectRelation.Items.Contains(lstSubject.SelectedItem))
                                    {
                                        objContext.AddField(EntityMapper.SubjectRelationDetail.SUBJECTID, lstSubject.SelectedValue);

                                        objContext.AddRecord(EntityMapper.Entities.SUBJECTRELATIONDETAIL);
                                        objContext.Append();
                                    }
                                }


                                objContext.Submit();
                                objContext.Insert(UseTransaction.YES);
                                GlobalVariabel.iSubjectRelationId = objContext.BusinessObject.ConvertManageInstitute().ID;
                                MessageBox.Show("New record  created successfully....", "Edoft");
                                objContext.AddField(EntityMapper.SubjectRelation.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                                grdSubjectGroupList.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTRELATION, DomainMapper.GET_SUBJECTRELATION_BY_INITIALSETUPID);
                                grdSubjectGroupList.Columns[0].Width = 665;
                                grdSubjectGroupList.Columns[1].Visible = false;
                            }

                            else if (GlobalVariabel.iSubjectRelationId > 0)
                            {


                                objContext = new DomainContext(new ManageInstitute());
                                objContext.AddField(EntityMapper.SubjectRelation.SUBJECTRELATIONID, GlobalVariabel.iSubjectRelationId);
                                objContext.AddField(EntityMapper.SubjectRelation.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
                                objContext.AddField(EntityMapper.SubjectRelation.CLASSID, Convert.ToInt32(cmbSubjectrelationClass.SelectedValue));
                                foreach (Control ctr in grpSubjectGroup.Controls)
                                {
                                    RadioButton rdtTemp = ctr as RadioButton;
                                    if (rdtTemp != null)
                                    {
                                        if (rdtTemp.Checked)
                                        {
                                            objContext.AddField(EntityMapper.SubjectRelation.QUESTIONNO, Convert.ToInt32(rdtTemp.Tag));
                                        }
                                    }

                                }
                                objContext.AddRecord(EntityMapper.Entities.SUBJECTRELATION);
                                objContext.Submit();
                                objContext.Update(UseTransaction.NO);
                                GlobalVariabel.iSubjectRelationId = objContext.BusinessObject.ConvertManageInstitute().ID;
                                objContext = null;

                                objContext = new DomainContext(new ManageInstitute());
                                objContext.AddField(EntityMapper.SubjectRelationDetail.SUBJECTRELATIONID, GlobalVariabel.iSubjectRelationId);
                                objContext.Load(EntityMapper.Entities.SUBJECTRELATIONDETAIL, DomainMapper.GET_SUBJECTRELATIONDETAIL_BY_SUBJECTRELATIONID);
                                for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                                {
                                    objContext.AddDeleteEntity(objContext.BusinessObject.DataList[iLoop].ConvertSubjectRelationDetail());
                                    objContext.Submit();
                                }

                                objContext.Delete(UseTransaction.NO);
                                objContext = null;
                                objContext = new DomainContext(new ManageInstitute());
                                lstSubjectRelation.ValueMember = "SubjectId";



                                for (int i = 0; i < lstSubject.Items.Count; i++)
                                {

                                    lstSubject.SelectedIndex = i;


                                    //   MessageBox.Show(lstSubjectRelation.Items[i].ToString());


                                    if (lstSubjectRelation.Items.Contains(lstSubject.SelectedItem))
                                    {
                                        objContext.AddField(EntityMapper.SubjectRelationDetail.SUBJECTID, Convert.ToInt32(lstSubject.SelectedValue));
                                        objContext.AddField(EntityMapper.SubjectRelationDetail.SUBJECTRELATIONID, GlobalVariabel.iSubjectRelationId);
                                        objContext.AddRecord(EntityMapper.Entities.SUBJECTRELATIONDETAIL);
                                        objContext.Submit();
                                    }

                                }



                                objContext.Insert(UseTransaction.NO);

                                MessageBox.Show("Record  updated successfully....", "Edoft");

                            }
                        }


                        else
                        {

                            MessageBox.Show("It could not be save.Subject group  must have more than one subject.");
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
            else
            {
                MessageBox.Show("Please add Subject.");
            }
        }

        private void cmbSubjectrelationClass_SelectionChangeCommitted(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                lstSubjectRelation.DataSource = null;
                lstSubjectRelation.Items.Clear();
                objContext.AddField(EntityMapper.Subject.CLASSID, Convert.ToInt32(cmbSubjectrelationClass.SelectedValue));

                lstSubject.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_CLASSID);

                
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

        private void dtpkFromTime_ValueChanged(object sender, EventArgs e)
        {
            if (dtpkFromTime.Value < dtpkToTime.Value)
            {
                btnDoneInitialSetup_Click(sender, e);
            }
            else
            {
                MessageBox.Show("'From Time' must be less than 'To Time'.");
                dtpkFromTime.Value = dtpkFrom;
            }
        }

        private void grdRecessDuration_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            Regex regex = new Regex("^[0-9]*$");
            if (regex.IsMatch(Convert.ToString(grdRecessDuration[e.ColumnIndex, e.RowIndex].Value)))
            {
                btnDoneRecessDuration_Click(sender, e);

            }
            else
            {
                MessageBox.Show("Invalid No");
                grdRecessDuration[e.ColumnIndex, e.RowIndex].Value = "";
            }


        }

        private void tbcSection_SelectedIndexChanged_1(object sender, EventArgs e)
        {

            if (tbcSection.SelectedIndex == 1)
            {
                // panTool.Hide();
                tlpSection.Enabled = true;
                if (GlobalVariabel.iSectionTimingId != 0)
                {
                    GUIUtility.LoadSectionTiming();
                }
            }
            else if (tbcSection.SelectedIndex == 0)
            {
                //  panTool.Show();
                tlpSection.Enabled = false;
            }
        }

        private void grdSectionTiming_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            iGridRowIndex = e.RowIndex;
        }

        private void grdTeacherTimingList_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            iGridRowIndex = e.RowIndex;
        }

        private void grdSublectList_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            iGridRowIndex = e.RowIndex;
        }

        private void grdSubjectGroupList_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            iGridRowIndex = e.RowIndex;
        }

        private void grdSectionTiming_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSectionTiming.RowCount > 0)
            {
                //  GlobalVariabel.iSectionTimingId = Convert.ToInt32(grdSectionTiming[2, e.RowIndex].Value);
                GUIUtility.LoadSectionTiming();
            }
        }

        private void grdTeacherTimingList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdTeacherTimingList.RowCount > 0)
            {
                //  GlobalVariabel.iTeacherTimingId = Convert.ToInt32(grdTeacherTimingList[2, e.RowIndex].Value);
                GUIUtility.LoadTeacherTiming();
            }
        }

        private void grdSublectList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSublectList.RowCount > 0)
            {
                //   GlobalVariabel.iSubjectTimingId = Convert.ToInt32(grdSublectList[3, e.RowIndex].Value);
                GUIUtility.LoadSubjectTiming();
            }
        }

        private void grdSubjectGroupList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSubjectGroupList.RowCount > 0)
            {

                //  GlobalVariabel.iSubjectRelationId = Convert.ToInt32(grdSubjectGroupList[1, e.RowIndex].Value);
                GUIUtility.LoadSubjectGroup();
            }
        }

        //private void grdRoomList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        //{
        //    // GlobalVariabel.iRoomTimingId = Convert.ToInt32(grdRoomList[3, e.RowIndex].Value);
        //    GUIUtility.LoadRoomTiming();

        //}

        private void btntlpSectionSaveAsNew_Click(object sender, EventArgs e)
        {
            GlobalVariabel.iSectionTimingId = 0;
            btntlpSectionSave_Click(sender, e);
        }

        private void btntlpTeacherSaveAsNew_Click(object sender, EventArgs e)
        {
            GlobalVariabel.iTeacherTimingId = 0;
            btntlpTeacherSave_Click(sender, e);
        }

        private void btntlpSubjectSaveAsNew_Click(object sender, EventArgs e)
        {
            if (tbcSubject.SelectedIndex == 2)
            {
                GlobalVariabel.iSubjectTimingId = 0;
            }
            else if (tbcSubject.SelectedIndex == 3)
            {
                GlobalVariabel.iSubjectRelationId = 0;
            }
            btntlpSubjectSave_Click(sender, e);
        }

        //private void btntlpRoomSaveAsNew_Click(object sender, EventArgs e)
        //{
        //    GlobalVariabel.iRoomTimingId = 0;
        //    btntlpRoomSave_Click(sender, e);
        //}

        private void grdSectionTiming_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            GlobalVariabel.iSectionTimingId = Convert.ToInt32(grdSectionTiming[2, e.RowIndex].Value);
        }

        private void grdTeacherTimingList_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            GlobalVariabel.iTeacherTimingId = Convert.ToInt32(grdTeacherTimingList[2, e.RowIndex].Value);
        }

        private void grdSublectList_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            GlobalVariabel.iSubjectTimingId = Convert.ToInt32(grdSublectList[3, e.RowIndex].Value);
        }

        private void grdSubjectGroupList_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            GlobalVariabel.iSubjectRelationId = Convert.ToInt32(grdSubjectGroupList[1, e.RowIndex].Value);
        }

        //private void grdRoomList_CellEnter(object sender, DataGridViewCellEventArgs e)
        //{
        //    GlobalVariabel.iRoomTimingId = Convert.ToInt32(grdRoomList[3, e.RowIndex].Value);
        //}

        private void cmbSubject_TextChanged(object sender, EventArgs e)
        {
            if (cmbSubject.Items.Count > 0)
            {
                txtShortSubjectName.Text = cmbSubject.Text.Substring(0, 2);
            }

        }

        private void cmbTeacherClassSubject_SelectedValueChanged_1(object sender, EventArgs e)
        {
            if (cmbTeacherClassSubject.Items.Count > 0)
            {
                DomainContext objContext = new DomainContext(new ManageInstitute());

                try
                {
                    cmbTeacherSection.ValueMember = EntityMapper.Section.SECTIONID;
                    cmbTeacherSection.DisplayMember = EntityMapper.Section.SECTIONNAME;
                    objContext.AddField(EntityMapper.Section.CLASSESID, cmbTeacherClassSubject.SelectedValue);
                    cmbTeacherSection.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSESID);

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

        private void cmbTeacherSection_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (cmbTeacherSection.Items.Count > 0)
            //{
            //    DomainContext objContext = new DomainContext(new ManageInstitute());

            //    try
            //    {
            //        cmbTeacherSubject.ValueMember = EntityMapper.Subject.SUBJECTID;
            //        cmbTeacherSubject.DisplayMember = EntityMapper.Subject.SUBJECTNAME;
            //        objContext.AddField(EntityMapper.Subject.CLASSID, cmbTeacherClassSubject.SelectedValue);
            //        cmbTeacherSubject.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_CLASSID);

            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.Message);
            //    }
            //    finally
            //    {
            //        objContext = null;
            //    }
            //}
        }

        private void btnClearTeacherSubject_Click(object sender, EventArgs e)
        {
            grdTeacherSubject.Rows.Clear();
        }

        //private void btnClearAllHomeRoom_Click(object sender, EventArgs e)
        //{
        //    grdClassRoom.Rows.Clear();
        //}

        private void btnRoomT_Click(object sender, EventArgs e)
        {
            //  GUIUtility.GenerateMaster();
            frmTimetablePopup objfrmTimetablePopup = new frmTimetablePopup();
            GUIUtility.CompileRooms();
            //objfrmTimetablePopup.ShowDialog();

        }

        private void btnMasterT_Click(object sender, EventArgs e)
        {
            //  GUIUtility.GenerateMaster();


        }

        //private void btnTest_Click(object sender, EventArgs e)
        //{
        //    frmTest objfrmTest = new frmTest();
        //    objfrmTest.ShowDialog();
        //}

        private void btnCompile_Click(object sender, EventArgs e)
        {
            grd2 objfrm = new grd2();
            objfrm.Show();
        }
        private void btnDeleteSetup_Click(object sender, EventArgs e)
        {
            DALDataContext objContext = new DALDataContext();
            try
            {
                objContext.SP_DeleteTimetableSetup(GlobalVariabel.iTimetableSetupId); GlobalVariabel.iTimetableSetupId = 0; btnDeleteSetup.Enabled = false;
                MessageBox.Show("Timetable setup deleted successfully!!");

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                objContext = null;
            }

        }

        private void cmbDoublePeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDoublePeriod.Text == "Yes")
            {
                numupdMaxOcc.Minimum = 2;
                numupdMaxOcc.Maximum = numudPeriods.Value;
                numupdMaxOcc.Value = 2;
            }
            else
            {
                numupdMaxOcc.Maximum = numudPeriods.Value;
                numupdMaxOcc.Minimum = 1;
                numupdMaxOcc.Value = 1;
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

        private void grdSchoolDays_Paint(object sender, PaintEventArgs e)
        {
            //Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
            //   e.ClipRectangle, Color.Transparent, Color.Transparent,
            //   System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            //e.Graphics.FillRectangle(gradientBrush, e.ClipRectangle);
            //gradientBrush.Dispose();
        }

        private void grpSchoolDays_Paint(object sender, PaintEventArgs e)
        {
            //Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
            //   e.ClipRectangle, Color.AliceBlue, Color.Silver,
            //   System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            //e.Graphics.FillRectangle(gradientBrush, e.ClipRectangle);
            //gradientBrush.Dispose();
        }

        private void tlpInitialSetup_Paint(object sender, PaintEventArgs e)
        {
            Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
               e.ClipRectangle, Color.FromArgb(220, 235, 254), Color.FromArgb(177, 211, 255),
               System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(gradientBrush, e.ClipRectangle);
            gradientBrush.Dispose();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
               e.ClipRectangle, Color.AliceBlue, Color.Silver,
               System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(gradientBrush, e.ClipRectangle);
            gradientBrush.Dispose();
        }

        private void tbpInitialSetup_ParentChanged(object sender, EventArgs e)
        {

        }

        private void btnCompile_Click_1(object sender, EventArgs e)
        {

        }

        private void tbcTimetable_SelectedIndexChanged(object sender, EventArgs e)
        {
            MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
            if (tbcTimetable.SelectedIndex == 1)
            {


                //objfrm.spltPanelMiddle.Panel2Collapsed = true;
                //objfrm.penRightSide.Visible = false;
                //this.WindowState = FormWindowState.Maximized;
                panConstrain.Enabled = true;
            }
            else
            {


                //if (tbcTimetable.SelectedIndex == 4)
                //{
                //    masterToolStripMenuItem_Click(sender, e);
                //}

                //objfrm.spltPanelMiddle.Panel2Collapsed = false;
                //objfrm.penRightSide.Visible = true;
                //this.WindowState = FormWindowState.Maximized;
                panConstrain.Enabled = false;
            }
        }

        private void tblMonday_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {



            if (e.RowIndex != -1)
            {
                // fill gradient background
                Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                e.CellBounds, Color.White, Color.AliceBlue,
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                gradientBrush.Dispose();

                //// paint rest of cell
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                DataGridViewPaintParts.ContentForeground);
                e.Handled = true;

            }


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
        private void grd_CellPainting1(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                if (e.ColumnIndex != 0)
                {
                    // fill gradient background
                    Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    e.CellBounds, Color.White, Color.AliceBlue,
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                    e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                    gradientBrush.Dispose();

                    //// paint rest of cell
                    e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                    DataGridViewPaintParts.ContentForeground);
                    e.Handled = true;
                }

                else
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
        private void tblSection_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {

            {
                if (e.RowIndex != -1)
                {
                    // fill gradient background
                    Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    e.CellBounds, Color.FromArgb(220, 235, 254), Color.FromArgb(177, 211, 255),
                    System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal);
                    e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                    gradientBrush.Dispose();

                    //// paint rest of cell
                    e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                    DataGridViewPaintParts.ContentForeground);
                    e.Handled = true;

                }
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



        private void tbl_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                //iRow = e.RowIndex;
                //iCol = e.ColumnIndex;
                tblSection[0, e.RowIndex].Selected = true;
                tblSection[0, e.RowIndex].Style.Font = new Font("Arial", 8, FontStyle.Bold);
                // iCol = e.ColumnIndex;
                // iRow = e.RowIndex;
                //int id = -1;
                switch (((Control)sender).Name)
                {
                    case "tblMonday":
                        {
                            id = Convert.ToInt32(tblMonday[e.ColumnIndex, e.RowIndex].Tag);
                            tblMonday.Columns[e.ColumnIndex].HeaderText = "[" + tblMonday.Columns[e.ColumnIndex].HeaderText + "]";
                            lblMonday.Image = global::EdoftExpress.Properties.Resources.GridHeader;

                            break;
                        }
                    case "tblTuesday":
                        {
                            id = Convert.ToInt32(tblTuesday[e.ColumnIndex, e.RowIndex].Tag);
                            tblTuesday.Columns[e.ColumnIndex].HeaderText = "[" + tblTuesday.Columns[e.ColumnIndex].HeaderText + "]";
                            lblTuesday.Image = global::EdoftExpress.Properties.Resources.GridHeader;
                            break;
                        }

                    case "tblWednesday":
                        {
                            id = Convert.ToInt32(tblWednesday[e.ColumnIndex, e.RowIndex].Tag);
                            tblWednesday.Columns[e.ColumnIndex].HeaderText = "[" + tblWednesday.Columns[e.ColumnIndex].HeaderText + "]";
                            lblWednesday.Image = global::EdoftExpress.Properties.Resources.GridHeader;
                            break;
                        }

                    case "tblThursday":
                        {
                            id = Convert.ToInt32(tblThursday[e.ColumnIndex, e.RowIndex].Tag);
                            tblThursday.Columns[e.ColumnIndex].HeaderText = "[" + tblThursday.Columns[e.ColumnIndex].HeaderText + "]";
                            lblThursday.Image = global::EdoftExpress.Properties.Resources.GridHeader;
                            break;
                        }

                    case "tblFriday":
                        {
                            id = Convert.ToInt32(tblFriday[e.ColumnIndex, e.RowIndex].Tag);
                            tblFriday.Columns[e.ColumnIndex].HeaderText = "[" + tblFriday.Columns[e.ColumnIndex].HeaderText + "]";
                            lblFriday.Image = global::EdoftExpress.Properties.Resources.GridHeader;
                            break;
                        }

                    case "tblSaturday":
                        {
                            id = Convert.ToInt32(tblSaturday[e.ColumnIndex, e.RowIndex].Tag);
                            tblSaturday.Columns[e.ColumnIndex].HeaderText = "[" + tblSaturday.Columns[e.ColumnIndex].HeaderText + "]";
                            lblSaturday.Image = global::EdoftExpress.Properties.Resources.GridHeader;
                            break;
                        }
                    case "tblSunday":
                        {
                            id = Convert.ToInt32(tblSunday[e.ColumnIndex, e.RowIndex].Tag);
                            tblSunday.Columns[e.ColumnIndex].HeaderText = "[" + tblSunday.Columns[e.ColumnIndex].HeaderText + "]";
                            lblSunday.Image = global::EdoftExpress.Properties.Resources.GridHeader;
                            break;
                        }
                }


                var Result = (from oD in objList
                              where oD.Id == id
                              select oD).Single();

                if (Result!=null)
                {
                    lblTeacher.Text = "" + Result.Teacher;
                    lblClassroom.Text = "" + Result.Class + Result.Section;
                    lblSubject.Text = "" + Result.Subject;
                    lblSections.Text = "" + Result.Class + Result.Section;
                    lblDay.Text = "" + Result.Day;
                    lblPeriod.Text = "Period " + Result.Period;

                }


            }

            catch (Exception ex)
            {

            }







        }

        private void tblMonday_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {









        }
        private void tblMonday_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void tbl_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                DataGridView grd = (DataGridView)sender;
                tblSection[0, e.RowIndex].Selected = false;
                tblSection[0, e.RowIndex].Style.Font = new Font("Arial", 7, FontStyle.Regular);
                grd.Columns[e.ColumnIndex].HeaderText = "" + (e.ColumnIndex + 1);
                lblMonday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
                lblTuesday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
                lblWednesday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
                lblThursday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
                lblFriday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
                lblSaturday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;
                lblSunday.Image = global::EdoftExpress.Properties.Resources.GridHeader1;





                lblTeacher.Text = "";
                lblClassroom.Text = "";
                lblSubject.Text = "";
                lblSections.Text = "";
                lblDay.Text = "";
                lblPeriod.Text = "";
            }
            catch (Exception ex)
            {

            }
        }

        private void grd_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (e.ColumnIndex != 0)
                {
                    DataGridView grd = (DataGridView)sender;
                    grd.Columns[e.ColumnIndex].HeaderText = "[" + e.ColumnIndex + "]";
                    grd[0, e.RowIndex].Style.Font = new Font("Arial", 8, FontStyle.Bold);
                    id = Convert.ToInt32(grd[e.ColumnIndex, e.RowIndex].Tag);

                    var Result = (from oD in objList
                                  where oD.Id == id
                                  select oD).ToList();



                    foreach (var obj in Result)
                    {
                        //contextMenuStrip.Items.Clear();
                        //contextMenuStrip.Items.Add("Day: " + obj.Day);
                        //contextMenuStrip.Items.Add("Period: " + obj.Period);
                        //contextMenuStrip.Items.Add("Class: " + obj.Class + obj.Section);
                        //contextMenuStrip.Items.Add("Teacher: " + obj.Teacher);
                        //contextMenuStrip.Items.Add("Subject: " + obj.Subject);
                        lblTeacher.Text = "" + obj.Teacher;
                        lblClassroom.Text = "" + obj.Class + obj.Section;
                        lblSubject.Text = "" + obj.Subject;
                        lblSections.Text = "" + obj.Class + obj.Section;
                        lblDay.Text = "" + obj.Day;
                        lblPeriod.Text = "Period " + obj.Period;




                    }
                }




            }
            catch (Exception ex)
            {

            }

        }

        private void grd_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex != 0)
                {
                    DataGridView grd = (DataGridView)sender;
                    grd.Columns[e.ColumnIndex].HeaderText = "" + e.ColumnIndex;
                    grd[0, e.RowIndex].Style.Font = new Font("Arial", 7, FontStyle.Regular);


                    lblTeacher.Text = "";
                    lblClassroom.Text = "";
                    lblSubject.Text = "";
                    lblSections.Text = "";
                    lblDay.Text = "";
                    lblPeriod.Text = "";

                }
            }
            catch (Exception ex)
            {

            }
        }

        private void GenerateTimetable_Click(object sender, EventArgs e)
        {
            if (Generate)
            {
                tbcMain.Enabled = false;
                tbcTimetable.Enabled = false;
                TimetableProgress.Show();



                tblSection.Rows.Clear();
                tblMonday.Rows.Clear();
                tblMonday.Columns.Clear();
                tblTuesday.Rows.Clear();
                tblTuesday.Columns.Clear();
                tblWednesday.Rows.Clear();
                tblWednesday.Columns.Clear();
                tblThursday.Rows.Clear();
                tblThursday.Columns.Clear();
                tblFriday.Rows.Clear();
                tblFriday.Columns.Clear();
                tblSaturday.Rows.Clear();
                tblSaturday.Columns.Clear();
                tblSunday.Rows.Clear();
                tblSunday.Columns.Clear();
                backWorker.RunWorkerAsync();


            }
        }

        private void ResetTimetable_Click(object sender, EventArgs e)
        {
            // tblSection.Rows.Clear();
            // //tblSection.Columns.Clear();
            // tblMonday.Rows.Clear();
            //// tblMonday.Columns.Clear();
            // tblTuesday.Rows.Clear();
            //// tblTuesday.Columns.Clear();
            // tblWednesday.Rows.Clear();
            // //tblWednesday.Columns.Clear();
            // tblThursday.Rows.Clear();
            // //tblThursday.Columns.Clear();
            // tblFriday.Rows.Clear();
            // //tblFriday.Columns.Clear();
            // tblSaturday.Rows.Clear();
            // //tblSaturday.Columns.Clear();
            // tblSunday.Rows.Clear();
            // //tblSunday.Columns.Clear();
            tblMonday.DataSource = null;

            // Assign();
        }

        private void SaveTimetable_Click(object sender, EventArgs e)
        {
            
            DALDataContext objContext = new DALDataContext();
            MasterTimetable objMasterTimetable = new MasterTimetable();
            MasterTimetableDetail objMasterTimetableDetail = new MasterTimetableDetail();
            try
            {

                    objMasterTimetable.TimetableSetupId = GlobalVariabel.iTimetableSetupId;
                    objMasterTimetable.MaxPeriod =Convert.ToInt32(numudPeriods.Value);
                    foreach (var obj in objList)
                    {
                        objMasterTimetableDetail = new MasterTimetableDetail();
                        objMasterTimetableDetail.Class = obj.Class;
                        objMasterTimetableDetail.Day = obj.Day;
                        objMasterTimetableDetail.Period = obj.Period;
                        objMasterTimetableDetail.Section = obj.Section;
                        objMasterTimetableDetail.ShortName = obj.ShortName;
                        objMasterTimetableDetail.Subject = obj.Subject;
                        objMasterTimetableDetail.Teacher = obj.Teacher;
                        objMasterTimetableDetail.Id = obj.Id;
                        objMasterTimetableDetail.TeacherTimingId = obj.TeacherTimingId;
                        objMasterTimetableDetail.SubjectTimingId = obj.SubjectTimingId;
                        objMasterTimetableDetail.SectionTimingId = obj.SectionTimingId;
                        objMasterTimetableDetail.RoomTimingId = obj.RoomTimingId;
                        objMasterTimetableDetail.Active = true;
                        objMasterTimetableDetail.CreatedBy = "Anonymous";
                        objMasterTimetableDetail.CreatedOn = DateTime.Today;
                        objMasterTimetableDetail.ModifiedBy = "Anonymous";
                        objMasterTimetableDetail.ModifiedOn = DateTime.Today;
                        objMasterTimetable.MasterTimetableDetails.Add(objMasterTimetableDetail);
                    }
                    objContext.MasterTimetables.InsertOnSubmit(objMasterTimetable);
                    objContext.SubmitChanges();

                    grdTimetableList.DataSource = objContext.MasterTimetables.Where(t => t.TimetableSetupId == GlobalVariabel.iTimetableSetupId).Select(s => s);

            

            }
            catch (Exception ex)
            {

            }
            finally
            {
                objContext = null;
            }

            
                           
        }

        private void tbcTimetable_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font TabFont;


            Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                      e.Bounds, Color.FromArgb(115, 183, 235), Color.White,
                      System.Drawing.Drawing2D.LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(gradientBrush, e.Bounds);

            Brush ForeBrush = new SolidBrush(Color.Black);//Set foreground color
            if (e.Index == this.tbcTimetable.SelectedIndex)
            {
                TabFont = new Font(e.Font, FontStyle.Bold);
                //ForeBrush = Brushes.SandyBrown;
            }
            else
            {
                TabFont = e.Font;
            }
            string TabName = this.tbcTimetable.TabPages[e.Index].Text;
            StringFormat sf = new StringFormat();
            //  sf.Alignment = StringAlignment.Far;
            //  e.Graphics.FillRectangle(gradientBrush, e.Bounds);

            Rectangle r = e.Bounds;
            r = new Rectangle(r.X, r.Y + 3, r.Width, r.Height - 3);
            e.Graphics.DrawString(TabName, TabFont, ForeBrush, r, sf);

            sf.Dispose();
            if (e.Index == this.tbcTimetable.SelectedIndex)
            {
                TabFont.Dispose();
                gradientBrush.Dispose();
            }
            else
            {
                gradientBrush.Dispose();
                ForeBrush.Dispose();
            }
        }

        private void tblMonday_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {



            DataGridView grd = (DataGridView)sender;
            if (e.Button == MouseButtons.Left)
            {

                if (e.RowIndex >= 0)
                {
                    if (e.ColumnIndex >= 0)
                    {

                        Text = (String)tblMonday.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                        ctrl = grd[e.ColumnIndex, e.RowIndex];
                        grd.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.Font = new Font("Arial", 8, FontStyle.Bold);
                    }
                }
            }

            if (e.Button == MouseButtons.Right)
            {
                //if (MouseButtons.Left == e.Button)
                {
                    //  DataGridView grd = (DataGridView)sender;
                    try
                    {
                        DataGridViewCell cell = (DataGridViewCell)ctrl;

                        try
                        {




                            int index;
                            if (e.RowIndex == cell.RowIndex && cell.Style.Font.Bold)
                            {
                                if (e.RowIndex >= 0)
                                {
                                    if (e.ColumnIndex >= 0)
                                    {

                                        if (grd[e.ColumnIndex, e.RowIndex].Tag == null)
                                        {

                                            var result = (from oD in objList
                                                          where oD.Id == Convert.ToInt32(cell.Tag)
                                                          select oD).ToList();
                                            index = objList.IndexOf(result[0]);

                                            if (!chkByPassAll.Checked)
                                            {
                                                checkConstrain(grd, Convert.ToInt32(cell.Tag), e.ColumnIndex);

                                                if (!ConstrainPass)
                                                {

                                                    return;
                                                }



                                            }


                                            if (!CheckConflict(grd, Convert.ToInt32(cell.Tag), e.ColumnIndex))
                                            {
                                                return;
                                            }



                                            objList[index].Period = Convert.ToString(e.ColumnIndex + 1);
                                            objList[index].Day = Convert.ToString(grd.Tag);
                                            grd[e.ColumnIndex, e.RowIndex].Value = objList[index].ShortName;
                                            //grd[e.ColumnIndex, e.RowIndex].ContextMenuStrip = contextMenuStrip;
                                            grd[e.ColumnIndex, e.RowIndex].ToolTipText = "Day       :" + objList[index].Day + "\r\nPeriod   :" + objList[index].Period + "\r\nClass     :" + objList[index].Class + objList[index].Section + "\r\nTeacher:" + objList[index].Teacher + "\r\nSubject :" + objList[index].Subject; ;
                                            grd[e.ColumnIndex, e.RowIndex].Tag = objList[index].Id;

                                            //contextMenuStrip.Items.Clear();
                                            //contextMenuStrip.Items.Add("Day: " + result[0].Day);
                                            //contextMenuStrip.Items.Add("Period: " + result[0].Period);
                                            //contextMenuStrip.Items.Add("Class: " + result[0].Class + result[0].Section);
                                            //contextMenuStrip.Items.Add("Teacher: " + result[0].Teacher);
                                            //contextMenuStrip.Items.Add("Subject: " + result[0].Subject);


                                            cell.Value = null;
                                            //cell.ContextMenuStrip = null;
                                            cell.ToolTipText = null;
                                            cell.Tag = null;



                                        }


                                        else
                                        {
                                            if (!CheckConflict(grd, Convert.ToInt32(cell.Tag), e.ColumnIndex))
                                            {
                                                return;
                                            }
                                            var result = (from oD in objList
                                                          where oD.Id == Convert.ToInt32(cell.Tag) || oD.Id == Convert.ToInt32(grd[e.ColumnIndex, e.RowIndex].Tag)
                                                          select oD).ToList();

                                            int index1, index2;
                                            string p1, p2;
                                            index1 = objList.IndexOf(result[0]);
                                            index2 = objList.IndexOf(result[1]);
                                            p1 = result[1].Period;
                                            p2 = result[0].Period;
                                            objList[index1].Period = p1;
                                            objList[index2].Period = p2;

                                            if (Convert.ToInt32(grd[e.ColumnIndex, e.RowIndex].Tag) != result[0].Id)
                                            {
                                                grd[e.ColumnIndex, e.RowIndex].Value = objList[index1].ShortName;
                                                //  grd[e.ColumnIndex, e.RowIndex].ContextMenuStrip = contextMenuStrip;
                                                grd[e.ColumnIndex, e.RowIndex].ToolTipText = "Day       :" + objList[index1].Day + "\r\nPeriod   :" + objList[index1].Period + "\r\nClass     :" + objList[index1].Class + objList[index1].Section + "\r\nTeacher:" + objList[index1].Teacher + "\r\nSubject :" + objList[index1].Subject;
                                                grd[e.ColumnIndex, e.RowIndex].Tag = objList[index1].Id;


                                                cell.Value = objList[index2].ShortName;
                                                // cell.ContextMenuStrip = contextMenuStrip;
                                                cell.ToolTipText = "Day       :" + objList[index2].Day + "\r\nPeriod   :" + objList[index2].Period + "\r\nClass     :" + objList[index2].Class + objList[index2].Section + "\r\nTeacher:" + objList[index2].Teacher + "\r\nSubject :" + objList[index2].Subject;
                                                cell.Tag = objList[index2].Id;

                                                //contextMenuStrip.Items.Clear();
                                                //contextMenuStrip.Items.Add("Day: " + objList[index2].Day);
                                                //contextMenuStrip.Items.Add("Period: " + objList[index2].Period);
                                                //contextMenuStrip.Items.Add("Class: " + objList[index2].Class + result[index2].Section);
                                                //contextMenuStrip.Items.Add("Teacher: " + objList[index2].Teacher);
                                                //contextMenuStrip.Items.Add("Subject: " + objList[index2].Subject);


                                            }
                                            else
                                            {

                                                grd[e.ColumnIndex, e.RowIndex].Value = objList[index2].ShortName;
                                                //grd[e.ColumnIndex, e.RowIndex].ContextMenuStrip = contextMenuStrip;
                                                grd[e.ColumnIndex, e.RowIndex].ToolTipText = "Day       :" + objList[index2].Day + "\r\nPeriod   :" + objList[index2].Period + "\r\nClass     :" + objList[index2].Class + objList[index2].Section + "\r\nTeacher:" + objList[index2].Teacher + "\r\nSubject :" + objList[index2].Subject;
                                                grd[e.ColumnIndex, e.RowIndex].Tag = objList[index2].Id;


                                                cell.Value = objList[index1].ShortName;
                                                //cell.ContextMenuStrip = contextMenuStrip;
                                                cell.ToolTipText = "Day       :" + objList[index1].Day + "\r\nPeriod   :" + objList[index1].Period + "\r\nClass     :" + objList[index1].Class + objList[index1].Section + "\r\nTeacher:" + objList[index1].Teacher + "\r\nSubject :" + objList[index1].Subject;
                                                cell.Tag = objList[index1].Id;

                                                //contextMenuStrip.Items.Clear();
                                                //contextMenuStrip.Items.Add("Day: " + objList[index1].Day);
                                                //contextMenuStrip.Items.Add("Period: " + objList[index1].Period);
                                                //contextMenuStrip.Items.Add("Class: " + objList[index1].Class + result[index1].Section);
                                                //contextMenuStrip.Items.Add("Teacher: " + objList[index1].Teacher);
                                                //contextMenuStrip.Items.Add("Subject: " + objList[index1].Subject);



                                            }




                                        }
                                    }
                                }

                            }

                            else
                                MessageBox.Show("Can't move subject one class to another class.You can move only on same class.s");
                        }

                        catch (Exception ex)
                        {

                        }
                        finally
                        {
                            cell.Style.Font = new Font("Arial", 7, FontStyle.Regular);
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                }

            }

        }


     bool CheckConflict(DataGridView grd,int id,int col)
        {
          
         
         
           DialogResult dresult;
           var result = (from oD in objList
                          where oD.Id == id
                          select oD).ToList();

            for (int iLoop = 0; iLoop < grd.RowCount-1; iLoop++)
            {

                var result1 = (from oD in objList where oD.Id == Convert.ToInt32(grd[col,iLoop].Tag) && oD.TeacherTimingId == result[0].TeacherTimingId select oD).ToList();


                if (result1.Count>0)
                {
                    grd[col, iLoop].Style.ForeColor = Color.Red;
                    grd[col, iLoop].Style.Font = new Font("Microsoft Sans Serif", 8.0f,FontStyle.Bold);
                  
                  dresult= MessageBox.Show("Teacher of this subject " + result[0].Teacher + " is already teaching in class " + result1[0].Class + result1[0].Section + ".\n If you press 'OK' then " + result[0].Teacher+" timing automatically remove from "+result1[0].Class + result1[0].Section + " on period "+ result1[0].Period+".","Alert",MessageBoxButtons.OKCancel,MessageBoxIcon.Exclamation);
                  if (dresult == DialogResult.Cancel)
                  {
                      grd[col, iLoop].Style.ForeColor = Color.Black;
                      grd[col, iLoop].Style.Font = new Font("Microsoft Sans Serif", 6.75f);
                      return false;
                  }
                  else
                  {
                      objList.Remove(result1[0]);
                      grd[col, iLoop].Value = null;
                      grd[col, iLoop].ToolTipText= null;
                      grd[col, iLoop].Tag = null;
                      return true;
                  }
                    
                }
            
            }

            return true;
        }








        private void chkByPassAll_CheckStateChanged(object sender, EventArgs e)
        {

            if (chkByPassAll.Checked)
            {
                grpSchool.Enabled = false;
                grpSection.Enabled = false;
                grpTeacher.Enabled = false;
                grpSubject.Enabled = false;


                chkSchoolDay.CheckState = CheckState.Unchecked;
                chkSchoolPeriod.CheckState = CheckState.Unchecked;
                chkSectionDay.CheckState = CheckState.Unchecked;
                chkSectionPeriod.CheckState = CheckState.Unchecked;
                chkTeacherDay.CheckState = CheckState.Unchecked;
                chkTeacherPeriod.CheckState = CheckState.Unchecked;
                chkSubjectDay.CheckState = CheckState.Unchecked;
                chkSubjectPeriod.CheckState = CheckState.Unchecked;
            }

            if (!chkByPassAll.Checked)
            {
                grpSchool.Enabled = true;
                grpSection.Enabled = true;
                grpTeacher.Enabled = true;
                grpSubject.Enabled = true;
                chkSchoolDay.CheckState = CheckState.Checked;
                chkSchoolPeriod.CheckState = CheckState.Checked;
                chkSectionDay.CheckState = CheckState.Checked;
                chkSectionPeriod.CheckState = CheckState.Checked;
                chkTeacherDay.CheckState = CheckState.Checked;
                chkTeacherPeriod.CheckState = CheckState.Checked;
                chkSubjectDay.CheckState = CheckState.Checked;
                chkSubjectPeriod.CheckState = CheckState.Checked;

            }



        }
        
      void checkConstrain(DataGridView grd, int id, int col)
        {
            DALDataContext objContext = new DALDataContext();
            var Master = (from oD in objContext.TimetableSetups
                          where oD.TimetableSetupId == GlobalVariabel.iTimetableSetupId
                          select oD).ToList();

            string message = string.Empty;
            var resultDrag = (from oD in objList where oD.Id == id select oD).ToList();
            //  var result =(objContext.SP_CheckConstrain(GlobalVariabel.iTimetableSetupId,
            //                                           chkSchoolDay.Checked,
            //                                           chkSchoolPeriod.Checked,
            //                                           chkSectionDay.Checked,
            //                                           chkSectionPeriod.Checked, 
            //                                           chkTeacherDay.Checked,
            //                                           chkTeacherPeriod.Checked,
            //                                           chkSubjectDay.Checked,
            //                                           chkSubjectPeriod.Checked,
            //                                           grd.Tag.ToString(), 
            //                                           col+1,
            //                                           resultDrag[0].SectionTimingId,null )).ToList();

            //MessageBox.Show(result[0].M);

            if (chkSchoolDay.Checked)
            {
                var result = (from oD in Master
                              where oD.SchoolDays.Any(s => s.Day == grd.Tag.ToString())
                              select oD).ToList();
                if (result.Count == 0)
                {

                    message = "" + grd.Tag + " is school off day.";
                    ConstrainPass = false;


                }
                else
                {
                    if (chkSchoolPeriod.Checked)
                    {
                        var result2 = (from oD in result
                                       where oD.SchoolDays.Any(s => s.FPeriod <= col + 1 && s.LPeriod >= (col + 1) && s.Day ==Convert.ToString(grd.Tag))
                                       select oD).ToList();

                        if (result2.Count == 0)
                        {

                            message =message+"Period" + (col + 1) + " is school off period.";
                          
                            ConstrainPass = false;
                        }

                    }
                }

            }



            if (chkSchoolPeriod.Checked && !chkSchoolDay.Checked)
            {
               

                    var result2 = (from oD in Master
                                   where oD.SchoolDays.Any(s=> s.Day == Convert.ToString(grd.Tag) && s.FPeriod <= col+1 && s.LPeriod >= col+1)
                                   select oD).ToList();
                    if (result2.Count == 0)
                    {

                         message =message+"Period" + (col+1)+ " is school off period.";
                     
                         ConstrainPass = false;


                    }
             }

            if (chkSectionDay.Checked)
            {

                var result3 = (from oD in Master
                               where oD.SectionTimings.Any(s => s.SectionTimingId == resultDrag[0].SectionTimingId && s.SectionDaysTimings.Any(r => r.Day == Convert.ToString(grd.Tag)))
                               select oD).ToList();


                if (result3.Count == 0)
                {
                    message = message + "" + grd.Tag + " is section off Day.";
                  
                    ConstrainPass = false;
                }

                else
                {
                    if (chkSectionPeriod.Checked)
                    {
                        var result2 = (from oD in result3
                                       where  oD.SectionTimings.Any(s => s.SectionTimingId == resultDrag[0].SectionTimingId  && s.SectionDaysTimings.Any(r => r.Day == Convert.ToString(grd.Tag) && r.FPeriod <= col + 1 && r.LPeriod >= col + 1))
                                       select oD).ToList();

                        if (result2.Count == 0)
                        {

                            message = message + "Period" + (col + 1) + " is sesction off period.";
                           
                            ConstrainPass = false;
                        }

                    }
                }
           
            
            
            
            
            }

            if (chkSectionPeriod.Checked && !chkSectionDay.Checked)
            {


                var result2 = (from oD in Master
                               where oD.SectionTimings.Any(s => s.SectionTimingId == resultDrag[0].SectionTimingId && s.SectionDaysTimings.Any(r => r.Day == Convert.ToString(grd.Tag) && r.FPeriod <= col + 1 && r.LPeriod >= col + 1))
                               select oD).ToList();
                if (result2.Count == 0)
                {

                    message = message + "Period" + (col + 1) + " is section off period.";
                   
                    ConstrainPass = false;


                }
            }





            if (chkTeacherDay.Checked)
            {

                var result4 = (from oD in Master
                               where oD.TeacherTimings.Any(s => s.TeacherTimingId==resultDrag[0].TeacherTimingId && s.TeacherAvailabilities.Any(r => r.Day == Convert.ToString(grd.Tag)))
                               select oD).ToList();

                if (result4.Count == 0)
                {

                    message = message + "" + grd.Tag + " is teacher off day.";
                   
                    ConstrainPass = false;
                
                }

                else
                {
                    if (chkTeacherPeriod.Checked)
                    {
                        var result2 = (from oD in Master
                                       where oD.TeacherTimings.Any(s => s.TeacherTimingId== resultDrag[0].TeacherTimingId && s.TeacherAvailabilities.Any(r => r.Day == Convert.ToString(grd.Tag)&& r.TeacherAvailabilityDetails.Any(t=> t.Period==Convert.ToString(col + 1))))
                                       select oD).ToList();

                        if (result2.Count == 0)
                        {

                            message = message + "Period" + (col + 1) + " is teacher off period.";
                          
                            ConstrainPass = false;
                        }

                    }
                }                      
                                     
            }


            if (chkTeacherPeriod.Checked && !chkTeacherDay.Checked)
            {


                var result2 = (from oD in Master
                               where oD.TeacherTimings.Any(s => s.TeacherTimingId== resultDrag[0].TeacherTimingId && s.TeacherAvailabilities.Any(r => r.Day == Convert.ToString(grd.Tag) && r.TeacherAvailabilityDetails.Any(t=> t.Period==Convert.ToString(col + 1))))
                               select oD).ToList();
                if (result2.Count == 0)
                {

                    message = message + "Period" + (col + 1) + " is teacher off period.";
                  
                    ConstrainPass = false;


                }
            }


            if (chkSubjectDay.Checked)
            {

                var result4 = (from oD in Master
                               where oD.SubjectTimings.Any(s => s.SubjectTimingId == resultDrag[0].SubjectTimingId && s.SubjectAvailabilities.Any(r => r.Day == Convert.ToString(grd.Tag)))
                               select oD).ToList();


                if (result4.Count == 0)
                {

                    message = message + "" + grd.Tag + " is subject off day.";
                   
                    ConstrainPass = false;
                }



                else
                {
                    if (chkSubjectPeriod.Checked)
                    {
                        var result2 = (from oD in Master
                                       where oD.SubjectTimings.Any(s => s.SubjectTimingId == resultDrag[0].SubjectTimingId && s.SubjectAvailabilities.Any(r => r.Day == Convert.ToString(grd.Tag) && r.SubjectAvailabilityDetails.Any(t=>t.Period == Convert.ToString((col+1)))))
                                       select oD).ToList();

                        if (result2.Count == 0)
                        {

                            message = message + "Period" + (col + 1) + " is subject off period.";
                           
                            ConstrainPass = false;
                        }

                    }
                }
                                                  
            
            
            
            }

            if (chkSubjectPeriod.Checked && !chkSubjectDay.Checked)
            {


                var result2 = (from oD in Master
                               where oD.SubjectTimings.Any(s => s.SubjectTimingId == resultDrag[0].SubjectTimingId && s.SubjectAvailabilities.Any(r => r.Day == Convert.ToString(grd.Tag) && r.SubjectAvailabilityDetails.Any(t => t.Period == Convert.ToString((col + 1)))))
                               select oD).ToList();

                if (result2.Count == 0)
                {

                    message = message + "Period" + (col + 1) + " is subject off period.";
                    
                    ConstrainPass = false;
                }

            }
          DialogResult dialogresult = new DialogResult();
            
          
          dialogresult = MessageBox.Show(message + " Are you sure?", "Confirmation", MessageBoxButtons.YesNo,MessageBoxIcon.Information);
          if (dialogresult == DialogResult.Yes)
          {
              ConstrainPass = true;
          }
          else
          {
              ConstrainPass = false;
          }
          }

      private void rptViewer_Load(object sender, EventArgs e)
      {
          //string strPath = "E:\\ShinersoftProject\\EDOFT\\EDOFTExpress\\Resources\\clock.jpg";
          //List<ReportParameter> paramList = new List<ReportParameter>();
          //paramList.Add(new ReportParameter("ImagePath", strPath, true));
          //rptViewer.LocalReport.SetParameters(paramList);
       

      }

      private void btnTestPrint_Click(object sender, EventArgs e)
      {             
          // Timetable obj = new Timetable();         
          //StringBuilder HTML = new StringBuilder();
          //String NewLine = System.Environment.NewLine;
          //HTML.Append("<HTML>" + NewLine + "<head>" + NewLine);
          //HTML.Append("<title>" + client_name + "</title>" + NewLine + "</head>" + NewLine);
          //HTML.Append("<body style='FONT-FAMILY: verdana'>" + NewLine);
          //HTML.Append("</body>" + NewLine + "</html>");
          //Response.AppendHeader("content-disposition", "attachment; filename=" + userfilename);
          //Response.ContentType = "text/plain";
          //Response.Write(HTML.ToString());
          //Response.Flush();
          //Response.End(); 
          //  printDocument1.Print(); 
          //    reportViewer1.Reset();
      //    reportViewer1.LocalReport.DataSources.Clear();
      //    reportViewer1.LocalReport.ReportPath = "E:\\ShinersoftProject\\EDOFT\\EDOFTExpress\\Reports\\Timetable\\rptTimetable.rdlc";
      //    reportViewer1.LocalReport.EnableExternalImages = true;
      //    string strPath = ConfigurationSettings.AppSettings["ImagePath"]+"Temp.jpg";
      //    reportViewer1.ProcessingMode = ProcessingMode.Local;
      //    List<ReportParameter> paramList = new List<ReportParameter>();
      //    paramList.Add(new ReportParameter("ImagePath", strPath, true));
      //    reportViewer1.LocalReport.SetParameters(paramList);
      //    reportViewer1.RefreshReport();
      }

      private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
      {

          Bitmap bm = new Bitmap(1016, this.tblClasses.Height);

          this.tbpMaster.DrawToBitmap(bm, new Rectangle(0, 0, this.tbpMaster.Width, this.tbpMaster.Height));

          e.Graphics.DrawImage(bm, 0, 0);


      }

      private void masterToolStripMenuItem_Click(object sender, EventArgs e)
      {

 
          StringBuilder sbOption = new StringBuilder();
          StringBuilder sbPrint = new StringBuilder();
          sb = new StringBuilder();


          try
          {


              foreach (Control ctr in tblMaster.Controls)
              {

                  //  foreach (Control ctr1 in ctr.Controls)
                  {

                      DataGridView grdTemp = ctr as DataGridView;

                      if (grdTemp != null && grdTemp.Name != "tblSection")
                      {
                          sbOption.Append("<option>");
                          sbOption.Append("" + grdTemp.Tag);
                          sbOption.Append("</option>");
                          sb.Append("<div id='");
                          sb.Append("" + grdTemp.Tag);
                          sb.Append("'> ");
                          sb.Append("<table style=' font-family:Arial; border-collapse:collapse; border-style: solid; border-width: thin; border-color: #000000;' border='1' >"); //id ='");
                          //sb.Append("" + grdTemp.Tag);
                          //sb.Append("'> ");                            
                          sb.Append(" <tr style='background-color:rgb(173,209,253);font-size:25px;'><td  class='style3' colspan='");
                          sb.Append("" + grdTemp.ColumnCount);
                          sb.Append("' >");
                          sb.Append("" + grdTemp.Tag);
                          sb.Append("</td><tr><td class='style1'   style='background-color:rgb(234,243,253)'>Period/Section</td>");





                          for (int i = 0; i < tblSection.RowCount; i++)
                          {
                              sb.Append("<td class='style1'   style='background-color:rgb(234,243,253);font-size:18px;'>");
                              sb.Append(tblSection[0, i].Value);
                              sb.Append("</td>");
                          }






                          for (int i = 0; i < tblSection.RowCount; i++)
                          {

                              sb.Append("<tr><td class='style1'>");
                              sb.Append("P" + (i + 1));
                              sb.Append("</td>");

                              for (int j = 0; j < grdTemp.ColumnCount; j++)
                              {

                                  try
                                  {
                                      var result = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, j].Tag) select oD).ToList();
                                      sb.Append("<td class='style1'>");
                                      sb.Append(" " + result[0].Teacher + "</br>" + result[0].Subject);
                                      sb.Append("</td>");

                                  }
                                  catch (Exception ex)
                                  {

                                  }

                              }

                          }

                          sb.Append("</tr>");
                          sb.Append("</tr>");
                          sb.Append("</table>");
                          sb.Append("</div>");
                          sb.Append("</br>");


                      }
                  }
              }

              webBrowserPreview.DocumentText = "<html><head><style type='text/css'>.style1{width: 200px; text-align:center; font-family:Arial; border-color: #000000;}.style2{width: 200px; text-align:left; font-family:Arial; border-color: #000000;}.style3{ text-align:center; font-family:Arial; border-color: #000000;}   padding:<length> 0 0 0;div#header{position:absolute;top:0;left:0;width:100%;height:100px;} @media screen{body>div#header{position: fixed;}}* html body{overflow:hidden;}* html div#content{height:275px;overflow:auto;}</style> <script type='text/javascript'> function Print(){window.print(); }  function Change(sel) {try { document.getElementById(sel.options[sel.selectedIndex].text).scrollIntoView();}catch(err){} }function Previous() { try {if (document.getElementById('Select1').selectedIndex > 0) { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').selectedIndex - 1; Change(document.getElementById('Select1')); }  } catch (err) { } } function Next() { try { if (document.getElementById('Select1').selectedIndex < document.getElementById('Select1').options.length-1) { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').selectedIndex + 1; Change(document.getElementById('Select1')); } } catch (err) { } } function First() { try { document.getElementById('Select1').selectedIndex = 0;Change(document.getElementById('Select1')); } catch (err) { } }  function Last() { try { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').options.length - 1; Change(document.getElementById('Select1')); } catch (err) { } }function Search() { try {  document.getElementById(document.getElementById('txtSearch').value).scrollIntoView(); document.getElementById('lblResult').innerHTML =''; document.getElementById('txtSearch').value='';} catch (err) { document.getElementById('lblResult').innerHTML ='Not find.';  } }    function PrintSelected() {  window.print();  var prtContent = document.getElementById(document.getElementById('Select1').options[document.getElementById('Select1').selectedIndex].text); var WinPrint = window.open('', '', 'left=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0'); WinPrint.document.write(prtContent.innerHTML); WinPrint.document.close(); WinPrint.focus(); WinPrint.print(); WinPrint.close(); }          </script></head><body> <div id ='header' style='height: 49px; background-color: #DCE5FC;'><button  onclick ='First(Select1)'> |< </button> <button  onclick ='return Previous()'> < </button> <select id='Select1' style='width:100px;' onchange='Change(this)' > " + sbOption + " </select> <button  onclick ='return Next()'> > </button> <button  onclick ='return Last()'> >|</button><input id='txtSearch' type='text' /><button  onclick ='return Search()'> Search </button><label id='lblResult'></label>  <button  onclick ='PrintSelected()'>Print Selected Timetable</button><marquee behavior='slide' direction='left' scrollamount='100'>Edoft Timetable Preview</marquee></div><div id='content'>  " + sb + " </div><iframe id='ifrmPrint' src='#' style='width:0px; height:0px;'></iframe> </body></html>";




          }
          catch (Exception ex)
          {


          }

          finally
          {
              tbcMain.Enabled = true;
          
          }
      }



      private void classesToolStripMenuItem_Click(object sender, EventArgs e)
      {

         // toolStripCmb.ComboBox.DataSource = objList.Select(s => new { display = string.Concat(s.Class, s.Section) }).OrderBy(o => o.display).Distinct().ToList();
      //    toolStripCmb.ComboBox.DisplayMember = "display";
          htmlClassTimetable();
        
      }




      void htmlClassTimetable()
      {


    
          StringBuilder sbOption = new StringBuilder();
          StringBuilder sbPrint = new StringBuilder();
          sb = new StringBuilder();
          
          
          try
          {
             
        
              foreach (Control ctr in tblClasses.Controls)
              {
                  foreach (Control ctr1 in ctr.Controls)
                  {
                      DataGridView grdTemp = ctr1 as DataGridView;
                    
                      if (grdTemp != null)
                      {
                          sbOption.Append("<option>");
                          sbOption.Append("" + grdTemp.Tag);
                          sbOption.Append("</option>");
                          sb.Append("<div id='");
                          sb.Append("" + grdTemp.Tag);
                          sb.Append("'> ");  
                          sb.Append("<table style=' font-family:Arial; border-collapse:collapse; border-style: solid; border-width: thin; border-color: #000000;' border='1' >"); //id ='");
                        // sb.Append("" + grdTemp.Tag);
                      //    sb.Append("'> ");                            
                          sb.Append(" <tr style='background-color:rgb(173,209,253);font-size:25px;' ><td  class='style3' colspan='");
                          sb.Append("" + grdTemp.ColumnCount);
                          sb.Append("' >");
                          sb.Append("" + grdTemp.Tag);
                          sb.Append("</td><tr  ><td class='style1'   style='background-color:rgb(234,243,253)'>Day</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'  style='background-color:rgb(234,243,253);font-size:18px;' >");
                              sb.Append("P" + i);
                              sb.Append("</td>");

                          }
                          sb.Append("</tr><tr><td class='style2'> Monday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result1 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 0].Tag) select oD).ToList();
                              if (result1.Count > 0)
                              {
                                  sb.Append("" + result1[0].Subject);
                                  sb.Append("</br>");
                                  sb.Append("" + result1[0].Teacher);
                              }
                              sb.Append("</td>");

                          }
                          sb.Append("</tr><tr><td class='style2'>Tuesday</td>");

                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 1].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Subject);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Teacher);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Wednesday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 2].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Subject);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Teacher);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Thursday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 3].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Subject);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Teacher);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Friday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 4].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Subject);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Teacher);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Saturday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 5].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Subject);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Teacher);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Sunday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 6].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Subject);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Teacher);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr>");
                          sb.Append("</tr>");
                          sb.Append("</table>");
                          sb.Append("</div>");
                          sb.Append("</br>");
                       

                      }
                  }
              }

              webBrowserPreview.DocumentText="<html><head><style type='text/css'>.style1{width: 200px; text-align:center; font-family:Arial; border-color: #000000;}.style2{width: 200px; text-align:left; font-family:Arial; border-color: #000000;}.style3{ text-align:center; font-family:Arial; border-color: #000000;}   padding:<length> 0 0 0;div#header{position:absolute;top:0;left:0;width:100%;height:100px;} @media screen{body>div#header{position: fixed;}}* html body{overflow:hidden;}* html div#content{height:275px;overflow:auto;}</style> <script type='text/javascript'> function Print(){window.print(); }  function Change(sel) {try { document.getElementById(sel.options[sel.selectedIndex].text).scrollIntoView();}catch(err){} }function Previous() { try {if (document.getElementById('Select1').selectedIndex > 0) { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').selectedIndex - 1; Change(document.getElementById('Select1')); }  } catch (err) { } } function Next() { try { if (document.getElementById('Select1').selectedIndex < document.getElementById('Select1').options.length-1) { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').selectedIndex + 1; Change(document.getElementById('Select1')); } } catch (err) { } } function First() { try { document.getElementById('Select1').selectedIndex = 0;Change(document.getElementById('Select1')); } catch (err) { } }  function Last() { try { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').options.length - 1; Change(document.getElementById('Select1')); } catch (err) { } }function Search() { try {  document.getElementById(document.getElementById('txtSearch').value).scrollIntoView(); document.getElementById('lblResult').innerHTML =''; document.getElementById('txtSearch').value='';} catch (err) { document.getElementById('lblResult').innerHTML ='Not find.';  } }    function PrintSelected() {  window.print();  var prtContent = document.getElementById(document.getElementById('Select1').options[document.getElementById('Select1').selectedIndex].text); var WinPrint = window.open('', '', 'left=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0'); WinPrint.document.write(prtContent.innerHTML); WinPrint.document.close(); WinPrint.focus(); WinPrint.print(); WinPrint.close(); }          </script></head><body> <div id ='header' style='height: 49px; background-color: #DCE5FC;'><button  onclick ='First(Select1)'> |< </button> <button  onclick ='return Previous()'> < </button> <select id='Select1' style='width:100px;' onchange='Change(this)' > " + sbOption + " </select> <button  onclick ='return Next()'> > </button> <button  onclick ='return Last()'> >|</button><input id='txtSearch' type='text' /><button  onclick ='return Search()'> Search </button><label id='lblResult'></label>  <button  onclick ='PrintSelected()'>Print Selected Timetable</button><marquee behavior='slide' direction='left' scrollamount='100'>Edoft Timetable Preview</marquee></div><div id='content'>  " + sb + " </div><iframe id='ifrmPrint' src='#' style='width:0px; height:0px;'></iframe> </body></html>";
             



          }
          catch (Exception ex)
          {


          } 
      }

      private void teachersToolStripMenuItem_Click(object sender, EventArgs e)
      {

         
          StringBuilder sbOption = new StringBuilder();
          StringBuilder sbPrint = new StringBuilder();
          sb = new StringBuilder();


          try
          {

            

              foreach (Control ctr in tblTeacher.Controls)
              {
                  foreach (Control ctr1 in ctr.Controls)
                  {
                      DataGridView grdTemp = ctr1 as DataGridView;

                      if (grdTemp != null)
                      {
                          sbOption.Append("<option>");
                          sbOption.Append("" + grdTemp.Tag);
                          sbOption.Append("</option>");
                          sb.Append("<div id='");
                          sb.Append("" + grdTemp.Tag);
                          sb.Append("'> ");
                          sb.Append("<table style=' font-family:Arial; border-collapse:collapse; border-style: solid; border-width: thin; border-color: #000000;' border='1' >"); //id ='");
                          // sb.Append("" + grdTemp.Tag);
                          //    sb.Append("'> ");                            
                          sb.Append(" <tr style='background-color:rgb(173,209,253);font-size:25px;' ><td  class='style3' colspan='");
                          sb.Append("" + grdTemp.ColumnCount);
                          sb.Append("' >");
                          sb.Append("" + grdTemp.Tag);
                          sb.Append("</td><tr><td class='style1'  style='background-color:rgb(234,243,253)' >Day</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'   style='background-color:rgb(234,243,253);font-size:18px;'>");
                              sb.Append("P" + i);
                              sb.Append("</td>");

                          }
                          sb.Append("</tr><tr><td class='style2'> Monday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result1 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 0].Tag) select oD).ToList();
                              if (result1.Count > 0)
                              {
                                  sb.Append("" + result1[0].Class + result1[0].Section);
                                  sb.Append("</br>");
                                  sb.Append("" + result1[0].Subject);
                                  
                              }
                              sb.Append("</td>");

                          }
                          sb.Append("</tr><tr><td class='style2'>Tuesday</td>");

                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 1].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Class + result2[0].Section);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Subject);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Wednesday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 2].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Class + result2[0].Section);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Subject);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Thursday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 3].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Class + result2[0].Section);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Subject);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Friday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 4].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Class + result2[0].Section);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Subject);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Saturday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 5].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Class + result2[0].Section);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Subject);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr><tr><td class='style2'>Sunday</td>");
                          for (int i = 1; i < grdTemp.ColumnCount; i++)
                          {
                              sb.Append("<td class='style1'>");
                              var result2 = (from oD in objList where oD.Id == Convert.ToInt32(grdTemp[i, 6].Tag) select oD).ToList();
                              if (result2.Count > 0)
                              {
                                  sb.Append("" + result2[0].Class + result2[0].Section);
                                  sb.Append("</br>");
                                  sb.Append("" + result2[0].Subject);
                              }
                              sb.Append("</td>");

                          }

                          sb.Append("</tr>");
                          sb.Append("</tr>");
                          sb.Append("</table>");
                          sb.Append("</div>");
                          sb.Append("</br>");


                      }
                  }
              }

              webBrowserPreview.DocumentText ="<html><head><style type='text/css'>.style1{width: 200px; text-align:center; font-family:Arial; border-color: #000000;}.style2{width: 200px; text-align:left; font-family:Arial; border-color: #000000;}.style3{ text-align:center; font-family:Arial; border-color: #000000;}   padding:<length> 0 0 0;div#header{position:absolute;top:0;left:0;width:100%;height:100px;} @media screen{body>div#header{position: fixed;}}* html body{overflow:hidden;}* html div#content{height:275px;overflow:auto;}</style> <script type='text/javascript'> function Print(){window.print(); }  function Change(sel) {try { document.getElementById(sel.options[sel.selectedIndex].text).scrollIntoView();}catch(err){} }function Previous() { try {if (document.getElementById('Select1').selectedIndex > 0) { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').selectedIndex - 1; Change(document.getElementById('Select1')); }  } catch (err) { } } function Next() { try { if (document.getElementById('Select1').selectedIndex < document.getElementById('Select1').options.length-1) { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').selectedIndex + 1; Change(document.getElementById('Select1')); } } catch (err) { } } function First() { try { document.getElementById('Select1').selectedIndex = 0;Change(document.getElementById('Select1')); } catch (err) { } }  function Last() { try { document.getElementById('Select1').selectedIndex = document.getElementById('Select1').options.length - 1; Change(document.getElementById('Select1')); } catch (err) { } }function Search() { try {  document.getElementById(document.getElementById('txtSearch').value).scrollIntoView(); document.getElementById('lblResult').innerHTML =''; document.getElementById('txtSearch').value='';} catch (err) { document.getElementById('lblResult').innerHTML ='Not find.';  } }    function PrintSelected() {  window.print();  var prtContent = document.getElementById(document.getElementById('Select1').options[document.getElementById('Select1').selectedIndex].text); var WinPrint = window.open('', '', 'left=0,top=0,width=1,height=1,toolbar=0,scrollbars=0,status=0'); WinPrint.document.write(prtContent.innerHTML); WinPrint.document.close(); WinPrint.focus(); WinPrint.print(); WinPrint.close(); }          </script></head><body> <div id ='header' style='height: 49px; background-color: #DCE5FC;'><button  onclick ='First(Select1)'> |< </button> <button  onclick ='return Previous()'> < </button> <select id='Select1' style='width:100px;' onchange='Change(this)' > " + sbOption + " </select> <button  onclick ='return Next()'> > </button> <button  onclick ='return Last()'> >|</button><input id='txtSearch' type='text' /><button  onclick ='return Search()'> Search </button><label id='lblResult'></label>  <button  onclick ='PrintSelected()'>Print Selected Timetable</button><marquee behavior='slide' direction='left' scrollamount='100'>Edoft Timetable Preview</marquee></div><div id='content'>  " + sb + " </div><iframe id='ifrmPrint' src='#' style='width:0px; height:0px;'></iframe> </body></html>";
      
              


          }
          catch (Exception ex)
          {


          } 
      }

      private void backWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
      {
          TimetableProgress.Value = e.ProgressPercentage;
      }

      private void backWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
      {
         // MessageBox.Show("Generated!!!");
          tbcTimetable.Enabled = true;
          tbcMain.Enabled = true;
          TimetableProgress.Hide();

         
        //  tbcTimetable.Show();
      }

      private void backWorker_DoWork(object sender, DoWorkEventArgs e)
      {
              
                
                
                if (Generate)
                {
                   // TimetableProgress.Show();
                    //tbcTimetable.Hide();

                    try
                    {
                        backWorker.ReportProgress(0);
                        DALDataContext objContext = new DALDataContext();
                        Timetable td;
                        SubjectGroup tdSubjectGroup;
                        objListMaster = new List<Timetable>();
                        objListTemp1 = new List<Timetable>();
                        objListTemp2 = new List<Timetable>();
                        objListSubjectGroup = new List<SubjectGroup>();
                     
                        int Max = 0;
                        int Id = 1;
                        var MaxPeriod = from oD in objContext.TimetableSetups
                                        where oD.TimetableSetupId == GlobalVariabel.iTimetableSetupId
                                        select oD.MaxPeriod;
                        foreach (var obj in MaxPeriod)
                        {
                            Max = Convert.ToInt32(obj);
                        }

                        backWorker.ReportProgress(10);


                        var objListSchoolday = (from oD in objContext.SchoolDays
                                                where oD.TimetableSetupId == GlobalVariabel.iTimetableSetupId
                                                select oD).ToList();

                        foreach (var objday in objListSchoolday)
                        {



                            for (int iLoop = 1; iLoop <= Max; iLoop++)
                            {

                                var SectionResult = from oD in objContext.SectionDaysTimings
                                                    where oD.SectionTiming.TimetableSetupId == GlobalVariabel.iTimetableSetupId &&
                                                    oD.Day == objday.Day &&
                                                    (oD.FPeriod <= iLoop && oD.LPeriod >= iLoop)
                                                    select oD;


                                foreach (var objSection in SectionResult)
                                {
                                    var SubjectResult = from oD in objContext.SubjectAvailabilityDetails
                                                        where oD.Period == iLoop.ToString() &&
                                                        oD.SubjectAvailability.Day == objday.Day &&
                                                        objContext.Subjects.Any(s => s.SubjectId == oD.SubjectAvailability.SubjectTiming.SubjectId && s.ClassId == objSection.SectionTiming.ClassId)
                                                        select new { oD.SubjectAvailability.SubjectTiming.SubjectId, oD.SubjectAvailability.SubjectTiming.DoublePeriod, oD.SubjectAvailability.SubjectTiming.MaxOccurance, oD.SubjectAvailability.SubjectTiming.PerWeek, oD.SubjectAvailability.SubjectTiming.ShortName, oD.SubjectAvailability.SubjectTimingId };

                                    foreach (var objSubject in SubjectResult)
                                    {



                                        var TeacherSubjectResult = from oD in objContext.V_Teachers
                                                                   where
                                                                         oD.Day == objday.Day &&
                                                                         oD.Period == iLoop.ToString() &&
                                                                         oD.SubjectId == objSubject.SubjectId &&
                                                                         oD.SectionId == objSection.SectionTiming.SectionId
                                                                   select new { oD.FirstName, oD.SubjectName, oD.PeriodsPerDay, oD.TeacherTimingId };




                                        foreach (var obj in TeacherSubjectResult)
                                        {
                                            td = new Timetable();
                                            td.Day = objday.Day;
                                            td.Period = iLoop.ToString();
                                            td.Class = objSection.SectionTiming.Class.ClassName;
                                            td.Section = objSection.SectionTiming.Section.SectionName;
                                            td.Teacher = obj.FirstName;
                                            td.Subject = obj.SubjectName;
                                            td.DoublePeriod = objSubject.DoublePeriod.Value;
                                            td.MaxOcc = objSubject.MaxOccurance;
                                            td.MaxTeacherOcc = Convert.ToInt32(obj.PeriodsPerDay);
                                            td.MaxSubjectOcc = Convert.ToInt32(objSubject.PerWeek);
                                            td.ShortName = objSubject.ShortName;
                                            td.Id = Id;


                                            td.TimetableSetupId = GlobalVariabel.iTimetableSetupId;
                                            td.SectionTimingId = Convert.ToInt32(objSection.SectionTimingId);
                                            td.TeacherTimingId = Convert.ToInt32(obj.TeacherTimingId);
                                            td.SubjectTimingId = Convert.ToInt32(objSubject.SubjectTimingId);
                                            td.SubjectRelationId = Convert.ToInt32(objSubject.SubjectId);


                                            objListMaster.Add(td);
                                            Id++;
                                        }

                                    }
                                }


                            }

                        }

                        backWorker.ReportProgress(40);

                        var resultSubjectGroup = from oD in objContext.V_SubjectGroups
                                                 where oD.TimetableSetupId == GlobalVariabel.iTimetableSetupId
                                                 select new { oD.ClassName, oD.SubjectName, oD.QuestionNo, oD.SubjectRelationId };
                        foreach (var obj in resultSubjectGroup)
                        {
                            tdSubjectGroup = new SubjectGroup();
                            tdSubjectGroup.Subject = obj.SubjectName;
                            tdSubjectGroup.Class = obj.ClassName;
                            tdSubjectGroup.QNo = Convert.ToInt32(obj.QuestionNo);
                            tdSubjectGroup.GroupId = Convert.ToInt32(obj.SubjectRelationId);
                            objListSubjectGroup.Add(tdSubjectGroup);

                        }



                        objList = new List<Timetable>();
                        bool skip = false;
                        foreach (var obj in objListMaster)
                        {

                            skip = false;
                            if (!objList.Contains(obj))
                            {
                                int iCountSubject;
                                iCountSubject = (from oD1 in objList where oD1.Subject == obj.Subject && oD1.Class == obj.Class && oD1.Section == obj.Section select new { oD1 }).Count();
                                if (iCountSubject < obj.MaxSubjectOcc)
                                {

                                    var SubjectGroup1 = (from oD1 in objListSubjectGroup
                                                         join oD2 in objListSubjectGroup on oD1.GroupId equals oD2.GroupId
                                                         where oD1.Class == obj.Class && oD1.Subject == obj.Subject && oD1.QNo == 1 && oD1.Subject == obj.Subject
                                                         select oD2).ToList();

                                    if (SubjectGroup1.Count == 0)
                                    {


                                        var SubjectGroup3 = (from oD1 in objListSubjectGroup
                                                             join oD2 in objListSubjectGroup on oD1.GroupId equals oD2.GroupId
                                                             where oD1.Class == obj.Class && oD1.Subject == obj.Subject && oD1.QNo == 2 && oD1.Subject == obj.Subject
                                                             select oD2).ToList();

                                        if (SubjectGroup3.Count > 0)
                                        {


                                            foreach (var objSubjectGroup3 in SubjectGroup3)
                                            {
                                                var SubjectGroup4 = (from oD in objList
                                                                     where oD.Day == obj.Day && Convert.ToInt32(oD.Period) == (Convert.ToInt32(obj.Period) - 1) && oD.Class == obj.Class && oD.Section == obj.Section && oD.Subject == objSubjectGroup3.Subject
                                                                     select oD).ToList();
                                                if (SubjectGroup4.Count > 0)
                                                {
                                                    skip = true;
                                                    break;
                                                }

                                            }

                                        }



                                        var resultSubject = (from oD in objList
                                                             where oD.Day == obj.Day && oD.Class == obj.Class && oD.Section == obj.Section && oD.Subject == obj.Subject
                                                             select oD).ToList();
                                        if (resultSubject.Count == 0 && !skip)
                                        {


                                            var result = (from oD in objList
                                                          where oD.Day == obj.Day && oD.Period == obj.Period && oD.Class == obj.Class && oD.Section == obj.Section
                                                          select oD).ToList();

                                            if (result.Count == 0)
                                            {
                                                int iCount;
                                                iCount = (from oD1 in objList where oD1.Teacher == obj.Teacher && oD1.Day == obj.Day select new { oD1 }).Count();

                                                if (iCount < obj.MaxTeacherOcc)
                                                {

                                                    var resultTeacher = (from oD in objList
                                                                         where oD.Teacher == obj.Teacher && oD.Day == obj.Day && oD.Period == obj.Period
                                                                         select oD).ToList();


                                                    if (resultTeacher.Count == 0)
                                                    {



                                                        if (obj.DoublePeriod)
                                                        {
                                                            objList.Add(obj);

                                                            var resultSubjectDouble = (from oD in objListMaster
                                                                                       where oD.Day == obj.Day && oD.Class == obj.Class && oD.Section == obj.Section && oD.Subject == obj.Subject && Convert.ToInt32(oD.Period) > Convert.ToInt32(obj.Period)
                                                                                       select oD).ToList();
                                                            foreach (var res in resultSubjectDouble)
                                                            {
                                                                objList.Add(res);
                                                                break;
                                                            }
                                                        }
                                                        else
                                                        {
                                                            objList.Add(obj);

                                                        }
                                                    }


                                                }


                                            }
                                        }
                                    }
                                }
                            }
                        }


                        backWorker.ReportProgress(50);
                        var finalresult = from oD in objList
                                          orderby oD.Day, oD.Period, oD.Class, oD.Section
                                          select new { oD.Day, oD.Period, oD.Class, oD.Section, oD.Subject, oD.Teacher };



                        string str = string.Empty;


                        var resultPeriod = ((from oD in objListMaster orderby oD.Period select new { oD.Period }).Distinct()).ToList();

                        for (int i = 1; i < resultPeriod.Count + 1; i++)
                        {


                            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                            col.HeaderText = "" + i;
                            col.Width = 25;
                            col.Name = "Monday" + i;
                            col.Tag = "Period";
                            col.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                            col.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 6.75f);
                            col.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                            col.DefaultCellStyle.SelectionForeColor = Color.Black;
                            this.tblMonday.Columns.Add(col);
                            col.Name = "Tuesday" + i;
                            tblTuesday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                            col.Name = "Wednesday" + i;
                            tblWednesday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                            col.Name = "Thursday" + i;
                            tblThursday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                            col.Name = "Friday" + i;
                            tblFriday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                            col.Name = "Saturday" + i;
                            tblSaturday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                            col.Name = "Sunday" + i;
                            tblSunday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                        }





                        var resultSection = ((from oD in objList orderby oD.Class, oD.Section select new { oD.Class, oD.Section }).Distinct()).ToList();

                        if (tblSection.ColumnCount <= 0)
                        {
                            tblSection.Columns.Add("Class", "Class");
                        }

                        for (int i = 0; i < resultSection.Count; i++)
                        {


                            tblSection.Rows.Add(resultSection[i].Class + resultSection[i].Section);
                            tblMonday.Rows.Add();
                            tblTuesday.Rows.Add();
                            tblWednesday.Rows.Add();
                            tblThursday.Rows.Add();
                            tblFriday.Rows.Add();
                            tblSaturday.Rows.Add();
                            tblSunday.Rows.Add();
                            tblSection[0, i].Selected = false;
                            row[i] = resultSection[i].Class + resultSection[i].Section;




                        }



                        Assign();

                        backWorker.ReportProgress(60);




                        int count = 0;
                        int rowCount = 1;

                        if (tblClasses.ColumnCount <= 0)
                        {


                            this.tblClasses.BackColor = System.Drawing.Color.Transparent;
                            this.tblClasses.ColumnCount = 4;
                            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblClasses.Location = new System.Drawing.Point(10, 14);
                            this.tblClasses.Name = "tblClasses";
                            this.tblClasses.RowCount = 1;
                            this.tblClasses.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 207F));
                            this.tblClasses.Size = new System.Drawing.Size(1016, 206);
                            this.tblClasses.TabIndex = 15;
                        }


                        if (tblTeacher.ColumnCount <= 0)
                        {


                            this.tblTeacher.ColumnCount = 4;
                            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                            this.tblTeacher.Location = new System.Drawing.Point(10, 14);
                            this.tblTeacher.Name = "tblTeacher";
                            this.tblTeacher.RowCount = 1;
                            this.tblTeacher.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 207F));
                            this.tblTeacher.Size = new System.Drawing.Size(1016, 206);
                            this.tblTeacher.TabIndex = 16;
                        }


                        for (int i = 0; i < tblSection.RowCount; i++)
                        {
                            count++;


                            if (count % 1 == 0)
                            {

                                tblClasses.RowCount = rowCount;
                                tblClasses.Size = new System.Drawing.Size(1016, 203 * rowCount);
                                tblClasses.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 203F));
                                rowCount++;
                                count = 0;
                            }
                            // grd
                            // 
                            DataGridView grd = new DataGridView();
                            DataGridViewTextBoxColumn day = new DataGridViewTextBoxColumn();
                            day.HeaderText = "Day";
                            day.Name = "day";
                            day.ReadOnly = true;
                            day.Width = 35;
                            grd.AllowUserToAddRows = false;
                            grd.AllowUserToDeleteRows = false;
                            grd.AllowUserToResizeColumns = false;
                            grd.AllowUserToResizeRows = false;
                            grd.BackgroundColor = System.Drawing.Color.LightGray;
                            grd.BorderStyle = System.Windows.Forms.BorderStyle.None;
                            grd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                            grd.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { day });
                            grd.GridColor = System.Drawing.Color.Black;
                            grd.Location = new System.Drawing.Point(0, 15);
                            grd.Margin = new System.Windows.Forms.Padding(0);
                            grd.Name = "grd" + tblSection[0, i].Value;
                            grd.Tag = "" + tblSection[0, i].Value;
                            grd.ReadOnly = true;
                            grd.RowHeadersVisible = false;
                            grd.Size = new System.Drawing.Size(240, 178);
                            grd.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grd_CellPainting1);
                            grd.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseLeave);
                            grd.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseEnter);
                            grd.Rows.Add("Mon"); grd.Rows.Add("Tue"); grd.Rows.Add("Wed"); grd.Rows.Add("Thu"); grd.Rows.Add("Fri"); grd.Rows.Add("Sat"); grd.Rows.Add("Sun");
                            grd[0, 0].Selected = false;
                            for (int iLoop = 1; iLoop <= tblMonday.ColumnCount; iLoop++)
                            {
                                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                                col.HeaderText = "" + iLoop;
                                col.Width = 25;
                                col.Name = "Period" + iLoop + tblSection[0, i].Value;
                                col.Tag = "Period";
                                col.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                                col.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 6.75f);
                                col.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                                col.DefaultCellStyle.SelectionForeColor = Color.Black;
                                grd.Columns.Add(col);
                            }


                            for (int iRow = 0; iRow < 7; iRow++)
                            {

                                switch (iRow)
                                {
                                    case 0:
                                        {
                                            for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                            {
                                                grd[iCol, iRow].Value = tblMonday[iCol - 1, i].Value;
                                                //grd[iCol, iRow].ContextMenuStrip = tblMonday[iCol - 1, i].ContextMenuStrip;
                                                grd[iCol, iRow].ToolTipText = tblMonday[iCol - 1, i].ToolTipText;
                                                grd[iCol, iRow].Tag = tblMonday[iCol - 1, i].Tag;
                                            }
                                            break;
                                        }
                                    case 1:
                                        {
                                            for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                            {
                                                grd[iCol, iRow].Value = tblTuesday[iCol - 1, i].Value;
                                                //grd[iCol, iRow].ContextMenuStrip = tblTuesday[iCol - 1, i].ContextMenuStrip;
                                                grd[iCol, iRow].ToolTipText = tblTuesday[iCol - 1, i].ToolTipText;
                                                grd[iCol, iRow].Tag = tblTuesday[iCol - 1, i].Tag;
                                            }
                                            break;
                                        }
                                    case 2:
                                        {
                                            for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                            {
                                                grd[iCol, iRow].Value = tblWednesday[iCol - 1, i].Value;
                                                //grd[iCol, iRow].ContextMenuStrip = tblWednesday[iCol - 1, i].ContextMenuStrip;
                                                grd[iCol, iRow].ToolTipText = tblWednesday[iCol - 1, i].ToolTipText;
                                                grd[iCol, iRow].Tag = tblWednesday[iCol - 1, i].Tag;
                                            }
                                            break;
                                        }
                                    case 3:
                                        {
                                            for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                            {


                                                grd[iCol, iRow].Value = tblThursday[iCol - 1, i].Value;
                                                grd[iCol, iRow].ContextMenuStrip = tblThursday[iCol - 1, i].ContextMenuStrip;

                                                grd[iCol, iRow].ToolTipText = tblThursday[iCol - 1, i].ToolTipText;
                                                grd[iCol, iRow].Tag = tblThursday[iCol - 1, i].Tag;
                                            }
                                            break;
                                        }
                                    case 4:
                                        {
                                            for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                            {
                                                grd[iCol, iRow].Value = tblFriday[iCol - 1, i].Value;
                                                //grd[iCol, iRow].ContextMenuStrip = tblFriday[iCol - 1, i].ContextMenuStrip;
                                                grd[iCol, iRow].ToolTipText = tblFriday[iCol - 1, i].ToolTipText;
                                                grd[iCol, iRow].Tag = tblFriday[iCol - 1, i].Tag;
                                            }
                                            break;
                                        }
                                    case 5:
                                        {
                                            for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                            {
                                                grd[iCol, iRow].Value = tblSaturday[iCol - 1, i].Value;
                                                //grd[iCol, iRow].ContextMenuStrip = tblSaturday[iCol - 1, i].ContextMenuStrip;
                                                grd[iCol, iRow].ToolTipText = tblSaturday[iCol - 1, i].ToolTipText;
                                                grd[iCol, iRow].Tag = tblSaturday[iCol - 1, i].Tag;
                                            }
                                            break;
                                        }
                                    case 6:
                                        {
                                            for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                            {
                                                grd[iCol, iRow].Value = tblSunday[iCol - 1, i].Value;
                                                //grd[iCol, iRow].ContextMenuStrip = tblSunday[iCol - 1, i].ContextMenuStrip;
                                                grd[iCol, iRow].ToolTipText = tblSunday[iCol - 1, i].ToolTipText;
                                                grd[iCol, iRow].Tag = tblSunday[iCol - 1, i].Tag;
                                            }
                                            break;
                                        }

                                }


                            }
                            //
                            // lbl
                            // 
                            Label lbl = new Label();
                            lbl.AutoSize = true;
                            lbl.BackColor = System.Drawing.Color.Transparent;
                            lbl.Dock = System.Windows.Forms.DockStyle.Top;
                            lbl.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            lbl.Location = new System.Drawing.Point(0, 0);
                            lbl.Name = "lbl";
                            lbl.Padding = new System.Windows.Forms.Padding(85, 0, 0, 0);
                            lbl.Size = new System.Drawing.Size(123, 14);
                            lbl.Text = "Class " + tblSection[0, i].Value;
                            // 
                            // panClass
                            // 
                            Panel panClass = new Panel();
                            panClass.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow;
                            panClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                            panClass.Controls.Add(grd);
                            panClass.Controls.Add(lbl);
                            panClass.Dock = System.Windows.Forms.DockStyle.Fill;
                            panClass.Location = new System.Drawing.Point(3, 3);
                            panClass.Name = "panClass" + tblSection[0, i].Value;
                            panClass.Size = new System.Drawing.Size(248, 200);
                            tblClasses.Controls.Add(panClass, count - 1, rowCount - 1);
                            grd[0, 0].Selected = false;
                        }



                        count = 0;
                        rowCount = 1;
                        objContext = new DALDataContext();
                        var _Result = (from oD in objContext.TeacherTimings
                                       join
                                           oD1 in objContext.Employees on oD.TeacherId equals oD1.EmployeeId
                                       orderby oD1.FirstName
                                       where oD.TimetableSetupId == GlobalVariabel.iTimetableSetupId
                                       select new { oD1.FirstName }).ToList();
                        //foreach (var obj in _Result)
                        //{ 



                        //}
                        for (int i = 0; i < _Result.Count; i++)
                        {
                            count++;


                            if (count % 4 == 0)
                            {

                                tblTeacher.RowCount = rowCount;
                                tblTeacher.Size = new System.Drawing.Size(1016, 203 * rowCount);
                                tblTeacher.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 203F));
                                rowCount++;
                                count = 0;
                            }
                            // grd
                            // 
                            DataGridView grd = new DataGridView();
                            DataGridViewTextBoxColumn day = new DataGridViewTextBoxColumn();
                            day.HeaderText = "Day";
                            day.Name = "day";
                            day.ReadOnly = true;
                            day.Width = 35;
                            grd.AllowUserToAddRows = false;
                            grd.AllowUserToDeleteRows = false;
                            grd.AllowUserToResizeColumns = false;
                            grd.AllowUserToResizeRows = false;
                            grd.BackgroundColor = System.Drawing.Color.LightGray;
                            grd.BorderStyle = System.Windows.Forms.BorderStyle.None;
                            grd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                            grd.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { day });
                            grd.GridColor = System.Drawing.Color.Black;
                            grd.Location = new System.Drawing.Point(0, 15);
                            grd.Margin = new System.Windows.Forms.Padding(0);
                            grd.Name = "grd" + _Result[i].FirstName;
                            grd.Tag = "" + _Result[i].FirstName;
                            grd.ReadOnly = true;
                            grd.RowHeadersVisible = false;
                            grd.Size = new System.Drawing.Size(240, 178);
                            grd.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grd_CellPainting1);
                            grd.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseLeave);
                            grd.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseEnter);
                            grd.Rows.Add("Mon"); grd.Rows.Add("Tue"); grd.Rows.Add("Wed"); grd.Rows.Add("Thu"); grd.Rows.Add("Fri"); grd.Rows.Add("Sat"); grd.Rows.Add("Sun");
                            grd[0, 0].Selected = false;



                            for (int iLoop = 1; iLoop <= tblMonday.ColumnCount; iLoop++)
                            {
                                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                                col.HeaderText = "" + iLoop;
                                col.Width = 25;
                                col.Name = "Period" + iLoop + _Result[i].FirstName;
                                col.Tag = "Period";
                                col.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                                col.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 6.75f);
                                col.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                                col.DefaultCellStyle.SelectionForeColor = Color.Black;
                                grd.Columns.Add(col);
                            }
                            backWorker.ReportProgress(70);
                            var finalresult1 = from oD in objList
                                               where oD.Teacher == _Result[i].FirstName
                                               orderby oD.Day, oD.Period, oD.Class, oD.Section
                                               select new { oD.Day, oD.Period, oD.Class, oD.Section, oD.Subject, oD.Teacher, oD.Id, oD.ShortName };

                            foreach (var obj in finalresult1)
                            {
                                switch (obj.Day)
                                {
                                    case "Monday":
                                        {
                                            grd[Convert.ToInt32(obj.Period), 0].Value = obj.Class + obj.Section;
                                            //grd[Convert.ToInt32(obj.Period), 0].ContextMenuStrip = contextMenuStrip;
                                            grd[Convert.ToInt32(obj.Period), 0].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                            grd[Convert.ToInt32(obj.Period), 0].Tag = obj.Id;
                                            break;
                                        }
                                    case "Tuesday":
                                        {
                                            grd[Convert.ToInt32(obj.Period), 1].Value = obj.Class + obj.Section;
                                            //grd[Convert.ToInt32(obj.Period), 1].ContextMenuStrip = contextMenuStrip;
                                            grd[Convert.ToInt32(obj.Period), 1].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                            grd[Convert.ToInt32(obj.Period), 1].Tag = obj.Id;
                                            break;
                                        }
                                    case "Wednesday":
                                        {
                                            grd[Convert.ToInt32(obj.Period), 2].Value = obj.Class + obj.Section;
                                            //grd[Convert.ToInt32(obj.Period), 2].ContextMenuStrip = contextMenuStrip;
                                            grd[Convert.ToInt32(obj.Period), 2].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                            grd[Convert.ToInt32(obj.Period), 2].Tag = obj.Id;
                                            break;
                                        }
                                    case "Thursday":
                                        {
                                            grd[Convert.ToInt32(obj.Period), 3].Value = obj.Class + obj.Section;
                                            //grd[Convert.ToInt32(obj.Period), 3].ContextMenuStrip = contextMenuStrip;
                                            grd[Convert.ToInt32(obj.Period), 3].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                            grd[Convert.ToInt32(obj.Period), 3].Tag = obj.Id;
                                            break;
                                        }
                                    case "Friday":
                                        {
                                            grd[Convert.ToInt32(obj.Period), 4].Value = obj.Class + obj.Section;
                                            //grd[Convert.ToInt32(obj.Period), 4].ContextMenuStrip = contextMenuStrip;
                                            grd[Convert.ToInt32(obj.Period), 4].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                            grd[Convert.ToInt32(obj.Period), 4].Tag = obj.Id;
                                            break;
                                        }
                                    case "Saturday":
                                        {
                                            grd[Convert.ToInt32(obj.Period), 5].Value = obj.Class + obj.Section;
                                            //grd[Convert.ToInt32(obj.Period), 5].ContextMenuStrip = contextMenuStrip;
                                            grd[Convert.ToInt32(obj.Period), 5].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                            grd[Convert.ToInt32(obj.Period), 5].Tag = obj.Id;
                                            break;
                                        }
                                    case "Sunday":
                                        {
                                            grd[Convert.ToInt32(obj.Period), 6].Value = obj.Class + obj.Section;
                                            //grd[Convert.ToInt32(obj.Period), 6].ContextMenuStrip = contextMenuStrip;
                                            grd[Convert.ToInt32(obj.Period), 6].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                            grd[Convert.ToInt32(obj.Period), 6].Tag = obj.Id;
                                            break;
                                        }


                                }

                            }



                            Label lbl = new Label();
                            lbl.AutoSize = true;
                            lbl.BackColor = System.Drawing.Color.Transparent;
                            lbl.Dock = System.Windows.Forms.DockStyle.Top;
                            lbl.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                            lbl.Location = new System.Drawing.Point(0, 0);
                            lbl.Name = "lbl";
                            lbl.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
                            lbl.Size = new System.Drawing.Size(123, 14);
                            lbl.Text = "" + _Result[i].FirstName;
                            // 
                            // panClass
                            // 
                            Panel panTeacher = new Panel();
                            panTeacher.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow;
                            panTeacher.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                            panTeacher.Controls.Add(grd);
                            panTeacher.Controls.Add(lbl);
                            panTeacher.Dock = System.Windows.Forms.DockStyle.Fill;
                            panTeacher.Location = new System.Drawing.Point(3, 3);
                            panTeacher.Name = "panTeacher" + _Result[i].FirstName;
                            panTeacher.Size = new System.Drawing.Size(248, 200);
                            tblTeacher.Controls.Add(panTeacher, count - 1, rowCount - 1);
                            grd[0, 0].Selected = false;


                        }

                        Generate = false;

                        backWorker.ReportProgress(100);

                    }

                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }

                    finally
                    {

                       
                    }


                }
                


      }

    



      private void button7_Click(object sender, EventArgs e)
      {
          webBrowserPreview.Print();
      }

      private void button7_Click_1(object sender, EventArgs e)
      {
          if (Generate)
          {
              tbcMain.Enabled = false;
              tbcTimetable.Enabled = false;
              TimetableProgress.Show();



              tblSection.Rows.Clear();
              tblMonday.Rows.Clear();
              tblMonday.Columns.Clear();
              tblTuesday.Rows.Clear();
              tblTuesday.Columns.Clear();
              tblWednesday.Rows.Clear();
              tblWednesday.Columns.Clear();
              tblThursday.Rows.Clear();
              tblThursday.Columns.Clear();
              tblFriday.Rows.Clear();
              tblFriday.Columns.Clear();
              tblSaturday.Rows.Clear();
              tblSaturday.Columns.Clear();
              tblSunday.Rows.Clear();
              tblSunday.Columns.Clear();





              backWorker.RunWorkerAsync();


          }
      }

      private void grdTimetableList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
      {


          try
          {

              tblSection.Rows.Clear();
              tblMonday.Rows.Clear();
              tblMonday.Columns.Clear();
              tblTuesday.Rows.Clear();
              tblTuesday.Columns.Clear();
              tblWednesday.Rows.Clear();
              tblWednesday.Columns.Clear();
              tblThursday.Rows.Clear();
              tblThursday.Columns.Clear();
              tblFriday.Rows.Clear();
              tblFriday.Columns.Clear();
              tblSaturday.Rows.Clear();
              tblSaturday.Columns.Clear();
              tblSunday.Rows.Clear();
              tblSunday.Columns.Clear();




              DALDataContext objContext = new DALDataContext();
              
              objList = new List<Timetable>();
             
             var objMaster =objContext.MasterTimetableDetails.Where(t => t.MasterTimetableId == Convert.ToInt32(grdTimetableList[0, e.RowIndex].Value)).Select(s=>s).ToList();

             foreach (var obj in objMaster)
             {
               Timetable  objListM = new Timetable();
                 objListM.Class = obj.Class;
                 objListM.Day = obj.Day;
                 objListM.Period = obj.Period;
                 objListM.Section = obj.Section;
                 objListM.ShortName = obj.ShortName;
                 objListM.Subject = obj.Subject;
                 objListM.Teacher = obj.Teacher;
                 objListM.Id = Convert.ToInt32(obj.Id);
                 objListM.RoomTimingId = Convert.ToInt32(obj.RoomTimingId);
                 objListM.TeacherTimingId= Convert.ToInt32(obj.TeacherTimingId);
                 objListM.SectionTimingId = Convert.ToInt32(obj.SectionTimingId);
                 objListM.SubjectTimingId = Convert.ToInt32(obj.SubjectTimingId);
                 objList.Add(objListM);
             }


               var finalresult = from oD in objList
                                orderby oD.Day, oD.Period, oD.Class, oD.Section
                                select new { oD.Day, oD.Period, oD.Class, oD.Section, oD.Subject, oD.Teacher };



              string str = string.Empty;


              var resultPeriod = objContext.MasterTimetables.Where(t => t.MasterTimetableId == Convert.ToInt32(grdTimetableList[0, e.RowIndex].Value)).Select(s=>s.MaxPeriod).Single();

              for (int i = 1; i < resultPeriod + 1; i++)
              {


                  DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                  col.HeaderText = "" + i;
                  col.Width = 25;
                  col.Name = "Monday" + i;
                  col.Tag = "Period";
                  col.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                  col.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 6.75f);
                  col.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                  col.DefaultCellStyle.SelectionForeColor = Color.Black;
                  this.tblMonday.Columns.Add(col);
                  col.Name = "Tuesday" + i;
                  tblTuesday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                  col.Name = "Wednesday" + i;
                  tblWednesday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                  col.Name = "Thursday" + i;
                  tblThursday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                  col.Name = "Friday" + i;
                  tblFriday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                  col.Name = "Saturday" + i;
                  tblSaturday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
                  col.Name = "Sunday" + i;
                  tblSunday.Columns.Add(tblMonday.Columns[i - 1].Clone() as DataGridViewColumn);
              }





              var resultSection = ((from oD in objList orderby oD.Class, oD.Section select new { oD.Class, oD.Section }).Distinct()).ToList();

              if (tblSection.ColumnCount <= 0)
              {
                  tblSection.Columns.Add("Class", "Class");
              }

              for (int i = 0; i < resultSection.Count; i++)
              {


                  tblSection.Rows.Add(resultSection[i].Class + resultSection[i].Section);
                  tblMonday.Rows.Add();
                  tblTuesday.Rows.Add();
                  tblWednesday.Rows.Add();
                  tblThursday.Rows.Add();
                  tblFriday.Rows.Add();
                  tblSaturday.Rows.Add();
                  tblSunday.Rows.Add();
                  tblSection[0, i].Selected = false;
                  row[i] = resultSection[i].Class + resultSection[i].Section;




              }



              Assign();

            




              int count = 0;
              int rowCount = 1;

              if (tblClasses.ColumnCount <= 0)
              {


                  this.tblClasses.BackColor = System.Drawing.Color.Transparent;
                  this.tblClasses.ColumnCount = 4;
                  this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblClasses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblClasses.Location = new System.Drawing.Point(10, 14);
                  this.tblClasses.Name = "tblClasses";
                  this.tblClasses.RowCount = 1;
                  this.tblClasses.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 207F));
                  this.tblClasses.Size = new System.Drawing.Size(1016, 206);
                  this.tblClasses.TabIndex = 15;
              }


              if (tblTeacher.ColumnCount <= 0)
              {


                  this.tblTeacher.ColumnCount = 4;
                  this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 254F));
                  this.tblTeacher.Location = new System.Drawing.Point(10, 14);
                  this.tblTeacher.Name = "tblTeacher";
                  this.tblTeacher.RowCount = 1;
                  this.tblTeacher.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 207F));
                  this.tblTeacher.Size = new System.Drawing.Size(1016, 206);
                  this.tblTeacher.TabIndex = 16;
              }


              for (int i = 0; i < tblSection.RowCount; i++)
              {
                  count++;


                  if (count % 1 == 0)
                  {

                      tblClasses.RowCount = rowCount;
                      tblClasses.Size = new System.Drawing.Size(1016, 203 * rowCount);
                      tblClasses.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 203F));
                      rowCount++;
                      count = 0;
                  }
                  // grd
                  // 
                  DataGridView grd = new DataGridView();
                  DataGridViewTextBoxColumn day = new DataGridViewTextBoxColumn();
                  day.HeaderText = "Day";
                  day.Name = "day";
                  day.ReadOnly = true;
                  day.Width = 35;
                  grd.AllowUserToAddRows = false;
                  grd.AllowUserToDeleteRows = false;
                  grd.AllowUserToResizeColumns = false;
                  grd.AllowUserToResizeRows = false;
                  grd.BackgroundColor = System.Drawing.Color.LightGray;
                  grd.BorderStyle = System.Windows.Forms.BorderStyle.None;
                  grd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                  grd.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { day });
                  grd.GridColor = System.Drawing.Color.Black;
                  grd.Location = new System.Drawing.Point(0, 15);
                  grd.Margin = new System.Windows.Forms.Padding(0);
                  grd.Name = "grd" + tblSection[0, i].Value;
                  grd.Tag = "" + tblSection[0, i].Value;
                  grd.ReadOnly = true;
                  grd.RowHeadersVisible = false;
                  grd.Size = new System.Drawing.Size(240, 178);
                  grd.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grd_CellPainting1);
                  grd.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseLeave);
                  grd.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseEnter);
                  grd.Rows.Add("Mon"); grd.Rows.Add("Tue"); grd.Rows.Add("Wed"); grd.Rows.Add("Thu"); grd.Rows.Add("Fri"); grd.Rows.Add("Sat"); grd.Rows.Add("Sun");
                  grd[0, 0].Selected = false;
                  for (int iLoop = 1; iLoop <= tblMonday.ColumnCount; iLoop++)
                  {
                      DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                      col.HeaderText = "" + iLoop;
                      col.Width = 25;
                      col.Name = "Period" + iLoop + tblSection[0, i].Value;
                      col.Tag = "Period";
                      col.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                      col.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 6.75f);
                      col.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                      col.DefaultCellStyle.SelectionForeColor = Color.Black;
                      grd.Columns.Add(col);
                  }


                  for (int iRow = 0; iRow < 7; iRow++)
                  {

                      switch (iRow)
                      {
                          case 0:
                              {
                                  for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                  {
                                      grd[iCol, iRow].Value = tblMonday[iCol - 1, i].Value;
                                      //grd[iCol, iRow].ContextMenuStrip = tblMonday[iCol - 1, i].ContextMenuStrip;
                                      grd[iCol, iRow].ToolTipText = tblMonday[iCol - 1, i].ToolTipText;
                                      grd[iCol, iRow].Tag = tblMonday[iCol - 1, i].Tag;
                                  }
                                  break;
                              }
                          case 1:
                              {
                                  for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                  {
                                      grd[iCol, iRow].Value = tblTuesday[iCol - 1, i].Value;
                                      //grd[iCol, iRow].ContextMenuStrip = tblTuesday[iCol - 1, i].ContextMenuStrip;
                                      grd[iCol, iRow].ToolTipText = tblTuesday[iCol - 1, i].ToolTipText;
                                      grd[iCol, iRow].Tag = tblTuesday[iCol - 1, i].Tag;
                                  }
                                  break;
                              }
                          case 2:
                              {
                                  for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                  {
                                      grd[iCol, iRow].Value = tblWednesday[iCol - 1, i].Value;
                                      //grd[iCol, iRow].ContextMenuStrip = tblWednesday[iCol - 1, i].ContextMenuStrip;
                                      grd[iCol, iRow].ToolTipText = tblWednesday[iCol - 1, i].ToolTipText;
                                      grd[iCol, iRow].Tag = tblWednesday[iCol - 1, i].Tag;
                                  }
                                  break;
                              }
                          case 3:
                              {
                                  for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                  {


                                      grd[iCol, iRow].Value = tblThursday[iCol - 1, i].Value;
                                      grd[iCol, iRow].ContextMenuStrip = tblThursday[iCol - 1, i].ContextMenuStrip;

                                      grd[iCol, iRow].ToolTipText = tblThursday[iCol - 1, i].ToolTipText;
                                      grd[iCol, iRow].Tag = tblThursday[iCol - 1, i].Tag;
                                  }
                                  break;
                              }
                          case 4:
                              {
                                  for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                  {
                                      grd[iCol, iRow].Value = tblFriday[iCol - 1, i].Value;
                                      //grd[iCol, iRow].ContextMenuStrip = tblFriday[iCol - 1, i].ContextMenuStrip;
                                      grd[iCol, iRow].ToolTipText = tblFriday[iCol - 1, i].ToolTipText;
                                      grd[iCol, iRow].Tag = tblFriday[iCol - 1, i].Tag;
                                  }
                                  break;
                              }
                          case 5:
                              {
                                  for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                  {
                                      grd[iCol, iRow].Value = tblSaturday[iCol - 1, i].Value;
                                      //grd[iCol, iRow].ContextMenuStrip = tblSaturday[iCol - 1, i].ContextMenuStrip;
                                      grd[iCol, iRow].ToolTipText = tblSaturday[iCol - 1, i].ToolTipText;
                                      grd[iCol, iRow].Tag = tblSaturday[iCol - 1, i].Tag;
                                  }
                                  break;
                              }
                          case 6:
                              {
                                  for (int iCol = 1; iCol < grd.ColumnCount; iCol++)
                                  {
                                      grd[iCol, iRow].Value = tblSunday[iCol - 1, i].Value;
                                      //grd[iCol, iRow].ContextMenuStrip = tblSunday[iCol - 1, i].ContextMenuStrip;
                                      grd[iCol, iRow].ToolTipText = tblSunday[iCol - 1, i].ToolTipText;
                                      grd[iCol, iRow].Tag = tblSunday[iCol - 1, i].Tag;
                                  }
                                  break;
                              }

                      }


                  }
                  //
                  // lbl
                  // 
                  Label lbl = new Label();
                  lbl.AutoSize = true;
                  lbl.BackColor = System.Drawing.Color.Transparent;
                  lbl.Dock = System.Windows.Forms.DockStyle.Top;
                  lbl.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                  lbl.Location = new System.Drawing.Point(0, 0);
                  lbl.Name = "lbl";
                  lbl.Padding = new System.Windows.Forms.Padding(85, 0, 0, 0);
                  lbl.Size = new System.Drawing.Size(123, 14);
                  lbl.Text = "Class " + tblSection[0, i].Value;
                  // 
                  // panClass
                  // 
                  Panel panClass = new Panel();
                  panClass.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow;
                  panClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                  panClass.Controls.Add(grd);
                  panClass.Controls.Add(lbl);
                  panClass.Dock = System.Windows.Forms.DockStyle.Fill;
                  panClass.Location = new System.Drawing.Point(3, 3);
                  panClass.Name = "panClass" + tblSection[0, i].Value;
                  panClass.Size = new System.Drawing.Size(248, 200);
                  tblClasses.Controls.Add(panClass, count - 1, rowCount - 1);
                  grd[0, 0].Selected = false;
              }



              count = 0;
              rowCount = 1;
              objContext = new DALDataContext();
              var _Result = (from oD in objContext.TeacherTimings
                             join
                                 oD1 in objContext.Employees on oD.TeacherId equals oD1.EmployeeId
                             orderby oD1.FirstName
                             where oD.TimetableSetupId == GlobalVariabel.iTimetableSetupId
                             select new { oD1.FirstName }).ToList();
              //foreach (var obj in _Result)
              //{ 



              //}
              for (int i = 0; i < _Result.Count; i++)
              {
                  count++;


                  if (count % 4 == 0)
                  {

                      tblTeacher.RowCount = rowCount;
                      tblTeacher.Size = new System.Drawing.Size(1016, 203 * rowCount);
                      tblTeacher.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 203F));
                      rowCount++;
                      count = 0;
                  }
                  // grd
                  // 
                  DataGridView grd = new DataGridView();
                  DataGridViewTextBoxColumn day = new DataGridViewTextBoxColumn();
                  day.HeaderText = "Day";
                  day.Name = "day";
                  day.ReadOnly = true;
                  day.Width = 35;
                  grd.AllowUserToAddRows = false;
                  grd.AllowUserToDeleteRows = false;
                  grd.AllowUserToResizeColumns = false;
                  grd.AllowUserToResizeRows = false;
                  grd.BackgroundColor = System.Drawing.Color.LightGray;
                  grd.BorderStyle = System.Windows.Forms.BorderStyle.None;
                  grd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                  grd.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { day });
                  grd.GridColor = System.Drawing.Color.Black;
                  grd.Location = new System.Drawing.Point(0, 15);
                  grd.Margin = new System.Windows.Forms.Padding(0);
                  grd.Name = "grd" + _Result[i].FirstName;
                  grd.Tag = "" + _Result[i].FirstName;
                  grd.ReadOnly = true;
                  grd.RowHeadersVisible = false;
                  grd.Size = new System.Drawing.Size(240, 178);
                  grd.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grd_CellPainting1);
                  grd.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseLeave);
                  grd.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseEnter);
                  grd.Rows.Add("Mon"); grd.Rows.Add("Tue"); grd.Rows.Add("Wed"); grd.Rows.Add("Thu"); grd.Rows.Add("Fri"); grd.Rows.Add("Sat"); grd.Rows.Add("Sun");
                  grd[0, 0].Selected = false;



                  for (int iLoop = 1; iLoop <= tblMonday.ColumnCount; iLoop++)
                  {
                      DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                      col.HeaderText = "" + iLoop;
                      col.Width = 25;
                      col.Name = "Period" + iLoop + _Result[i].FirstName;
                      col.Tag = "Period";
                      col.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                      col.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 6.75f);
                      col.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(234)))), ((int)(((byte)(255)))));
                      col.DefaultCellStyle.SelectionForeColor = Color.Black;
                      grd.Columns.Add(col);
                  }
                  backWorker.ReportProgress(70);
                  var finalresult1 = from oD in objList
                                     where oD.Teacher == _Result[i].FirstName
                                     orderby oD.Day, oD.Period, oD.Class, oD.Section
                                     select new { oD.Day, oD.Period, oD.Class, oD.Section, oD.Subject, oD.Teacher, oD.Id, oD.ShortName };

                  foreach (var obj in finalresult1)
                  {
                      switch (obj.Day)
                      {
                          case "Monday":
                              {
                                  grd[Convert.ToInt32(obj.Period), 0].Value = obj.Class + obj.Section;
                                  //grd[Convert.ToInt32(obj.Period), 0].ContextMenuStrip = contextMenuStrip;
                                  grd[Convert.ToInt32(obj.Period), 0].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                  grd[Convert.ToInt32(obj.Period), 0].Tag = obj.Id;
                                  break;
                              }
                          case "Tuesday":
                              {
                                  grd[Convert.ToInt32(obj.Period), 1].Value = obj.Class + obj.Section;
                                  //grd[Convert.ToInt32(obj.Period), 1].ContextMenuStrip = contextMenuStrip;
                                  grd[Convert.ToInt32(obj.Period), 1].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                  grd[Convert.ToInt32(obj.Period), 1].Tag = obj.Id;
                                  break;
                              }
                          case "Wednesday":
                              {
                                  grd[Convert.ToInt32(obj.Period), 2].Value = obj.Class + obj.Section;
                                  //grd[Convert.ToInt32(obj.Period), 2].ContextMenuStrip = contextMenuStrip;
                                  grd[Convert.ToInt32(obj.Period), 2].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                  grd[Convert.ToInt32(obj.Period), 2].Tag = obj.Id;
                                  break;
                              }
                          case "Thursday":
                              {
                                  grd[Convert.ToInt32(obj.Period), 3].Value = obj.Class + obj.Section;
                                  //grd[Convert.ToInt32(obj.Period), 3].ContextMenuStrip = contextMenuStrip;
                                  grd[Convert.ToInt32(obj.Period), 3].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                  grd[Convert.ToInt32(obj.Period), 3].Tag = obj.Id;
                                  break;
                              }
                          case "Friday":
                              {
                                  grd[Convert.ToInt32(obj.Period), 4].Value = obj.Class + obj.Section;
                                  //grd[Convert.ToInt32(obj.Period), 4].ContextMenuStrip = contextMenuStrip;
                                  grd[Convert.ToInt32(obj.Period), 4].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                  grd[Convert.ToInt32(obj.Period), 4].Tag = obj.Id;
                                  break;
                              }
                          case "Saturday":
                              {
                                  grd[Convert.ToInt32(obj.Period), 5].Value = obj.Class + obj.Section;
                                  //grd[Convert.ToInt32(obj.Period), 5].ContextMenuStrip = contextMenuStrip;
                                  grd[Convert.ToInt32(obj.Period), 5].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                  grd[Convert.ToInt32(obj.Period), 5].Tag = obj.Id;
                                  break;
                              }
                          case "Sunday":
                              {
                                  grd[Convert.ToInt32(obj.Period), 6].Value = obj.Class + obj.Section;
                                  //grd[Convert.ToInt32(obj.Period), 6].ContextMenuStrip = contextMenuStrip;
                                  grd[Convert.ToInt32(obj.Period), 6].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                  grd[Convert.ToInt32(obj.Period), 6].Tag = obj.Id;
                                  break;
                              }


                      }

                  }



                  Label lbl = new Label();
                  lbl.AutoSize = true;
                  lbl.BackColor = System.Drawing.Color.Transparent;
                  lbl.Dock = System.Windows.Forms.DockStyle.Top;
                  lbl.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                  lbl.Location = new System.Drawing.Point(0, 0);
                  lbl.Name = "lbl";
                  lbl.Padding = new System.Windows.Forms.Padding(90, 0, 0, 0);
                  lbl.Size = new System.Drawing.Size(123, 14);
                  lbl.Text = "" + _Result[i].FirstName;
                  // 
                  // panClass
                  // 
                  Panel panTeacher = new Panel();
                  panTeacher.BackgroundImage = global::EdoftExpress.Properties.Resources.GridShadow;
                  panTeacher.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                  panTeacher.Controls.Add(grd);
                  panTeacher.Controls.Add(lbl);
                  panTeacher.Dock = System.Windows.Forms.DockStyle.Fill;
                  panTeacher.Location = new System.Drawing.Point(3, 3);
                  panTeacher.Name = "panTeacher" + _Result[i].FirstName;
                  panTeacher.Size = new System.Drawing.Size(248, 200);
                  tblTeacher.Controls.Add(panTeacher, count - 1, rowCount - 1);
                  grd[0, 0].Selected = false;


              }

              tbcTimetable.SelectedIndex = 1;

          }
          catch (Exception ex)
          { 
          
          }

      }

      private void grdTimetableList_CellContentClick(object sender, DataGridViewCellEventArgs e)
      {

      }

     

    }
}

