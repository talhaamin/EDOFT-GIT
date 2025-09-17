using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Xml.Linq;
using System.Text;
using System.Windows.Forms;
using DataLayer;
using DomainLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmTest : EdoftExpress.frmTemplateDetail
    {
        public frmTest()
        {
            InitializeComponent();
        }

        private void frmTest_Load(object sender, EventArgs e)
        {
         
        }

        private void btnSelectDay_Click(object sender, EventArgs e)
        {   int i=0;
            Hashtable objHash = new Hashtable();
            DomainContext objContext = new DomainContext(new ManageInstitute());
            DomainContext objContext1 = new DomainContext(new ManageInstitute());
            DomainContext objContext2 = new DomainContext(new ManageInstitute());
            objContext.AddField(EntityMapper.SchoolDays.TIMETABLESETUPID,GlobalVariabel.iTimetableSetupId);
            objContext.Load(EntityMapper.Entities.SCHOOLDAYS, DomainMapper.GET_SCHOOLDAY_BY_INITIALSETUPID);
            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
            {
                trTest.Nodes.Add(Convert.ToString(objContext.BusinessObject.DataList[iLoop].ConvertSchoolDay().Day));
            }
            objContext.AddField(EntityMapper.TeacherAvailability.DAY,trTest.Nodes[0].Text);
            objContext.Load(EntityMapper.Entities.TEACHERAVAILABILITY, DomainMapper.GET_TEACHERAVAILABILITY_BY_DAY);
            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
            {
                objHash = objContext.BusinessObject.DataList[iLoop].ConvertHashTable();
               

                objContext1.AddField(EntityMapper.TeacherAvailabilityDetail.PERIOD,1);
                objContext1.AddField(EntityMapper.TeacherAvailabilityDetail.TEACHERAVAILABILITYID, Convert.ToInt32(objHash["TeacherAvailabilityId"]));
                objContext1.Load(EntityMapper.Entities.TEACHERAVAILABILITYDETAIL, DomainMapper.GET_TEACHERAVAILABILITYDETAIL_BY_PERIOD);

                if (objContext1.BusinessObject.DataList.Count > 0)
                {
                    trTest.Nodes[0].Nodes.Add(Convert.ToString(objHash["TeacherId"]),Convert.ToString(objHash["FirstName"]));
                    trTest.Nodes[0].Nodes[i].Tag = Convert.ToString(objHash["TeacherTimingId"]);
                    i++;
                }



            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hashtable objHash = new Hashtable();
            Hashtable objHash1 = new Hashtable();
            DomainContext objContext = new DomainContext(new ManageInstitute());
            DomainContext objContext1 = new DomainContext(new ManageInstitute());
            DomainContext objContext2 = new DomainContext(new ManageInstitute());
            DomainContext objContext3 = new DomainContext(new ManageInstitute());
            int i=0;
            for (int iLoop = 0; iLoop < trTest.Nodes[0].Nodes.Count; iLoop++)
            {
                i = 0;
                objContext.AddField(EntityMapper.TeacherClassSubject.TEACHERTIMINGID, Convert.ToInt32(trTest.Nodes[0].Nodes[iLoop].Tag));
                objContext.Load(EntityMapper.Entities.TEACHERCLASSSUBJECT, DomainMapper.GET_TEACHERCLASSSUBJECT_BY_TEACHERTIMINGIDT);
                for (int iCount = 0; iCount < objContext.BusinessObject.DataList.Count; iCount++)
                {
                  
                    objHash = objContext.BusinessObject.DataList[iCount].ConvertHashTable();
                    objContext1.AddField(EntityMapper.SubjectTiming.SUBJECTID, Convert.ToInt32(objHash["SubjectId"]));
                    objContext1.Load(EntityMapper.Entities.SUBJECTTIMING, DomainMapper.GET_SUBJECTTIMING_BY_SUBJECTID);
                    if (objContext1.BusinessObject.DataList.Count > 0)
                    {
                        
                        objHash1 = objContext1.BusinessObject.DataList[0].ConvertHashTable();

                        objContext2.AddField(EntityMapper.SubjectAvailability.SUBJECTTIMINGID, objHash1["SubjectTimingId"]);
                        objContext2.AddField(EntityMapper.SubjectAvailability.DAY, Convert.ToString(trTest.Nodes[0].Text));
                        objContext2.Load(EntityMapper.Entities.SUBJECTAVAILABILITY, DomainMapper.GET_SUBJECTAVAILABILITY_BY_SUBJECTTIMINGIDT);

                        objContext3.AddField(EntityMapper.SubjectAvailabilityDetail.SUBJECTAVAILABILITYID, objContext2.BusinessObject.DataList[0].ConvertSubjectAvailability().SubjectAvailabilityId);
                        objContext3.AddField(EntityMapper.SubjectAvailabilityDetail.PERIOD, 1);
                        objContext3.Load(EntityMapper.Entities.SUBJECTAVAILABILITYDETAIL, DomainMapper.GET_SUBJECTAVAILABILITYDETAIL_BY_PERIOD);

                        if (objContext3.BusinessObject.DataList.Count > 0)
                        {
                            trTest.Nodes[0].Nodes[iLoop].Nodes.Add((Convert.ToString(objHash["SectionId"])),Convert.ToString(objHash["ClassName"]) +Convert.ToString(objHash["Section"])+": "+ Convert.ToString(objHash["SubjectName"]));
                            trTest.Nodes[0].Nodes[iLoop].Nodes[i].Tag = (Convert.ToString("" + objHash["SectionId"] + "." + objHash["SubjectId"]));
                            i++;
                        }
                       
                    }
                }
            }
        
        }

        private void button3_Click(object sender, EventArgs e)
        {
          int iLoop=0;
            //  Hashtable objHash = new Hashtable();
          //  DataTable dt = new DataTable();
          //  DomainContext objContext = new DomainContext( new ManageInstitute());
          //  objContext.AddField(EntityMapper.SectionDaysTiming.DAY, Convert.ToString(trTest.Nodes[0].Text));
          //  objContext.AddField(EntityMapper.SectionDaysTiming.SECTIONTIMINGID, Convert.ToInt32(GlobalVariabel.iTimetableSetupId));
          //  objContext.AddField(EntityMapper.SectionDaysTiming.FPERIOD, Convert.ToInt32(1));
          //  objContext.Load(EntityMapper.Entities.SECTIONDAYSTIMING,DomainMapper.GET_SECTIONDAYSTIMING_BY_DAY);
          ////EdoftExpress.Utility.Converter.ConvertIlistToDataTable(objContext.Load(EntityMapper.Entities.SECTIONDAYSTIMING, DomainMapper.GET_SECTIONDAYSTIMING_BY_DAY));
           trTest2.Nodes.Add(trTest.Nodes[0].Text);

          //  for (int i = 0; i < objContext.BusinessObject.DataList.Count; i++)
          //  {
               
          //      objHash =objContext.BusinessObject.DataList[i].ConvertHashTable();
          //      trTest2.Nodes[0].Nodes.Add(Convert.ToString(objHash["SectionId"]));
            
          //  }

            DomainContext objContext = new DomainContext(new ManageStudent());
            DALDataContext objDal = new DALDataContext();

            var SectionId = from objSection in objDal.SectionTimings
                             where (objSection.TimetableSetupId == GlobalVariabel.iTimetableSetupId) 
                              && (from objSectionDays in objDal.SectionDaysTimings 
                                   where  (objSectionDays.Day == Convert.ToString(trTest.Nodes[0].Text)) 
                                     &&(objSectionDays.FPeriod == 1)
                                          select objSectionDays.SectionTimingId).Contains(objSection.SectionTimingId)

                                          join objSections in objDal.Sections on objSection.SectionId equals objSections.SectionId
                                          join objClass in objDal.Classes on objSections.ClassesId equals objClass.ClassesId
                            select new { objSection.SectionId, objSections.SectionName,objClass.ClassName};

            foreach (var objSection in SectionId)
            {
                trTest2.Nodes[0].Nodes.Add(Convert.ToString(objSection.SectionId),Convert.ToString(objSection.ClassName) + Convert.ToString(objSection.SectionName));
                trTest2.Nodes[0].Nodes[iLoop].Tag = Convert.ToString(objSection.SectionId); 
                iLoop++;
            }                  
            
        }

        private void btnTeacherOptions_Click(object sender, EventArgs e)
        {
           int iIndex=0;
            for (int i = 0; i < trTest.Nodes[0].Nodes.Count; i++)
            {
                trTeacherOptions.Nodes.Add(trTest.Nodes[0].Nodes[i].Text);
               
                for (int iLoop = 0; iLoop < trTest.Nodes[0].Nodes[i].Nodes.Count; iLoop++)
                {
                   
                    iIndex = 0;
                    for (int iCount = 0; iCount < trTest2.Nodes[0].Nodes.Count; iCount++)
                    {

                       if (trTest.Nodes[0].Nodes[i].Nodes.ContainsKey(trTest2.Nodes[0].Nodes[iCount].Tag.ToString()))
                          
                        {

                            trTeacherOptions.Nodes[i].Nodes.Add(trTest.Nodes[0].Nodes[i].Nodes[trTest2.Nodes[0].Nodes[iCount].Tag.ToString()].Text);
                            trTeacherOptions.Nodes[i].Nodes[iIndex].Tag = trTest.Nodes[0].Nodes[i].Nodes[trTest2.Nodes[0].Nodes[iCount].Tag.ToString()].Tag;
                            iLoop = trTest.Nodes[0].Nodes[i].Nodes.Count;
                             
                        }
                        
                    }
                 
                }
            }

         
        }

        private void btnFinal_Click(object sender, EventArgs e)
        {

        }
    }
}
