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
    public partial class frmPopUpSearch : Form
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];

        public frmPopUpSearch()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        
        private void frmPopUpSearch_Load(object sender, EventArgs e)
        {
        
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {

        }

       
        private void btnSearch_Click_2(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageStudent());
            DALDataContext objDal = new DALDataContext();
            var result =  from   oD in objDal.StudentProfiles 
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
                                (objSection.SectionName).StartsWith(txtSection.Text) 
                                
                               
                         select new { oD.GeneralRegistrationNo ,oD.FirstName,oD.FatherName,oD.MotherName,oD.RollNo,oD.CellNo,oD.PhoneNo,oD.CNIC,objClass.ClassName,objSection.SectionName};
        
            grdSearchStudent.DataSource = result;
         

         
       

       
           
        
        }

        private void grdSearchStudent_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {          
           DomainContext objContext = new DomainContext(new ManageStudent());
           if (grdSearchStudent[0, e.RowIndex].Value.ToString() != "" )
           {
               try
               {
                   objContext.AddField(EntityMapper.StudentProfile.GENERALREGISTRATIONNO, grdSearchStudent[0, e.RowIndex].Value.ToString());
                   objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_GRNO);
                   EdoftExpress.Utility.GUIUtility.intStudentId = objContext.BusinessObject.DataList[0].ConvertStudentProfile().StudentId;
                   EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Section.Class.Branch.SchoolId.ConvertInteger();
                   EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Section.Class.BranchId.ConvertInteger();
                   EdoftExpress.Utility.GUIUtility.intClassSelectedValue = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Section.ClassesId.ConvertInteger();
                   //EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesDetail), objfrm, ref objForm);
                   EdoftExpress.Utility.GUIUtility.ShowForm1(typeof(frmManageFeesDetail), objfrm,ref objForm);
                   this.Close();
               }
               catch (Exception ex)
               {
                  
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesGrid), objfrm, ref objForm);
                       this.Close();
                      
                       
                      
                  
                  
               }


           }     


        }

        private void tbcSearchStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbcSearchStudent.SelectedIndex == 1)
            {
                txtStudentName.Focus();
            }
        }

        private void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            { 
            btnSearch_Click_2(sender, e);
            }
        }

      

      

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {
          //  DomainContext objContext = new DomainContext(new ManageStudent());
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
                               (objSection.SectionName).StartsWith(txtSection.Text)


                         select new { oD.GeneralRegistrationNo, oD.FirstName, oD.FatherName, oD.MotherName, oD.RollNo, oD.CellNo, oD.PhoneNo, oD.CNIC,
                            objClass.ClassName, objSection.SectionName
                         };

            grdSearchStudent.DataSource = result;

        }
       
       }
    }

