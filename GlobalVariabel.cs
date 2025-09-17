using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DataLayer;
using System.Collections;
namespace EdoftExpress
{
    class GlobalVariabel
    {
        public static int SelectedRowId =0;
        public static string Institute = string.Empty;
        public static string Branch = string.Empty;
        public static string Shift =string.Empty;
        public static string Session = string.Empty;
        public static int iTimetableSetupId;
        public static int iSectionTimingId =0;
        public static int iTeacherTimingId = 0;
        public static int iSubjectTimingId = 0;
        public static int iSubjectRelationId = 0;
        public static int iRoomTimingId = 0;
        public static int iStudentId = 0;
        public static int iSerial = 0;
        public static int iBranchId = 0;
        public static int iReligionId = 0;
        public static string Item = string.Empty;
        public static decimal MaxCapacity =0  ;
        public static decimal MaxSeats = 0;
        public static decimal MaxRollNo= 0;
        public static decimal MaxGRNO = 0;
        public static decimal MaxRecieptNo = 0;
        public static decimal MaxGRNOF = 0;
        public static decimal MaxAmount = 0;
        public static bool ShowTimetable = false;
        public static string ReportName = string.Empty;
        public static string IssueDate = string.Empty;
        public static string DueDate = string.Empty;
        public static string FeesTerm = string.Empty;
        public static string FirstName = string.Empty;
        public static string Comments = string.Empty;
        public static string LastName = string.Empty;
        public static string FatherName = string.Empty;
        public static string Class = string.Empty;
        public static string Section = string.Empty;
        public static string GR = string.Empty;
        public static V_HaqFoundationFeesVoucher AddFees;
        public static bool AddSpecialFees = false;
        public static ArrayList SerialList;

    }
}
