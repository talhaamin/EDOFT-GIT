using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DataLayer;
using DomainLayer;
using Utility;


namespace EdoftExpress
{
    public partial class grd2 : Form
    {
        private List<Timetable> objList;
        private List<Timetable> objListTemp1;
        private List<Timetable> objListTemp2;
        private List<SubjectGroup> objListSubjectGroup;
        private List<Timetable> objListMaster;
        private string[] row = new string[100];
        private int id = -1;
        private int iRow = -1;
        private int iCol = -1;
        private bool assign = true;
        private  string Text = string.Empty;
        public grd2()
        {
            InitializeComponent();
        }


        private void frmTestCompileTimetable_Load(object sender, EventArgs e)
        {
            TreeView Tree = new TreeView();
            IList objListTeacherPeriod = new ArrayList();

            DALDataContext objContext = new DALDataContext();
            Timetable td;
            SubjectGroup tdSubjectGroup;
            objListMaster = new List<Timetable>();
            objListTemp1 = new List<Timetable>();
            objListTemp2 = new List<Timetable>();
            objListSubjectGroup = new List<SubjectGroup>();
            int Max = 0;
            int Id = 0;
            var MaxPeriod = from oD in objContext.TimetableSetups
                            where oD.TimetableSetupId == GlobalVariabel.iTimetableSetupId
                            select oD.MaxPeriod;
            foreach (var obj in MaxPeriod)
            {
                Max = Convert.ToInt32(obj);
            }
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
                                            select new { oD.SubjectAvailability.SubjectTiming.SubjectId, oD.SubjectAvailability.SubjectTiming.DoublePeriod, oD.SubjectAvailability.SubjectTiming.MaxOccurance, oD.SubjectAvailability.SubjectTiming.PerWeek, oD.SubjectAvailability.SubjectTiming.ShortName };

                        foreach (var objSubject in SubjectResult)
                        {



                            var TeacherSubjectResult = from oD in objContext.V_Teachers
                                                       where
                                                             oD.Day == objday.Day &&
                                                             oD.Period == iLoop.ToString() &&
                                                             oD.SubjectId == objSubject.SubjectId &&
                                                             oD.SectionId == objSection.SectionTiming.SectionId
                                                       select new { oD.FirstName, oD.SubjectName, oD.PeriodsPerDay };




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
                                objListMaster.Add(td);
                                Id++;
                            }

                        }
                    }


                }

            }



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



            button1_Click(sender, e);


        }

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

        }


        private class SubjectGroup
        {
            public string Subject;
            public string Class;
            public int QNo;
            public int GroupId;

        }


        void RemoveTeacher(string Day, string Period, string Teacher, int i)
        {

        }

        void RemoveSection(string Day, string Period, string Class, string Section)
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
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
                                                //var SubjectGroup2 = (from oD1 in objListSubjectGroup
                                                //                     join oD2 in objListSubjectGroup on oD1.GroupId equals oD2.GroupId
                                                //                     where  oD1.Class == obj.Class && oD1.Subject == obj.Subject && oD1.QNo == 4 && oD1.Subject == obj.Subject
                                                //                     select oD2).ToList();
                                                //if (SubjectGroup2.Count == 0)
                                                //{

                                                objList.Add(obj);
                                                //  }

                                                //else
                                                //{ 

                                                //    foreach(var objSubjectGroup2 in SubjectGroup2)
                                                //    {
                                                //        var SubjectGroupResult = from oD1 in objListMaster
                                                //                                 where oD1.Subject == objSubjectGroup2.Subject && oD1.Class == objSubjectGroup2.Class &&  oD1.Day == obj.Day && (Convert.ToInt32(oD1.Period) < ( Convert.ToInt32(obj.Period) + SubjectGroup2.Count) && (Convert.ToInt32(oD1.Period) >= ( Convert.ToInt32(obj.Period))))
                                                //                                 select oD1;
                                                //    }   

                                                //}
                                            }
                                        }


                                    }


                                }
                            }
                        }
                    }
                }
            }
            var finalresult = from oD in objList
                              orderby oD.Day, oD.Period, oD.Class, oD.Section
                              select new { oD.Day, oD.Period, oD.Class, oD.Section, oD.Subject, oD.Teacher, oD.MaxOcc, oD.DoublePeriod };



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
                            tblMonday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblMonday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Tuesday":
                        {
                            tblTuesday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblTuesday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            tblTuesday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblTuesday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Wednesday":
                        {
                            tblWednesday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblWednesday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            tblWednesday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblWednesday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Thrusday":
                        {
                            tblThursday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblThursday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            tblThursday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblThursday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Friday":
                        {
                            tblFriday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblFriday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            tblFriday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblFriday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }
                    case "Saturday":
                        {
                            tblSaturday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblSaturday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            tblSaturday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblSaturday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }

                    case "Sunday":
                        {
                            tblSunday[Convert.ToInt32(obj.Period) - 1, i].Value = obj.ShortName;
                            tblSunday[Convert.ToInt32(obj.Period) - 1, i].Tag = obj.Id;
                            tblSunday[Convert.ToInt32(obj.Period) - 1, i].ContextMenuStrip = contextMenuStrip;
                            tblSunday[Convert.ToInt32(obj.Period) - 1, i].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject;
                            break;
                        }

                }
            }

            tblMaster.RowStyles[1].Height = 200;
        }


        private void grd2_Paint(object sender, PaintEventArgs e)
        {

            //Graphics gh = this.CreateGraphics();
            //string str;
            //Pen pn = new Pen(System.Drawing.Color.Blue, 1.0f);
            //Font font = new Font("Courier New", 10);
            //var result = ((from oD in objList orderby oD.Class,oD.Section select new { oD.Class, oD.Section}).Distinct()).ToList();
            //for (int i = 1; i < result.Count; i++)
            //{
            //    Rectangle rct = new Rectangle(100, i*20, 20, 20);
            //    str = result[i].Class + result[i].Section;
            //    gh.DrawString(str, font, Brushes.Blue, new Point(100, i*20));
            //    gh.DrawRectangle(pn, rct);

            //}
        }

        private void contextMenuStrip_Opening(object sender, CancelEventArgs e)
        {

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
                e.CellBounds, Color.AliceBlue, Color.Silver,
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
                    e.CellBounds, Color.AliceBlue, Color.Silver,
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
                    e.CellBounds, Color.AliceBlue, Color.Silver,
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

        private void btnClassesTable_Click(object sender, EventArgs e)
        {
            //DataGridView grd = new DataGridView();
            //tblClasses.Controls.Add(grd);

            int count = 0;
            int rowCount = 1;

            for (int i = 0; i < tblSection.RowCount; i++)
            {
                count++;


                if (count % 3 == 0)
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
                grd.ReadOnly = true;
                grd.RowHeadersVisible = false;
                grd.Size = new System.Drawing.Size(240, 178);
                grd.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grd_CellPainting);
                grd.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseLeave);
                grd.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.grd_CellMouseEnter);
                grd.Rows.Add("Mon"); grd.Rows.Add("Tue"); grd.Rows.Add("Wed"); grd.Rows.Add("Thu"); grd.Rows.Add("Fri"); grd.Rows.Add("Sat"); grd.Rows.Add("Sun");
                grd[0, 0].Selected = false;
                grd.DefaultCellStyle.SelectionForeColor = Color.Black;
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
                                    grd[iCol, iRow].ContextMenuStrip = tblMonday[iCol - 1, i].ContextMenuStrip;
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
                                    grd[iCol, iRow].ContextMenuStrip = tblTuesday[iCol - 1, i].ContextMenuStrip;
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
                                    grd[iCol, iRow].ContextMenuStrip = tblWednesday[iCol - 1, i].ContextMenuStrip;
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
                                    grd[iCol, iRow].ContextMenuStrip = tblFriday[iCol - 1, i].ContextMenuStrip;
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
                                    grd[iCol, iRow].ContextMenuStrip = tblSaturday[iCol - 1, i].ContextMenuStrip;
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
                                    grd[iCol, iRow].ContextMenuStrip = tblSunday[iCol - 1, i].ContextMenuStrip;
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

        }





        private void btnTeacherTable_Click(object sender, EventArgs e)
        {

            int count = 0;
            int rowCount = 1;
            DALDataContext objContext = new DALDataContext();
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


                if (count % 3 == 0)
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
                grd.ReadOnly = true;
                grd.RowHeadersVisible = false;
                grd.Size = new System.Drawing.Size(240, 178);
                grd.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.grd_CellPainting);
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

                var finalresult = from oD in objList
                                  where oD.Teacher == _Result[i].FirstName
                                  orderby oD.Day, oD.Period, oD.Class, oD.Section
                                  select new { oD.Day, oD.Period, oD.Class, oD.Section, oD.Subject, oD.Teacher, oD.MaxOcc, oD.DoublePeriod, oD.Id, oD.ShortName };

                foreach (var obj in finalresult)
                {
                    switch (obj.Day)
                    {
                        case "Monday":
                            {
                                grd[Convert.ToInt32(obj.Period), 0].Value = obj.Class + obj.Section;
                                grd[Convert.ToInt32(obj.Period), 0].ContextMenuStrip = contextMenuStrip;
                                grd[Convert.ToInt32(obj.Period), 0].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                grd[Convert.ToInt32(obj.Period), 0].Tag = obj.Id;
                                break;
                            }
                        case "Tuesday":
                            {
                                grd[Convert.ToInt32(obj.Period), 1].Value = obj.Class + obj.Section;
                                grd[Convert.ToInt32(obj.Period), 1].ContextMenuStrip = contextMenuStrip;
                                grd[Convert.ToInt32(obj.Period), 1].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                grd[Convert.ToInt32(obj.Period), 1].Tag = obj.Id;
                                break;
                            }
                        case "Wednesday":
                            {
                                grd[Convert.ToInt32(obj.Period), 2].Value = obj.Class + obj.Section;
                                grd[Convert.ToInt32(obj.Period), 2].ContextMenuStrip = contextMenuStrip;
                                grd[Convert.ToInt32(obj.Period), 2].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                grd[Convert.ToInt32(obj.Period), 2].Tag = obj.Id;
                                break;
                            }
                        case "Thursday":
                            {
                                grd[Convert.ToInt32(obj.Period), 3].Value = obj.Class + obj.Section;
                                grd[Convert.ToInt32(obj.Period), 3].ContextMenuStrip = contextMenuStrip;
                                grd[Convert.ToInt32(obj.Period), 3].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                grd[Convert.ToInt32(obj.Period), 3].Tag = obj.Id;
                                break;
                            }
                        case "Friday":
                            {
                                grd[Convert.ToInt32(obj.Period), 4].Value = obj.Class + obj.Section;
                                grd[Convert.ToInt32(obj.Period), 4].ContextMenuStrip = contextMenuStrip;
                                grd[Convert.ToInt32(obj.Period), 4].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                grd[Convert.ToInt32(obj.Period), 4].Tag = obj.Id;
                                break;
                            }
                        case "Saturday":
                            {
                                grd[Convert.ToInt32(obj.Period), 5].Value = obj.Class + obj.Section;
                                grd[Convert.ToInt32(obj.Period), 5].ContextMenuStrip = contextMenuStrip;
                                grd[Convert.ToInt32(obj.Period), 5].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
                                grd[Convert.ToInt32(obj.Period), 5].Tag = obj.Id;
                                break;
                            }
                        case "Sunday":
                            {
                                grd[Convert.ToInt32(obj.Period), 6].Value = obj.Class + obj.Section;
                                grd[Convert.ToInt32(obj.Period), 6].ContextMenuStrip = contextMenuStrip;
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





        }

        private void grd_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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
                    e.CellBounds, Color.AliceBlue, Color.Silver,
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
                e.CellBounds, Color.AliceBlue, Color.Silver,
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                gradientBrush.Dispose();

                //// paint rest of cell
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                DataGridViewPaintParts.ContentForeground);
                e.Handled = true;

            }
        }

        private void tblMonday_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

         
            //if (iCol != -1)
            //{
            //    grd[iCol, iRow].Style.Font = new System.Drawing.Font("Arial", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //}
            //    //   grd[e.ColumnIndex, e.RowIndex].Style.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //    if (grd[e.ColumnIndex, e.RowIndex].Tag != null)
            //    {

            //        grd[e.ColumnIndex, e.RowIndex].Style.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //        var Result = (from oD in objList
            //                      where oD.Id == Convert.ToInt32(grd[e.ColumnIndex, e.RowIndex].Tag)
            //                      select oD).ToList();
            //        foreach (var obj in Result)
            //        {
            //            objListTemp1.Add(obj);
            //        }

            //    }


            //    foreach (var obj in objListTemp2)
            //    {

            //        grd[e.ColumnIndex, e.RowIndex].Value = obj.ShortName;
            //        grd[e.ColumnIndex, e.RowIndex].ContextMenuStrip = contextMenuStrip;
            //        grd[e.ColumnIndex, e.RowIndex].ToolTipText = "Day       :" + obj.Day + "\r\nPeriod   :" + obj.Period + "\r\nClass     :" + obj.Class + obj.Section + "\r\nTeacher:" + obj.Teacher + "\r\nSubject :" + obj.Subject; ;
            //        grd[e.ColumnIndex, e.RowIndex].Tag = obj.Id;


            //    }

            //    objListTemp2 = objListTemp1;
            //    iCol = e.ColumnIndex;
            //    iRow = e.RowIndex;


            //}

        }

       

        private void tblMonday_MouseDown(object sender, MouseEventArgs e)
        {
          

        }

        private void txtMessageBox_DragEnter(object sender, DragEventArgs e)
        {
            //e.Effect = DragDropEffects.Copy;
        }

        private void txtMessageBox_DragDrop(object sender, DragEventArgs e)
        {
            //if (e.Data.GetDataPresent(typeof(System.String)))
            //{
            //    txtMessageBox.Text += (System.String)e.Data.GetData(typeof(System.String));
            //}
        }




        private void tblMonday_DragDrop(object sender, DragEventArgs e)
        {
           
        }

        private void tblMonday_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }



        private void tbl_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
             //   iRow = e.RowIndex;
              //  iCol = e.ColumnIndex;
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
                              select oD).ToList();

                foreach (var obj in Result)
                {
                    contextMenuStrip.Items.Clear();
                    contextMenuStrip.Items.Add("Day: " + obj.Day);
                    contextMenuStrip.Items.Add("Period: " + obj.Period);
                    contextMenuStrip.Items.Add("Class: " + obj.Class + obj.Section);
                    contextMenuStrip.Items.Add("Teacher: " + obj.Teacher);
                    contextMenuStrip.Items.Add("Subject: " + obj.Subject);

                }


            }
            catch (Exception ex)
            {

            }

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
                   // iCol = e.ColumnIndex;
                //    iRow = e.RowIndex;
                    grd.Columns[e.ColumnIndex].HeaderText = "[" + e.ColumnIndex + "]";
                    grd[0, e.RowIndex].Style.Font = new Font("Arial", 8, FontStyle.Bold);
                    id = Convert.ToInt32(grd[e.ColumnIndex, e.RowIndex].Tag);

                    var Result = (from oD in objList
                                  where oD.Id == id
                                  select oD).ToList();

                    foreach (var obj in Result)
                    {
                        contextMenuStrip.Items.Clear();
                        contextMenuStrip.Items.Add("Day: " + obj.Day);
                        contextMenuStrip.Items.Add("Period: " + obj.Period);
                        contextMenuStrip.Items.Add("Class: " + obj.Class + obj.Section);
                        contextMenuStrip.Items.Add("Teacher: " + obj.Teacher);
                        contextMenuStrip.Items.Add("Subject: " + obj.Subject);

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
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void tblMonday_MouseEnter(object sender, EventArgs e)
        {

        }

        private void tblMonday_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridView grd = (DataGridView)sender;
            if (e.Button == MouseButtons.Left)
            {
               
                if (e.RowIndex >= 0)
                {
                    if (e.ColumnIndex >= 0)
                    {
                        
                        Text = (String)
                               tblMonday.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                       
                    }
                }
            }
           
           
        }

        private void tblMonday_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
          

                DataGridView grd = (DataGridView)sender;

               
                if (e.RowIndex >= 0)
                {
                    if (e.ColumnIndex >= 0)
                    {
                        tblMonday[e.ColumnIndex, e.RowIndex].Value = Text;
                    }
                }
            
        }

      

        
        
      
       




    }

      
    
}