using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Collections;
using System.Windows.Forms;
using DataLayer;




namespace EdoftExpress.Utility
{



    public static class GUIUtility
    {
        public static int tab = 0;
        public static int Box;
        public static int popup1 = 0;
        public static int closedetail = 0;
        public static int popup = 0;
        public static int enable = 0;
        public static int cmbEnable =0;
        public static int open = 0;
        public static int IsDetailOpen = 0;
     //   public static int intSelectedValue0 = 0;
     //   public static int intSelectedValue =0;
     //   public static int intSelectedValue2 =0;
        public static int intSelectedValue3 = 0;
        public static int intSelectedValue4 =0;
        public static int intInstituteSelectedValue = 0;
        public static int intBranchSelectedValue = 0;
        public static int intClassSelectedValue = 0;
        public static int intSectionSelectedValue =0;
        public static int intDepartmentSelectedValue = 0;
        public static int intBuildingSelectedValue = 0;
        public static int intFloorSelectedValue = 0;
        public static int intPaymentTypeSelectedValue = 0;
        public static int intRoomSelectedValue = 0;
        public static int intAdmissionTypeSelectedValue = 0;
        public static int intFeesTypeSelectedValue = 0;
        public static int intJobTitleSelectedValue = 0;
        public static int intNoticeSelectedValue = 0;
        public static int intStudentId = 0;
        public static int intSessionId = 0;
        public static string strBody = string.Empty;
        public static string rptDate = string.Empty;
        public static string rptCC = string.Empty;
        public static string rptClosing = string.Empty;
        public static int intNoticeId=0;
        public static string strShift = string.Empty;
        public static int FormOpen;
        public static int ComboIndex ;
        public static string FieldName;
        public static String TypeReportPopup;
        public static String ReportPopupReturn;
        public static DialogResult result = new DialogResult();
        public static ArrayList FeesList;
        public static ArrayList FeesTypeList;
        public static List<Voucher> lstVoucher = new List<Voucher>();

        public static void ShowForm( System.Type objFrmType, Form objParent, ref Form objForm)
        {

           

            {
                Form frm = new frmDashBoard();
               

                if (objForm != null)
                {
                    foreach (Form objForm1 in objParent.MdiChildren)
                    {
                        objForm1.Close();

                  
                    
                    }

                    if (result.ToString() != "" + DialogResult.Cancel )
                   
                    {
                        foreach (Form objForm1 in objParent.MdiChildren)
                        {
                            objForm1.Close();
                        }
                        
                        objForm = (Form)Activator.CreateInstance(objFrmType);
                        objForm.MdiParent = objParent;
                        objForm.Show();
                        
                    }


                }


                else if (objForm == null)
                {

                    objForm = (Form)Activator.CreateInstance(objFrmType);
                    objForm.MdiParent = objParent;
                    objForm.Show();


                }
            }
          
        }
        public static void ShowForm1(System.Type objFrmType, Form objParent,ref Form objForm)
        {
            foreach (Form objForm1 in objParent.MdiChildren)
            {
                objForm1.Close();

            }
            objForm = (Form)Activator.CreateInstance(objFrmType);
            objForm.MdiParent = objParent;
            objForm.Show();
        }
       
    }


}
