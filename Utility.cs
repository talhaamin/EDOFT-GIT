using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using DomainLayer;
using DataLayer;
using Utility;
using System.Windows.Forms;



namespace EdoftExpress
{
    public static class GUIUtility
    {



        public static void SchoolDays(DataGridView grd)
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            grd.Rows.Clear();
            grd.Columns.Clear();
            for (int iCol = 0; iCol < objfrmMainTimetable.grdSchoolDays.ColumnCount; iCol++)
            {
                DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();

                if (Convert.ToBoolean(objfrmMainTimetable.grdSchoolDays[iCol, 0].Value))
                {
                    chkCol.HeaderText = objfrmMainTimetable.grdSchoolDays.Columns[iCol].HeaderText;
                    chkCol.DefaultCellStyle.BackColor = SystemColors.InactiveCaptionText;
                    chkCol.Width = 70;
                    grd.Columns.Add(chkCol);
                }
            }
            if (objfrmMainTimetable.grdSchoolDays.ColumnCount > 0)
            {
                try
                {
                    grd.Rows.Add();
                    for (int iCol = 0; iCol < grd.Columns.Count; iCol++)
                    {
                        grd[iCol, 0].Value = true;
                    }
                }
                catch (Exception ex)
                {
                   // MessageBox.Show(ex.Message);
                }
            }

        }
        public static void clone(DataGridView grdActual, bool set)
        {

        }

        public static void SchoolDaysTiming(DataGridView grdDays, DataGridView grdDaysTiming)
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            DataGridViewTextBoxColumn txtTemp = new DataGridViewTextBoxColumn();
            DataGridViewComboBoxColumn cmbTempFrom = new DataGridViewComboBoxColumn();
            DataGridViewComboBoxColumn cmbTempTo = new DataGridViewComboBoxColumn();

            int iRowIndex = 0;
            int iColIndex = 0;
            DateTime Duration = objfrmMainTimetable.dtpkFromTime.Value;
            grdDaysTiming.Rows.Clear();
            grdDaysTiming.Columns.Clear();

            cmbTempFrom.HeaderText = "From";
            cmbTempFrom.Name = "ColFrom";
            cmbTempFrom.DefaultCellStyle.BackColor = Color.AliceBlue;
            cmbTempFrom.Width = 180;
            // cmbTempFrom.
            cmbTempTo.HeaderText = "To";
            cmbTempTo.Name = "ColFrom";
            cmbTempTo.DefaultCellStyle.BackColor = Color.AliceBlue;
            cmbTempTo.Width = 180;

            txtTemp.DefaultCellStyle.BackColor = Color.AliceBlue;
            txtTemp.HeaderText = "Day";
            grdDaysTiming.Columns.Add(txtTemp);
            for (int iCol = 0; iCol < grdDays.ColumnCount; iCol++)
            {

                if (Convert.ToBoolean(grdDays[iCol, 0].Value))
                {
                    grdDaysTiming.Rows.Add();
                    grdDaysTiming[0, iRowIndex].Value = grdDays.Columns[iCol].HeaderText;
                    iRowIndex++;
                }
            }

            for (int iCol = 0; iCol < (objfrmMainTimetable.grdRecess.ColumnCount); iCol++)
            {

                if (Convert.ToBoolean(objfrmMainTimetable.grdRecess[iCol, 0].Value))
                {



                    Duration = Duration.AddMinutes(Convert.ToDouble(objfrmMainTimetable.grdRecessDuration[iColIndex, 0].Value));
                    iColIndex++;

                }

                cmbTempFrom.Items.Insert(iCol, "[ P" + (iCol + 1) + " ] " + Duration.ToShortTimeString());
                cmbTempTo.Items.Insert(iCol, "[ P" + (iCol + 1) + " ] " + Duration.ToShortTimeString());
                Duration = Duration.AddMinutes(Convert.ToDouble(objfrmMainTimetable.txtPeriodDuration.Text));
                if (iCol == objfrmMainTimetable.grdRecess.ColumnCount - 1)
                {

                    cmbTempTo.Items.Insert(iCol + 1, Duration.ToShortTimeString());

                    Duration = Duration.AddMinutes(Convert.ToDouble(objfrmMainTimetable.txtPeriodDuration.Text));
                }

            }

            grdDaysTiming.Columns.Add(cmbTempFrom);
            grdDaysTiming.Columns.Add(cmbTempTo);

        }


        public static void FromToGrid(DataGridView grdDays, DataGridView grdFrom, DataGridView grdTo, CheckState IsChecked)
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            DateTime Duration = objfrmMainTimetable.dtpkFromTime.Value;
          //  DateTime Difference = "4";
            int iRowIndex = 0;
            int iColIndex = 0;
            grdFrom.Rows.Clear();
            grdTo.Rows.Clear();
            grdFrom.Columns.Clear();
            grdTo.Columns.Clear();



            grdFrom.Columns.Add("colDays", "Days                        ");
            grdFrom.Columns[0].DefaultCellStyle.BackColor = Color.AliceBlue;
            grdTo.Columns.Add(grdFrom.Columns[0].Clone() as DataGridViewColumn);
            for (int iCol = 0; iCol < grdDays.ColumnCount; iCol++)
            {

                if (Convert.ToBoolean(grdDays[iCol, 0].Value))
                {
                    grdFrom.Rows.Add();
                    grdTo.Rows.Add();
                    grdFrom[0, iRowIndex].Value = grdDays.Columns[iCol].HeaderText;
                    grdTo[0, iRowIndex].Value = grdDays.Columns[iCol].HeaderText;
                    iRowIndex++;
                }
            }

            for (int iCol = 0; iCol < (objfrmMainTimetable.grdRecess.ColumnCount); iCol++)
            {
                DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
                DataGridViewCheckBoxColumn chkCol1 = new DataGridViewCheckBoxColumn();
                DataGridViewCheckBoxColumn chkColFrom = new DataGridViewCheckBoxColumn();
                DataGridViewCheckBoxColumn chkColTo = new DataGridViewCheckBoxColumn();
                if (Convert.ToBoolean(objfrmMainTimetable.grdRecess[iCol, 0].Value))
                {

                    chkColFrom.HeaderText = Duration.ToShortTimeString();
                    chkColFrom.DefaultCellStyle.BackColor = Color.CornflowerBlue;
                    chkColFrom.Name = "Recess";
                    chkColFrom.Width = 40;
                    chkColTo.HeaderText = Duration.ToShortTimeString();
                    chkColTo.DefaultCellStyle.BackColor = Color.CornflowerBlue;
                    chkColTo.Width = 40;
                    chkColTo.Name = "Recess";
                    grdFrom.Columns.Add(chkColFrom);
                    grdTo.Columns.Add(chkColTo);
                    Duration = Duration.AddMinutes(Convert.ToDouble(objfrmMainTimetable.grdRecessDuration[iColIndex, 0].Value));
                    iColIndex++;

                }


                chkCol.HeaderText = "" + Duration.ToShortTimeString();
                chkCol.DefaultCellStyle.BackColor = SystemColors.InactiveCaptionText;
                chkCol.Width = 40;
                grdFrom.Columns.Add(chkCol);

                chkCol1.HeaderText = "" + Duration.ToShortTimeString();
                chkCol1.DefaultCellStyle.BackColor = SystemColors.InactiveCaptionText;
                chkCol1.Width = 40;
                grdTo.Columns.Add(chkCol1);

                //  grdTo.Columns.Add(grdFrom.Columns[iCol + 1].Clone() as DataGridViewColumn);
                Duration = Duration.AddMinutes(Convert.ToDouble(objfrmMainTimetable.txtPeriodDuration.Text));

                if (iCol == objfrmMainTimetable.grdRecess.ColumnCount - 1)
                {

                    chkCol = new DataGridViewCheckBoxColumn();
                    chkCol.HeaderText = "" + Duration.ToShortTimeString();
                    chkCol.DefaultCellStyle.BackColor = SystemColors.InactiveCaptionText;
                    chkCol.Width = 40;
                    grdTo.Columns.Add(chkCol);
                   
                    if (Convert.ToString(objfrmMainTimetable.dtpkToTime.Value.ToShortTimeString()) != chkCol.HeaderText)
                    {
                      
                        // objfrmMainTimetable.txtPeriodDuration.Text = Convert.ToDateTime(objfrmMainTimetable.txtPeriodDuration.Text).AddMinutes((objfrmMainTimetable.dtpkToTime.Value - Duration)).ToString();
                      chkCol.HeaderText =Convert.ToString(Duration.AddMinutes((objfrmMainTimetable.dtpkToTime.Value - Duration).TotalMinutes).ToShortTimeString());
                    }
                    Duration = Duration.AddMinutes(Convert.ToDouble(objfrmMainTimetable.txtPeriodDuration.Text));

                    
                  
                }

            }

            if (IsChecked != CheckState.Indeterminate)
            {
                for (int iRow = 0; iRow < grdFrom.RowCount; iRow++)
                {
                    grdFrom[1, iRow].Value = true;
                    grdTo[grdTo.ColumnCount - 1, iRow].Value = true;

                }
            }
            if (IsChecked == CheckState.Checked)
            {

                for (int iCol = 1; iCol < grdFrom.ColumnCount; iCol++)
                {
                    for (int iRow = 0; iRow < grdFrom.RowCount; iRow++)
                    {
                        grdFrom[iCol, iRow].Value = true;
                    }

                }

                for (int iCol = 1; iCol < grdTo.ColumnCount; iCol++)
                {
                    for (int iRow = 0; iRow < grdTo.RowCount; iRow++)
                    {
                        grdTo[iCol, iRow].Value = true;
                    }

                }
            }
        }


        public static void LoadList(int TimetableSetupId)
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            DomainContext objContext = new DomainContext(new ManageInstitute());

            //objContext.AddField(EntityMapper.TimetableSetup., TimetableSetupId);
            //objfrmMainTimetable.grdSectionTiming.DataSource = objContext.Load(EntityMapper.Entities.SECTIONTIMING, DomainMapper.GET_SECTIONTIMING_BY_INITIALSETUPID);


            objContext.AddField(EntityMapper.SectionTiming.TIMETABLESETUPID, TimetableSetupId);
            objfrmMainTimetable.grdSectionTiming.DataSource = objContext.Load(EntityMapper.Entities.SECTIONTIMING, DomainMapper.GET_SECTIONTIMING_BY_INITIALSETUPID);
            objfrmMainTimetable.grdSectionTiming.Columns[0].Width = 330;
            objfrmMainTimetable.grdSectionTiming.Columns[1].Width = 330;
            objfrmMainTimetable.grdSectionTiming.Columns[2].Visible = false;

            objContext.AddField(EntityMapper.TeacherTiming.TIMETABLESETUPID, TimetableSetupId);
            objfrmMainTimetable.grdTeacherTimingList.DataSource = objContext.Load(EntityMapper.Entities.TEACHERTIMING, DomainMapper.GET_TEACHERTIMING_BY_INITIALSETUPID);
            objfrmMainTimetable.grdTeacherTimingList.Columns[0].Width = 330;
            objfrmMainTimetable.grdTeacherTimingList.Columns[1].Width = 330;
            objfrmMainTimetable.grdTeacherTimingList.Columns[2].Visible = false;

            objContext.AddField(EntityMapper.SubjectTiming.TIMETABLESETUPID, TimetableSetupId);
            objfrmMainTimetable.grdSublectList.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTTIMING, DomainMapper.GET_SUBJECTTIMING_BY_INITIALSETUPID);
            objfrmMainTimetable.grdSublectList.Columns[0].Width = 221;
            objfrmMainTimetable.grdSublectList.Columns[1].Width = 221;
            objfrmMainTimetable.grdSublectList.Columns[2].Width = 221;
            objfrmMainTimetable.grdSublectList.Columns[3].Visible = false;

            objContext.AddField(EntityMapper.SubjectRelation.TIMETABLESETUPID, TimetableSetupId);
            objfrmMainTimetable.grdSubjectGroupList.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTRELATION, DomainMapper.GET_SUBJECTRELATION_BY_INITIALSETUPID);
            objfrmMainTimetable.grdSubjectGroupList.Columns[0].Width = 665;
            objfrmMainTimetable.grdSubjectGroupList.Columns[1].Visible = false;

            objContext.AddField(EntityMapper.RoomTiming.TIMETABLESETUPID, TimetableSetupId);
            //objfrmMainTimetable.grdRoomList.DataSource = objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_INITIALSETUPID);
            //objfrmMainTimetable.grdRoomList.Columns[0].Width = 220;
            //objfrmMainTimetable.grdRoomList.Columns[1].Width = 220;
            //objfrmMainTimetable.grdRoomList.Columns[2].Width = 220;
            //objfrmMainTimetable.grdRoomList.Columns[3].Visible = false;
        }


        public static void LoadInitialSetup()
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            objContext.AddField(EntityMapper.TimetableSetup.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
            objContext.Load(EntityMapper.Entities.TIMETABLESETUP, DomainMapper.GET_TIMETABLESETUP_BY_ID);

            objfrmMainTimetable.dtpkFromTime.Value = Convert.ToDateTime(objContext.BusinessObject.DataList[0].ConvertTimetableSetup().FromTime);
            objfrmMainTimetable.dtpkToTime.Value = Convert.ToDateTime(objContext.BusinessObject.DataList[0].ConvertTimetableSetup().ToTime);
            objfrmMainTimetable.numudPeriods.Value = Convert.ToDecimal(objContext.BusinessObject.DataList[0].ConvertTimetableSetup().MaxPeriod);
            objfrmMainTimetable.txtPeriodDuration.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertTimetableSetup().PeriodDuration);



            objContext.AddField(EntityMapper.Recess.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
            objContext.Load(EntityMapper.Entities.RECESS, DomainMapper.GET_RECESS_BY_INITIALSETUPID);
            funcRecessOccupancy();
            for (int iCol = 0; iCol < objContext.BusinessObject.DataList.Count; iCol++)
            {
                objfrmMainTimetable.grdRecess[Convert.ToInt32(objContext.BusinessObject.DataList[iCol].ConvertRecess().RecessOccupancy), 0].Value = true;

            }
            funcDurationGrid();
            for (int iCol = 0; iCol < objContext.BusinessObject.DataList.Count; iCol++)
            {
                objfrmMainTimetable.grdRecessDuration[iCol, 0].Value = objContext.BusinessObject.DataList[iCol].ConvertRecess().RecessDuration;
            }



            objContext.AddField(EntityMapper.SchoolDays.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
            objContext.Load(EntityMapper.Entities.SCHOOLDAYS, DomainMapper.GET_SCHOOLDAY_BY_INITIALSETUPID);
            for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
            {
                for (int iLoop = 0; iLoop < 7; iLoop++)
                {


                    if (objfrmMainTimetable.grdSchoolDays.Columns[iLoop].HeaderText == objContext.BusinessObject.DataList[i].ConvertSchoolDay().Day)
                    {
                        objfrmMainTimetable.grdSchoolDays[iLoop, 0].Value = true;

                    }

                  

                }
            }
            GUIUtility.FromToGrid(objfrmMainTimetable.grdSchoolDays, objfrmMainTimetable.grdFromSchool, objfrmMainTimetable.grdToSchool, CheckState.Indeterminate);

            objContext.AddField(EntityMapper.SchoolDays.TIMETABLESETUPID, GlobalVariabel.iTimetableSetupId);
            objContext.Load(EntityMapper.Entities.SCHOOLDAYS, DomainMapper.GET_SCHOOLDAY_BY_INITIALSETUPID);
           
            for (int iRow = 0; iRow < objfrmMainTimetable.grdFromSchool.RowCount; iRow++)
            {

                for (int iCol = 1; iCol < objfrmMainTimetable.grdFromSchool.ColumnCount; iCol++)
                {
                    if (objfrmMainTimetable.grdFromSchool.Columns[iCol].HeaderText == Convert.ToDateTime(objContext.BusinessObject.DataList[iRow].ConvertSchoolDay().FirstPeriod).ToShortTimeString())
                    {
                        objfrmMainTimetable.grdFromSchool[iCol, iRow].Value = true;

                        for (int i = iCol; i > 0; i--)
                        {
                            objfrmMainTimetable.grdToSchool[i, iRow].Style.BackColor = Color.Red;

                        }

                    }                   

                }
                for (int iCol = 1; iCol < objfrmMainTimetable.grdToSchool.ColumnCount; iCol++)
                {
                    if (objfrmMainTimetable.grdToSchool.Columns[iCol].HeaderText == Convert.ToDateTime(objContext.BusinessObject.DataList[iRow].ConvertSchoolDay().LastPeriod).ToShortTimeString())
                    {
                      objfrmMainTimetable.grdToSchool[iCol, iRow].Value = true;              
                    
                    }                                    

                }
            }

           // OffTiming(objfrmMainTimetable.grdFromSchool, objfrmMainTimetable.grdToSchool);



            
            GUIUtility.SchoolDays(objfrmMainTimetable.grdSectionDays);
            GUIUtility.FromToGrid(objfrmMainTimetable.grdSectionDays, objfrmMainTimetable.grdFromSection, objfrmMainTimetable.grdToSection, CheckState.Unchecked);
            GUIUtility.SchoolDays(objfrmMainTimetable.grdTeacherDays);
            GUIUtility.FromToGrid(objfrmMainTimetable.grdTeacherDays, objfrmMainTimetable.grdFromTeacher, objfrmMainTimetable.grdToTeacher, CheckState.Checked);
            GUIUtility.SchoolDays(objfrmMainTimetable.grdSubjectDays);
            GUIUtility.FromToGrid(objfrmMainTimetable.grdSubjectDays, objfrmMainTimetable.grdFromSubject, objfrmMainTimetable.grdToSubject, CheckState.Checked);
            //GUIUtility.SchoolDays(objfrmMainTimetable.grdRoomDays);
           // GUIUtility.FromToGrid(objfrmMainTimetable.grdRoomDays, objfrmMainTimetable.grdFromRoom, objfrmMainTimetable.grdToRoom, CheckState.Checked);
            OffTiming(objfrmMainTimetable.grdFromSection, objfrmMainTimetable.grdToSection,true);
            OffTiming(objfrmMainTimetable.grdFromTeacher, objfrmMainTimetable.grdFromTeacher,true);
            OffTiming(objfrmMainTimetable.grdFromSubject, objfrmMainTimetable.grdFromSubject,true);
           // OffTiming(objfrmMainTimetable.grdFromRoom, objfrmMainTimetable.grdFromRoom,true);
        }
        public static void funcRecessOccupancy()
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            objfrmMainTimetable.grdRecess.Rows.Clear();
            objfrmMainTimetable.grdRecess.Columns.Clear();
            objfrmMainTimetable.grdRecessDuration.Rows.Clear();
            objfrmMainTimetable.grdRecessDuration.Columns.Clear();

            for (int iCol = 0; iCol < objfrmMainTimetable.numudPeriods.Value; iCol++)
            {

                DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                chk.Width = 50;
                chk.DefaultCellStyle.BackColor = System.Drawing.SystemColors.InactiveCaptionText;

                chk.HeaderText = "P" + (iCol + 1);

                objfrmMainTimetable.grdRecess.Columns.Add(chk);

            }
            if (objfrmMainTimetable.numudPeriods.Value > 0)
            {
                objfrmMainTimetable.grdRecess.Rows.Add();

                objfrmMainTimetable.grdRecess[objfrmMainTimetable.grdRecess.ColumnCount / 2, 0].Value = true;

            }
            funcDurationGrid();
            objfrmMainTimetable.btnDoneRecessDuration.Focus();

        }

        public static void funcDurationGrid()
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            int RecessNo = 0;
            objfrmMainTimetable.grdRecessDuration.Rows.Clear();
            objfrmMainTimetable.grdRecessDuration.Columns.Clear();

            for (int iCol = 0; iCol < objfrmMainTimetable.grdRecess.ColumnCount; iCol++)
            {
                if (Convert.ToBoolean(objfrmMainTimetable.grdRecess[iCol, 0].Value))
                {
                    RecessNo++;
                    DataGridViewTextBoxColumn txt = new DataGridViewTextBoxColumn();
                    txt.Width = 70;

                    txt.HeaderText = "Recess" + RecessNo;
                    objfrmMainTimetable.grdRecessDuration.Columns.Add(txt);

                }

            }

            if (objfrmMainTimetable.grdRecessDuration.ColumnCount > 0)
            {
                objfrmMainTimetable.grdRecessDuration.Rows.Add();
                for (int iCol = 0; iCol < objfrmMainTimetable.grdRecessDuration.ColumnCount; iCol++)
                {
                    objfrmMainTimetable.grdRecessDuration[iCol, 0].Value = "30";
                }
            }

        }

        public static void grdFromSchoolCellContentClick(DataGridView grdFrom, DataGridView grdTo)
        {
            //grdTo.Rows[e.RowIndex].ReadOnly = false;
            //grdToSchool_CellContentClick(sender, e);

            //for (int iLoop = 1; iLoop < grdFromSchool.Columns.Count - 1; iLoop++)
            //{
            //    grdFromSchool[iLoop, e.RowIndex].Value = false;
            //}

            //for (int iLoop1 = 0; iLoop1 < e.ColumnIndex + 1; iLoop1++)
            //{
            //    grdToSchool[iLoop1, e.RowIndex].ReadOnly = true;
            //}
        }
        public static void grdToSchoolCellContentClick(DataGridView grdTo)
        {
            //for (int iLoop = 1; iLoop < grdToSchool.Columns.Count; iLoop++)
            //{
            //    grdToSchool[iLoop, e.RowIndex].Value = false;
            //}


        }

        public static void grdToOffTiming(int iRow, int iCol, DataGridView grdFromGrid, DataGridView grdToGrid)
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            objfrmMainTimetable.grdToSection.Rows[iRow].ReadOnly = false;
            for (int iLoop = 1; iLoop < objfrmMainTimetable.grdFromSection.Columns.Count; iLoop++)
            {
                objfrmMainTimetable.grdFromSection[iLoop, iRow].Value = false;

            }

            for (int iLoop = 1; iLoop < objfrmMainTimetable.grdFromSection.Columns.Count; iLoop++)
            {

                if (Convert.ToBoolean(objfrmMainTimetable.grdToSchool[iLoop, iRow].Value))
                {
                    break;
                }
                objfrmMainTimetable.grdToSection[iLoop, iRow].Style.BackColor = System.Drawing.SystemColors.InactiveCaptionText;

                if (Convert.ToString(objfrmMainTimetable.grdToSection.Columns[iLoop].Name) == "Recess")
                {
                    objfrmMainTimetable.grdToSection[iLoop, iRow].Style.BackColor = Color.CornflowerBlue;
                }
            }
            for (int iLoop1 = 1; iLoop1 < iCol + 1; iLoop1++)
            {
                objfrmMainTimetable.grdToSection[iLoop1, iRow].ReadOnly = true;
                objfrmMainTimetable.grdToSection[iLoop1, iRow].Value = false;
                objfrmMainTimetable.grdToSection[iLoop1, iRow].Style.BackColor = Color.Red;
            }
        }


        public static void LoadSectionTiming()
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];

            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.SectionTiming.SECTIONTIMINGID, GlobalVariabel.iSectionTimingId);
                objContext.Load(EntityMapper.Entities.SECTIONTIMING, DomainMapper.GET_SECTIONTIMING_BY_ID);
                objfrmMainTimetable.cmbSectionClass.SelectedValue = objContext.BusinessObject.DataList[0].ConvertSectionTiming().ClassId;
                objfrmMainTimetable.cmbSection.SelectedValue = objContext.BusinessObject.DataList[0].ConvertSectionTiming().SectionId;

                objContext.AddField(EntityMapper.SectionDaysTiming.SECTIONTIMINGID, GlobalVariabel.iSectionTimingId);
                objContext.Load(EntityMapper.Entities.SECTIONDAYSTIMING, DomainMapper.GET_SECTIONDAYSTIMING_BY_SECTIONTIMINGID);
                for (int i = 0; i < objfrmMainTimetable.grdSectionDays.ColumnCount; i++)
                {
                    objfrmMainTimetable.grdSectionDays[i, 0].Value = false;
                }

                for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
                {
                    for (int iLoop = 0; iLoop < objfrmMainTimetable.grdSectionDays.ColumnCount; iLoop++)
                    {


                        if (objfrmMainTimetable.grdSectionDays.Columns[iLoop].HeaderText == Convert.ToString(objContext.BusinessObject.DataList[i].ConvertSectionDaysTiming().Day))
                        {
                            objfrmMainTimetable.grdSectionDays[iLoop, 0].Value = true;

                        }



                    }
                }
                GUIUtility.FromToGrid(objfrmMainTimetable.grdSectionDays, objfrmMainTimetable.grdFromSection, objfrmMainTimetable.grdToSection, CheckState.Indeterminate);


                objContext.AddField(EntityMapper.SectionDaysTiming.SECTIONTIMINGID, GlobalVariabel.iSectionTimingId);
                objContext.Load(EntityMapper.Entities.SECTIONDAYSTIMING, DomainMapper.GET_SECTIONDAYSTIMING_BY_SECTIONTIMINGID);
                for (int iRow = 0; iRow < objfrmMainTimetable.grdFromSection.RowCount; iRow++)
                {

                    for (int iCol = 1; iCol < objfrmMainTimetable.grdFromSection.ColumnCount; iCol++)
                    {
                        if (objfrmMainTimetable.grdFromSection.Columns[iCol].HeaderText == Convert.ToDateTime(objContext.BusinessObject.DataList[iRow].ConvertSectionDaysTiming().FirstPeriod).ToShortTimeString())
                        {
                            GUIUtility.grdToOffTiming(iRow, iCol, objfrmMainTimetable.grdFromSection, objfrmMainTimetable.grdToSection);
                            objfrmMainTimetable.grdFromSection[iCol, iRow].Value = true;


                        }

                    }
                    for (int iCol = 1; iCol < objfrmMainTimetable.grdToSection.ColumnCount; iCol++)
                    {
                        if (objfrmMainTimetable.grdToSection.Columns[iCol].HeaderText == Convert.ToDateTime(objContext.BusinessObject.DataList[iRow].ConvertSectionDaysTiming().LastPeriod).ToShortTimeString())
                        {
                            objfrmMainTimetable.grdToSection[iCol, iRow].Value = true;

                        }

                    }

                }





                objfrmMainTimetable.tbcSection.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        public static void LoadTeacherTiming()
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            int[] iArray = new int[7];
            int iCount = 0;
            objfrmMainTimetable.grdTeacherSubject.Rows.Clear();
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.TeacherTiming.TEACHERTIMINGID, GlobalVariabel.iTeacherTimingId);
                objContext.Load(EntityMapper.Entities.TEACHERTIMING, DomainMapper.GET_TEACHERTIMING_BY_ID);
                objfrmMainTimetable.cmbTeacher.SelectedValue = objContext.BusinessObject.DataList[0].ConvertTeacherTiming().TeacherId;
                objfrmMainTimetable.numudTeacherPeriod.Value = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertTeacherTiming().PeriodsPerDay);
                for (int i = 0; i < objfrmMainTimetable.grdTeacherDays.ColumnCount; i++)
                {
                    objfrmMainTimetable.grdTeacherDays[i, 0].Value = false;
                }
                objContext.AddField(EntityMapper.TeacherAvailability.TEACHERTIMINGID, GlobalVariabel.iTeacherTimingId);
                objContext.Load(EntityMapper.Entities.TEACHERAVAILABILITY, DomainMapper.GET_TEACHERAVAILABILITY_BY_TEACHERTIMINGID);

                for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
                {
                    for (int iLoop = 0; iLoop < objfrmMainTimetable.grdTeacherDays.ColumnCount; iLoop++)
                    {


                        if (objfrmMainTimetable.grdTeacherDays.Columns[iLoop].HeaderText == Convert.ToString(objContext.BusinessObject.DataList[i].ConvertTeacherAvailability().Day))
                        {
                            objfrmMainTimetable.grdTeacherDays[iLoop, 0].Value = true;
                            iArray[i] = objContext.BusinessObject.DataList[i].ConvertTeacherAvailability().TeacherAvailabilityId;
                            iCount++;
                        }



                    }
                }

                GUIUtility.FromToGrid(objfrmMainTimetable.grdTeacherDays, objfrmMainTimetable.grdFromTeacher, objfrmMainTimetable.grdToTeacher, CheckState.Indeterminate);

                for (int i = 0; i < iCount; i++)
                {
                    objContext.AddField(EntityMapper.TeacherAvailabilityDetail.TEACHERAVAILABILITYID, iArray[i]);
                    objContext.Load(EntityMapper.Entities.TEACHERAVAILABILITYDETAIL, DomainMapper.GET_TEACHERAVAILABILITYDETAIL_BY_TEACHERAVAILABILITYID);


                    for (int iCol = 0; iCol < objContext.BusinessObject.DataList.Count; iCol++)
                    {
                        objfrmMainTimetable.grdFromTeacher[Convert.ToInt32(objContext.BusinessObject.DataList[iCol].ConvertTeacherAvailabilityDetail().Period), i].Value = true;

                    }

                }

                GUIUtility.OffTiming(objfrmMainTimetable.grdFromTeacher, objfrmMainTimetable.grdFromTeacher,false);
                objContext.AddField(EntityMapper.TeacherClassSubject.TEACHERTIMINGID, GlobalVariabel.iTeacherTimingId);
                objContext.Load(EntityMapper.Entities.TEACHERCLASSSUBJECT, DomainMapper.GET_TEACHERCLASSSUBJECT_BY_TEACHERTIMINGID);
                objfrmMainTimetable.grdTeacherSubject.Rows.Clear();

                for (int iRow = 0; iRow < objContext.BusinessObject.DataList.Count; iRow++)
                {
                    Hashtable objHash = new Hashtable();
                    objHash = objContext.BusinessObject.DataList[iRow].ConvertHashTable();
                    objfrmMainTimetable.grdTeacherSubject.Rows.Add("Delete", objHash["Class"], objHash["Section"], objHash["Subject"], objHash["ClassId"], objHash["SubjectId"], objHash["SectionId"]);

                }
                objfrmMainTimetable.tbcTeacher.SelectedIndex = 1;
                //GlobalVariabel.iTeacherTimingId = Convert.ToInt32(objfrmMainTimetable.grdTeacherTimingList[2, RowIndex].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public static void LoadSubjectTiming()
        {

            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"]; 
            int[] iArray = new int[7];
            int iCount = 0;
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                objContext.AddField(EntityMapper.SubjectTiming.SUBJECTTIMINGID, GlobalVariabel.iSubjectTimingId);
                objContext.Load(EntityMapper.Entities.SUBJECTTIMING, DomainMapper.GET_SUBJECTTIMING_BY_ID);
                objfrmMainTimetable.cmbSubjectClass.SelectedValue = objContext.BusinessObject.DataList[0].ConvertSubjectTiming().ClassId;
                objfrmMainTimetable.cmbSubject.SelectedValue = objContext.BusinessObject.DataList[0].ConvertSubjectTiming().SubjectId;
                objfrmMainTimetable.txtShortSubjectName.Text = objContext.BusinessObject.DataList[0].ConvertSubjectTiming().ShortName;
                objfrmMainTimetable.numudPeriodPerWeek.Value = Convert.ToDecimal(objContext.BusinessObject.DataList[0].ConvertSubjectTiming().PerWeek);
                objfrmMainTimetable.cmbDoublePeriod.SelectedIndex = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertSubjectTiming().DoublePeriod);
                objfrmMainTimetable.cmbFirst.SelectedIndex = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertSubjectTiming().First);
                objfrmMainTimetable.cmbBefore.SelectedIndex = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertSubjectTiming().Before);
                objfrmMainTimetable.cmbAfter.SelectedIndex = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertSubjectTiming().After);
                objfrmMainTimetable.cmbLast.SelectedIndex = Convert.ToInt32(objContext.BusinessObject.DataList[0].ConvertSubjectTiming().Last);
                for (int i = 0; i < objfrmMainTimetable.grdSubjectDays.ColumnCount; i++)
                {
                    objfrmMainTimetable.grdSubjectDays[i, 0].Value = false;
                }

                objContext.AddField(EntityMapper.SubjectAvailability.SUBJECTTIMINGID, GlobalVariabel.iSubjectTimingId);
                objContext.Load(EntityMapper.Entities.SUBJECTAVAILABILITY, DomainMapper.GET_SUBJECTAVAILABILITY_BY_SUBJECTTIMINGID);

                for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
                {
                    for (int iLoop = 0; iLoop < objfrmMainTimetable.grdSubjectDays.ColumnCount; iLoop++)
                    {


                        if (objfrmMainTimetable.grdSubjectDays.Columns[iLoop].HeaderText == Convert.ToString(objContext.BusinessObject.DataList[i].ConvertSubjectAvailability().Day))
                        {
                            objfrmMainTimetable.grdSubjectDays[iLoop, 0].Value = true;
                            iArray[i] = objContext.BusinessObject.DataList[i].ConvertSubjectAvailability().SubjectAvailabilityId;
                            iCount++;
                        }



                    }
                }
                GUIUtility.FromToGrid(objfrmMainTimetable.grdSubjectDays, objfrmMainTimetable.grdFromSubject, objfrmMainTimetable.grdToSubject, CheckState.Indeterminate);

                for (int i = 0; i < iCount; i++)
                {
                    objContext.AddField(EntityMapper.SubjectAvailabilityDetail.SUBJECTAVAILABILITYID, iArray[i]);
                    objContext.Load(EntityMapper.Entities.SUBJECTAVAILABILITYDETAIL, DomainMapper.GET_SUBJECTAVAILABILITYDETAIL_BY_SUBJECTAVAILABILITYID);


                    for (int iCol = 0; iCol < objContext.BusinessObject.DataList.Count; iCol++)
                    {
                        objfrmMainTimetable.grdFromSubject[Convert.ToInt32(objContext.BusinessObject.DataList[iCol].ConvertSubjectAvailabilityDetail().Period), i].Value = true;

                    }

                }
                GUIUtility.OffTiming(objfrmMainTimetable.grdFromSubject, objfrmMainTimetable.grdFromSubject,false);


                //GlobalVariabel.iSubjectTimingId = Convert.ToInt32(grdSublectList[3, e.RowIndex].Value);
                objfrmMainTimetable.tbcSubject.SelectedIndex = 2;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        public static void LoadSubjectGroup()
        {
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"]; 

            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                objContext.AddField(EntityMapper.SubjectRelation.SUBJECTRELATIONID, GlobalVariabel.iSubjectRelationId);
                objContext.Load(EntityMapper.Entities.SUBJECTRELATION, DomainMapper.GET_SUBJECTRELATION_BY_ID);
                objfrmMainTimetable.cmbSubjectrelationClass.SelectedValue = objContext.BusinessObject.DataList[0].ConvertSubjectRelation().ClassId;

                foreach (Control ctr in objfrmMainTimetable.grpSubjectGroup.Controls)
                {
                    RadioButton rdtTemp = ctr as RadioButton;

                    if (rdtTemp != null)
                    {
                        if (rdtTemp.Tag.ToString() == Convert.ToString(objContext.BusinessObject.DataList[0].ConvertSubjectRelation().QuestionNo))
                        {
                            rdtTemp.Checked = true;

                        }
                        else
                        {
                            rdtTemp.Checked = false;
                        }

                    }
                }
                objContext.AddField(EntityMapper.SubjectRelationDetail.SUBJECTRELATIONID, GlobalVariabel.iSubjectRelationId );
                objfrmMainTimetable.lstSubjectRelation.DisplayMember = "SubjectName";
                objfrmMainTimetable.lstSubjectRelation.ValueMember = "SubjectId";
                //objfrmMainTimetable.lstSubjectRelation.DataSource = objContext.Load(EntityMapper.Entities.SUBJECTRELATIONDETAIL, DomainMapper.GET_SUBJECTRELATIONDETAIL_BY_SUBJECTRELATIONIDID);
                objContext.Load(EntityMapper.Entities.SUBJECTRELATIONDETAIL, DomainMapper.GET_SUBJECTRELATIONDETAIL_BY_SUBJECTRELATIONIDID);
                Hashtable objHash = new Hashtable();
                objfrmMainTimetable.lstSubjectRelation.Items.Clear();

                for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                {
                    objHash = objContext.BusinessObject.DataList[iLoop].ConvertHashTable();
                    MessageBox.Show(objHash["Subjectid"].ToString());

                    for (int i = 0; i < objfrmMainTimetable.lstSubject.Items.Count; i++)
                    {
                        objfrmMainTimetable.lstSubject.SelectedIndex = i;

                        if (objfrmMainTimetable.lstSubject.SelectedValue.ToString() == objHash["SubjectId"].ToString())
                        {
                            objfrmMainTimetable.lstSubjectRelation.Items.Add(objfrmMainTimetable.lstSubject.Items[i]);
                        
                        }
                    
                    }

                       
                }

            
               //foreach (var obj in resultSubject)
               //{
                
               //    objfrmMainTimetable.lstSubjectRelation.Items.Add(obj);
                              
               //}


                //GlobalVariabel.iSubjectRelationId = Convert.ToInt32(grdSubjectGroupList[1, e.RowIndex].Value);
                objfrmMainTimetable.tbcSubject.SelectedIndex = 3;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        
        }

        //public static void LoadRoomTiming()
        //{
        //    frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"]; 

            
        //    int[] iArray = new int[7];
        //    int iCount = 0;
        //    //GlobalVariabel.iRoomTimingId = Convert.ToInt32(grdRoomList[3, e.RowIndex].Value);
        //    DomainContext objContext = new DomainContext(new ManageInstitute());
        //    try
        //    {
        //        objContext.AddField(EntityMapper.RoomTiming.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //        objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_ID);
        //       // objfrmMainTimetable.cmbBuilding.SelectedValue = objContext.BusinessObject.DataList[0].ConvertRoomTiming().BuildingId;
        //      //  objfrmMainTimetable.cmbFloor.SelectedValue = objContext.BusinessObject.DataList[0].ConvertRoomTiming().FloorId;
        //      //  objfrmMainTimetable.cmbRoom.SelectedValue = objContext.BusinessObject.DataList[0].ConvertRoomTiming().RoomId;


        //        for (int i = 0; i < objfrmMainTimetable.grdRoomDays.ColumnCount; i++)
        //        {
        //            objfrmMainTimetable.grdRoomDays[i, 0].Value = false;
        //        }

        //        objContext.AddField(EntityMapper.RoomAvailability.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //        objContext.Load(EntityMapper.Entities.ROOMAVAILABILITY, DomainMapper.GET_ROOMAVAILABILITY_BY_ROOMTIMINGID);

        //        for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
        //        {
        //            for (int iLoop = 0; iLoop < objfrmMainTimetable.grdRoomDays.ColumnCount; iLoop++)
        //            {


        //                if (objfrmMainTimetable.grdRoomDays.Columns[iLoop].HeaderText == Convert.ToString(objContext.BusinessObject.DataList[i].ConvertRoomAvailability().Day))
        //                {
        //                    objfrmMainTimetable.grdRoomDays[iLoop, 0].Value = true;
        //                    iArray[i] = objContext.BusinessObject.DataList[i].ConvertRoomAvailability().RoomAvailabilityId;
        //                    iCount++;
        //                }
        //            }
        //        }
        //        GUIUtility.FromToGrid(objfrmMainTimetable.grdRoomDays, objfrmMainTimetable.grdFromRoom, objfrmMainTimetable.grdToRoom, CheckState.Indeterminate);

        //        for (int i = 0; i < iCount; i++)
        //        {
        //            objContext.AddField(EntityMapper.RoomAvailabilityDetail.ROOMAVAILABILITYID, iArray[i]);
        //            objContext.Load(EntityMapper.Entities.ROOMAVAILABILITYDETAIL, DomainMapper.GET_ROOMAVAILABILITYDETAIL_BY_ROOMAVAILABILITYID);


        //            for (int iCol = 0; iCol < objContext.BusinessObject.DataList.Count; iCol++)
        //            {
        //                objfrmMainTimetable.grdFromRoom[Convert.ToInt32(objContext.BusinessObject.DataList[iCol].ConvertRoomAvailabilityDetail().Period), i].Value = true;

        //            }

        //        }
        //        GUIUtility.OffTiming(objfrmMainTimetable.grdFromRoom, objfrmMainTimetable.grdFromRoom,false);
        //        objContext.AddField(EntityMapper.RoomFor.ROOMTIMINGID, GlobalVariabel.iRoomTimingId);
        //        objContext.Load(EntityMapper.Entities.ROOMFOR, DomainMapper.GET_ROOMFOR_BY_ROOMTIMINGID);
        //        objfrmMainTimetable.grdClassRoom.Rows.Clear();
        //        Hashtable objHash;

        //        for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
        //        {
        //            objHash = objContext.BusinessObject.DataList[iLoop].ConvertHashTable();
        //            objfrmMainTimetable.grdClassRoom.Rows.Add("Delete", objHash["ClassName"], objHash["SectionName"],objHash["ClassId"],objHash["SectionId"]);
        //        }

        //        objfrmMainTimetable.tbcRoom.SelectedIndex = 1;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        
        //}

        public static void GenerateMaster()
        {
            //int iP = 1;
            //frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"]; 
            //DataGridViewTextBoxColumn grdCol;
            //grdCol = new DataGridViewTextBoxColumn();
           
            //grdCol.HeaderText = "Days";
            //grdCol.Name = "colDay";
            //grdCol.DefaultCellStyle.BackColor = Color.AliceBlue;
            //objfrmMainTimetable.grdMaster.Columns.Add(grdCol);
            //DomainContext objContext = new DomainContext(new ManageInstitute());
            //objContext.AddField(EntityMapper.SchoolDays.TIMETABLESETUPID,GlobalVariabel.iTimetableSetupId);
            //objContext.Load(EntityMapper.Entities.SCHOOLDAYS, DomainMapper.GET_SCHOOLDAY_BY_INITIALSETUPID);
            //for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
            //{
            //    objfrmMainTimetable.grdMaster.Rows.Add();
            //    objfrmMainTimetable.grdMaster.Rows[iLoop].Height=100;
            //    objfrmMainTimetable.grdMaster[0, iLoop].Value = objContext.BusinessObject.DataList[iLoop].ConvertSchoolDay().Day;
            
            //}

            //for (int iLoop = 1; iLoop < objfrmMainTimetable.grdFromSchool.Columns.Count; iLoop++)
            //{
            //    grdCol = new DataGridViewTextBoxColumn();
            //    grdCol.Name = "iCol" + iLoop;
            //    grdCol.DefaultCellStyle.BackColor = objfrmMainTimetable.grdFromSchool.Columns[iLoop].DefaultCellStyle.BackColor;
            //    if (objfrmMainTimetable.grdFromSchool.Columns[iLoop].DefaultCellStyle.BackColor == Color.CornflowerBlue)
            //    {
            //        grdCol.HeaderText =objfrmMainTimetable.grdFromSchool.Columns[iLoop].HeaderText;
            //    }
            //    else
            //    {
            //        grdCol.HeaderText = "P" + iP + "   " + objfrmMainTimetable.grdFromSchool.Columns[iLoop].HeaderText;
            //        iP++;
            //    }
            //    objfrmMainTimetable.grdMaster.Columns.Add(grdCol);
            //}
        
        }

        public static void CompileRooms()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            frmTimetablePopup objfrmTimetablePopup = new frmTimetablePopup();
            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            frmTimetablePopup objfrmTimetablePopup1 = (frmTimetablePopup)Application.OpenForms["frmTimetablePopup"];

         
              

            objContext.AddField(EntityMapper.RoomTiming.TIMETABLESETUPID,GlobalVariabel.iTimetableSetupId);
            objContext.Load(EntityMapper.Entities.ROOMTIMING,DomainMapper.GET_ROOMTIMING_BY_INITIALSETUPIDT);
            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
            {

                Hashtable objHash = new Hashtable();
                objHash= objContext.BusinessObject.DataList[iLoop].ConvertHashTable();
                Label lblNew = new Label();
                PictureBox picNew = new PictureBox();
                DataGridView grd = new DataGridView();
                picNew.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
                picNew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                picNew.Dock = System.Windows.Forms.DockStyle.Bottom;
                picNew.Location = new System.Drawing.Point(0, 139);
                picNew.Name = "pictureBox1";
                picNew.Size = new System.Drawing.Size(234, 5);
                picNew.TabIndex = 2;
                picNew.TabStop = false;
                lblNew.Text = "Room # " + objHash["Room"];
                lblNew.Name = objHash["RoomTimingId"].ToString();
                lblNew.Tag = "Building: " + objHash["Building"]+"\nFloor: "+objHash["Floor"];
                lblNew.ForeColor = Color.Black;
                lblNew.Dock = DockStyle.Top;
                lblNew.BackColor = Color.Transparent;
                lblNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                grd.GridColor = Color.Black;
                grd.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
                grd.AllowUserToAddRows = false;
                grd.RowHeadersVisible = false;
                grd.AllowUserToResizeRows = false;
                grd.AllowUserToResizeColumns = false;
                grd.AllowUserToOrderColumns = false;
                grd.AllowUserToDeleteRows = false;
                //for (int iCol = 0; iCol < objfrmMainTimetable.grdMaster.Columns.Count; iCol++)
                //{ grd.Columns.Add(objfrmMainTimetable.grdMaster.Columns[iCol].Clone() as DataGridViewColumn);  }
                //for (int iRow = 0; iRow < objfrmMainTimetable.grdMaster.Rows.Count; iRow++)
                //{ grd.Rows.Add(objfrmMainTimetable.grdMaster[0, iRow].Value); grd.Rows[iRow].Height = 65; }
                grd.Dock = DockStyle.Fill;
                grd.ReadOnly = true;
                grd.Height = 415;
                Panel pan = new Panel();
                pan.AutoScroll = true;
                pan.Name = "pan" + iLoop;
                pan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(255)))));
                pan.Location = new Point(10, 40);
                pan.BackgroundImage = global::EdoftExpress.Properties.Resources.MainBase;
                pan.Size = new System.Drawing.Size(250, 471);
                pan.BorderStyle = BorderStyle.FixedSingle;
                pan.Dock = DockStyle.Top;
                pan.Controls.Add(grd);
                pan.Controls.Add(lblNew);
                ToolStrip tlpTimetablePopUp = new System.Windows.Forms.ToolStrip();
                ToolStripLabel lblGoTo = new System.Windows.Forms.ToolStripLabel();
                ToolStripComboBox cmbT = new System.Windows.Forms.ToolStripComboBox();
                ToolStripSeparator tlpStrip = new System.Windows.Forms.ToolStripSeparator();
                ToolStripButton btnNext = new System.Windows.Forms.ToolStripButton();
                ToolStripButton btnPrevious = new System.Windows.Forms.ToolStripButton();
                // tlpTimetablePopUp
                // 
                tlpTimetablePopUp.Dock = System.Windows.Forms.DockStyle.Top;
                tlpTimetablePopUp.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            lblGoTo,
            cmbT,
            tlpStrip,
            btnNext,
            btnPrevious});

                tlpTimetablePopUp.Name = "tlpTimetablePopUp";
                tlpTimetablePopUp.Size = new System.Drawing.Size(840, 25);
                tlpTimetablePopUp.TabIndex = 0;
                tlpTimetablePopUp.Text = "tlpTimetablePopUp";
                // 
                // lblGoTo
                // 
                lblGoTo.Enabled = false;
                lblGoTo.Name = "lblGoTo";
                lblGoTo.Size = new System.Drawing.Size(35, 22);
                lblGoTo.Text = "Go To";
                // 
                // cmbT
                // 
                cmbT.BackColor = System.Drawing.Color.AliceBlue;
                cmbT.Name = "cmbT";
                cmbT.Size = new System.Drawing.Size(121, 25);
                cmbT.Sorted = true;
                for (int iCount = 0; iCount < objContext.BusinessObject.DataList.Count; iCount++)
                {
                    Hashtable objHash1 = new Hashtable();
                    objHash1 = objContext.BusinessObject.DataList[iCount].ConvertHashTable();
                    cmbT.Items.Add(objHash1["Room"].ToString());
                }
                // 
                // tlpStrip
                // 
                tlpStrip.Name = "tlpStrip";
                tlpStrip.Size = new System.Drawing.Size(6, 25);
                // 
                // btnNext
                // 
                btnNext.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
                btnNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
                btnNext.Image = global::EdoftExpress.Properties.Resources.Forward;
                btnNext.ImageTransparentColor = System.Drawing.Color.Magenta;
                btnNext.Name = "btnNext";
                btnNext.Size = new System.Drawing.Size(23, 22);
                btnNext.Text = "Next >>";
                // 
                // btnPrevious
                // 
                btnPrevious.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
                btnPrevious.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
                btnPrevious.Image = global::EdoftExpress.Properties.Resources.Back;
                btnPrevious.ImageTransparentColor = System.Drawing.Color.Magenta;
                btnPrevious.Name = "btnPrevious";
                btnPrevious.Size = new System.Drawing.Size(23, 22);
                btnPrevious.Text = "<< Previous";
                //objfrmTimetablePopup.tlpTimetablePopUp = new ToolStrip();
                pan.Controls.Add(tlpTimetablePopUp);
                pan.Controls.Add(picNew);
                objfrmTimetablePopup.Controls.Add(pan);
            }
            objfrmTimetablePopup.ShowDialog();
        }



        public static void BindFeeManagementGrid(string str,string strValue)
        {
            frmManageFeesGrid obj = new frmManageFeesGrid();
           // frmTemplateGrid obj =new (frmTemplateGrid)Application.OpenForms["frmTemplateGrid"];
           // obj.grdMain.Columns.Clear();
           // obj.grdMain.Rows.Clear();
            DomainContext objContext = new DomainContext(new ManageFees());
            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
            chkCol.HeaderText = "Verify";
            chkCol.Width = 40;
            DataGridViewTextBoxColumn txtIdCol = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn txtRecieptNoCol = new DataGridViewTextBoxColumn();
            txtRecieptNoCol.HeaderText = "RecieptNo";
            DataGridViewTextBoxColumn txtInstituteCol = new DataGridViewTextBoxColumn();
            txtInstituteCol.HeaderText = "Institute";
            DataGridViewTextBoxColumn txtBranchCol = new DataGridViewTextBoxColumn();
            txtBranchCol.HeaderText = "Branch";
            DataGridViewTextBoxColumn txtStudentCol = new DataGridViewTextBoxColumn();
            txtStudentCol.HeaderText = "Student";
            DataGridViewTextBoxColumn txtPaymentDateCol = new DataGridViewTextBoxColumn();
            txtPaymentDateCol.HeaderText = "PaymentDate";
            DataGridViewTextBoxColumn txtNetAmountCol = new DataGridViewTextBoxColumn();
            txtNetAmountCol.HeaderText = "NetAmount";
            DataGridViewTextBoxColumn txtFeesForYearCol = new DataGridViewTextBoxColumn();
            txtFeesForYearCol.HeaderText = "FeesForYear";
            DataGridViewTextBoxColumn txtFeesForMonthCol = new DataGridViewTextBoxColumn();
            txtFeesForMonthCol.HeaderText = "FeesForMonth";
            DataGridViewTextBoxColumn txtMaxGRNOCol = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn txtMinGRNOCol = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn txtMaxRecieptNOCol = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn txtMinRecieptNOCol = new DataGridViewTextBoxColumn();

            obj.grdMain.Columns.Add(txtIdCol);
            obj.grdMain.Columns.Add(chkCol);
            obj.grdMain.Columns.Add(txtRecieptNoCol);
            obj.grdMain.Columns.Add(txtInstituteCol);
            obj.grdMain.Columns.Add(txtBranchCol);
            obj.grdMain.Columns.Add(txtStudentCol);
            obj.grdMain.Columns.Add(txtFeesForYearCol);
            obj.grdMain.Columns.Add(txtFeesForMonthCol);
            obj.grdMain.Columns.Add(txtPaymentDateCol);
            obj.grdMain.Columns.Add(txtNetAmountCol);

            //grdMain.Columns.Add(txtMaxGRNOCol);
            //grdMain.Columns.Add(txtMinGRNOCol);
            //grdMain.Columns.Add(txtMaxRecieptNOCol);
            //grdMain.Columns.Add(txtMinRecieptNOCol);



            Hashtable objHash = new Hashtable();
            IList objList = new ArrayList();
            switch (str)
            {
                case "Institute":
                    {
                        objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, strValue);
                        objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_SCHOOLNAME); break; }

            
            }
            
            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
            {
                objHash = new Hashtable();
                objHash = objContext.BusinessObject.DataList[iLoop].ConvertHashTable();

                obj.grdMain.Rows.Add();
                obj.grdMain[0, iLoop].Value = objHash["FeesManagementId"];
                obj.grdMain[1, iLoop].Value = objHash["Verify"];
                obj.grdMain[2, iLoop].Value = objHash["RecieptNo"];
                obj.grdMain[3, iLoop].Value = objHash["Institute"];
                obj.grdMain[4, iLoop].Value = objHash["Branch"];
                obj.grdMain[5, iLoop].Value = objHash["Student"];
                obj.grdMain[6, iLoop].Value = objHash["FeesForYear"];
                obj.grdMain[7, iLoop].Value = objHash["FeesForMonth"];
                obj.grdMain[8, iLoop].Value = Convert.ToDateTime(objHash["PaymentDate"]).Date.ToShortDateString();
                obj.grdMain[9, iLoop].Value = objHash["NetAmount"];



            }
           
            obj.grdMain.Columns[0].Visible = false;
            obj.grdMain.Columns[2].Width = 100;
            obj.grdMain.Columns[3].Width = 100;
            obj.grdMain.Columns[4].Width = 100;
            obj.grdMain.Columns[5].Width = 135;
            //if (objContext.BusinessObject.DataList.Count == 0)
            //{
            //    obj.grdMain.Columns.Clear();
            //    obj.grdMain.Rows.Clear();
            //}


        }




        public static void OffTiming(DataGridView grdFrom, DataGridView grdTo,bool IsNew)
        {

            frmMainTimetable objfrmMainTimetable = (frmMainTimetable)Application.OpenForms["frmMainTimetable"];
            // objfrmMainTimetable.cmbSectionClass.Focus();
            for (int iRowFrom = 0; iRowFrom < grdFrom.RowCount; iRowFrom++)
            {
                for (int iRowSchool = 0; iRowSchool < objfrmMainTimetable.grdFromSchool.RowCount; iRowSchool++)
                {
                    if (grdFrom[0, iRowFrom].Value.ToString() == objfrmMainTimetable.grdFromSchool[0, iRowSchool].Value.ToString())
                    {
                        for (int iColSchool = 1; iColSchool < objfrmMainTimetable.grdFromSchool.ColumnCount; iColSchool++)
                        {
                            if (Convert.ToBoolean(objfrmMainTimetable.grdFromSchool[iColSchool, iRowSchool].Value))
                            {

                                if (iColSchool != 1)
                                {
                                    for (int iCol = (iColSchool - 1); iCol > 0; iCol--)
                                    {
                                        //   if (grdFrom[iCol, iRowFrom].Style.BackColor != Color.Red)
                                        {
                                            grdFrom[iCol, iRowFrom].Value = false;
                                            grdFrom[iCol, iRowFrom].Style.BackColor = Color.Red;
                                            grdFrom[iCol, iRowFrom].ReadOnly = true;

                                        }
                                    }
                                    if (IsNew)
                                    {
                                        grdFrom[iColSchool, iRowFrom].Value = true; //---------
                                    }

                                }

                                // grdFrom[iColSchool, iRowSchool].Value = CheckState.Checked;

                            }

                        }



                    }
                }
            }

            for (int iRowTo = 0; iRowTo < grdTo.RowCount; iRowTo++)
            {
                for (int iRowSchool = 0; iRowSchool < objfrmMainTimetable.grdToSchool.RowCount; iRowSchool++)
                {
                    if (grdTo[0, iRowTo].Value.ToString() == objfrmMainTimetable.grdToSchool[0, iRowSchool].Value.ToString())
                    {
                        for (int iColSchool = 1; iColSchool < objfrmMainTimetable.grdToSchool.ColumnCount; iColSchool++)
                        {
                            if (Convert.ToBoolean(objfrmMainTimetable.grdToSchool[iColSchool, iRowSchool].Value))
                            {

                                if (iColSchool != 0)
                                {
                                    for (int iCol = iColSchool + 1; iCol < grdTo.ColumnCount; iCol++)
                                    {
                                        //  if (grdTo[iCol, iRowTo].Style.BackColor != Color.Red)
                                        {
                                            if (IsNew)
                                            {
                                                grdTo[iColSchool, iRowTo].Value = true;
                                            }
                                            grdTo[iCol, iRowTo].Value = false;
                                            grdTo[iCol, iRowTo].Style.BackColor = Color.Red;
                                            grdTo[iCol, iRowTo].ReadOnly = true;
                                        }
                                    }
                                }

                            }

                        }

                    }
                }
            }
        }
    }
}
